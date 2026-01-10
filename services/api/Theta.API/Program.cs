using Theta.Infrastructure;
using Theta.API.Middleware;
using Theta.Infrastructure.Seed;
using System.Threading.RateLimiting;
using Theta.API.Configuration;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.RateLimiting;
using Npgsql;

var builder = WebApplication.CreateBuilder(args);
var seedOnly = args.Any(arg => string.Equals(arg, "--seed-only", StringComparison.OrdinalIgnoreCase));
var seedOptions = ParseSeedOptions(args);

EnvLoader.Load(Path.Combine(builder.Environment.ContentRootPath, ".env"));
EnvLoader.Load(Path.Combine(builder.Environment.ContentRootPath, "..", ".env"));
builder.Configuration.AddEnvironmentVariables();

var jwtSecret = builder.Configuration["JWT_SECRET"];
if (!string.IsNullOrWhiteSpace(jwtSecret))
{
    builder.Configuration["JwtSettings:Secret"] = jwtSecret;
}

// Add services to the container.
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowClient", policy =>
    {
        policy.WithOrigins("http://localhost:3000", "http://localhost:3001")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddRateLimiter(options =>
{
    options.AddFixedWindowLimiter("default", limiterOptions =>
    {
        limiterOptions.Window = TimeSpan.FromMinutes(1);
        limiterOptions.PermitLimit = 120;
        limiterOptions.QueueLimit = 0;
        limiterOptions.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
    });
});

builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowClient");

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRateLimiter();
app.UseMiddleware<BannedUserMiddleware>();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers().RequireRateLimiting("default");

if (app.Environment.IsDevelopment())
{
    await ApplyMigrationsAsync(app);
    await SeedData.InitializeAsync(app.Services);
    if (seedOptions != null)
    {
        await RunSeedGeneratorAsync(app, seedOptions);
        return;
    }
    if (seedOnly)
    {
        return;
    }
}

app.Run();

static async Task ApplyMigrationsAsync(WebApplication app)
{
    using var scope = app.Services.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<Theta.Infrastructure.Persistence.ApplicationDbContext>();
    var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();
    var connectionString = config.GetConnectionString("DefaultConnection") ?? string.Empty;
    var databaseUrl = config["DATABASE_URL"];

    var finalConnection = !string.IsNullOrWhiteSpace(databaseUrl)
        ? BuildConnectionStringFromDatabaseUrl(databaseUrl)
        : connectionString;

    if (!string.IsNullOrWhiteSpace(finalConnection))
    {
        var builder = new NpgsqlConnectionStringBuilder(finalConnection);
        app.Logger.LogInformation(
            "DB connection: host={Host}, db={Database}, user={Username}, sslmode={SslMode}",
            builder.Host, builder.Database, builder.Username, builder.SslMode.ToString());
        await EnsureDatabaseExistsAsync(builder, app.Logger);
    }

    try
    {
        var applied = context.Database.GetAppliedMigrations();
        var available = context.Database.GetMigrations();
        if (applied.Any(m => !available.Contains(m)))
        {
            app.Logger.LogWarning("Legacy migrations detected. Resetting public schema before reapplying migrations.");
            if (!string.IsNullOrWhiteSpace(finalConnection))
            {
                await ResetSchemaAsync(finalConnection);
            }
        }

        await context.Database.MigrateAsync();
        await VerifySchemaAsync(context);
    }
    catch (Exception ex)
    {
        app.Logger.LogWarning(ex, "Schema mismatch detected, resetting public schema and reapplying migrations.");
        if (!string.IsNullOrWhiteSpace(finalConnection))
        {
            await ResetSchemaAsync(finalConnection);
            await context.Database.MigrateAsync();
        }
        else
        {
            throw;
        }
    }
}

static SeedOptions? ParseSeedOptions(string[] args)
{
    if (args.Length == 0) return null;

    int? seed = null;
    int? users = null;
    int? trips = null;
    int? matches = null;
    int? messages = null;
    int? notifications = null;
    int? flags = null;
    var reset = args.Any(a => a.Equals("--seed-reset", StringComparison.OrdinalIgnoreCase));

    for (var i = 0; i < args.Length; i++)
    {
        if (args[i].Equals("--seed", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
            seed = int.Parse(args[i + 1]);
        if (args[i].Equals("--seed-users", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
            users = int.Parse(args[i + 1]);
        if (args[i].Equals("--seed-trips", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
            trips = int.Parse(args[i + 1]);
        if (args[i].Equals("--seed-matches", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
            matches = int.Parse(args[i + 1]);
        if (args[i].Equals("--seed-messages", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
            messages = int.Parse(args[i + 1]);
        if (args[i].Equals("--seed-notifications", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
            notifications = int.Parse(args[i + 1]);
        if (args[i].Equals("--seed-flags", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
            flags = int.Parse(args[i + 1]);
    }

    if (seed == null && users == null && trips == null && matches == null && messages == null && notifications == null && flags == null && !reset)
    {
        return null;
    }

    var defaultSeed = seed ?? 10000;
    return new SeedOptions
    {
        Users = users ?? defaultSeed,
        Trips = trips ?? defaultSeed,
        Matches = matches ?? defaultSeed * 2,
        Messages = messages ?? defaultSeed * 5,
        Notifications = notifications ?? 5000,
        Flags = flags ?? 200,
        Reset = reset
    };
}

static async Task RunSeedGeneratorAsync(WebApplication app, SeedOptions options)
{
    using var scope = app.Services.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<Theta.Infrastructure.Persistence.ApplicationDbContext>();
    await Theta.Infrastructure.Seed.SeedGenerator.SeedBulkAsync(context, options);
}

static async Task VerifySchemaAsync(Theta.Infrastructure.Persistence.ApplicationDbContext context)
{
    await context.Database.ExecuteSqlRawAsync("SELECT \"IsBanned\" FROM \"AspNetUsers\" LIMIT 1;");
}

static string BuildConnectionStringFromDatabaseUrl(string databaseUrl)
{
    var uri = new Uri(databaseUrl);
    var userInfo = uri.UserInfo.Split(':', 2);
    var builder = new NpgsqlConnectionStringBuilder
    {
        Host = uri.Host,
        Port = uri.IsDefaultPort || uri.Port == -1 ? 5432 : uri.Port,
        Database = uri.AbsolutePath.Trim('/'),
        Username = userInfo.Length > 0 ? userInfo[0] : string.Empty,
        Password = userInfo.Length > 1 ? userInfo[1] : string.Empty,
        SslMode = SslMode.Require,
        TrustServerCertificate = true
    };
    ApplyQueryOptions(builder, uri.Query);
    return builder.ConnectionString;
}

static void ApplyQueryOptions(NpgsqlConnectionStringBuilder builder, string query)
{
    if (string.IsNullOrWhiteSpace(query))
    {
        return;
    }

    var pairs = query.TrimStart('?')
        .Split('&', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    foreach (var pair in pairs)
    {
        var parts = pair.Split('=', 2);
        var key = Uri.UnescapeDataString(parts[0]);
        var value = parts.Length > 1 ? Uri.UnescapeDataString(parts[1]) : string.Empty;

        if (key.Equals("sslmode", StringComparison.OrdinalIgnoreCase))
        {
            if (Enum.TryParse<SslMode>(value, true, out var sslMode) && sslMode == SslMode.Require)
            {
                builder.SslMode = sslMode;
            }
            continue;
        }

        if (key.Equals("trustservercertificate", StringComparison.OrdinalIgnoreCase) ||
            key.Equals("trust_server_certificate", StringComparison.OrdinalIgnoreCase))
        {
            if (bool.TryParse(value, out var trustServerCert))
            {
                builder.TrustServerCertificate = trustServerCert;
            }
            continue;
        }

        if (key.Equals("channel_binding", StringComparison.OrdinalIgnoreCase))
        {
            SetChannelBinding(builder, value);
        }
    }
}

static void SetChannelBinding(NpgsqlConnectionStringBuilder builder, string value)
{
    var property = typeof(NpgsqlConnectionStringBuilder).GetProperty("ChannelBinding");
    if (property == null)
    {
        return;
    }

    try
    {
        var enumValue = Enum.Parse(property.PropertyType, value, true);
        property.SetValue(builder, enumValue);
    }
    catch
    {
        // Ignore unknown channel binding values or unsupported versions.
    }
}

static async Task EnsureDatabaseExistsAsync(NpgsqlConnectionStringBuilder builder, ILogger logger)
{
    var database = builder.Database;
    if (string.IsNullOrWhiteSpace(database))
    {
        return;
    }

    var adminBuilder = new NpgsqlConnectionStringBuilder(builder.ConnectionString)
    {
        Database = "postgres"
    };

    await using var connection = new NpgsqlConnection(adminBuilder.ConnectionString);
    await connection.OpenAsync();

    await using var existsCommand = new NpgsqlCommand(
        "SELECT 1 FROM pg_database WHERE datname = @db;",
        connection);
    existsCommand.Parameters.AddWithValue("db", database);

    var exists = await existsCommand.ExecuteScalarAsync();
    if (exists is not null)
    {
        return;
    }

    logger.LogWarning("Database {Database} not found. Attempting to create it.", database);
    await using var createCommand = new NpgsqlCommand($"CREATE DATABASE \"{database}\";", connection);
    await createCommand.ExecuteNonQueryAsync();
}

static async Task ResetSchemaAsync(string connectionString)
{
    await using var connection = new NpgsqlConnection(connectionString);
    await connection.OpenAsync();

    await using var command = new NpgsqlCommand(
        "DROP SCHEMA IF EXISTS public CASCADE; CREATE SCHEMA public;",
        connection);
    await command.ExecuteNonQueryAsync();
}

public partial class Program { }
