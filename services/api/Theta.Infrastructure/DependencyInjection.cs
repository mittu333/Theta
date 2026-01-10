using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using Theta.Infrastructure.Persistence;
using Theta.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Theta.Application.Common.Interfaces;
using Theta.Infrastructure.Identity;
using Theta.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Npgsql;

namespace Theta.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var databaseUrl = configuration["DATABASE_URL"];
        var connectionString = !string.IsNullOrWhiteSpace(databaseUrl)
            ? BuildConnectionStringFromDatabaseUrl(databaseUrl)
            : configuration.GetConnectionString("DefaultConnection");

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(
                connectionString,
                b => b.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName)));

        services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.SignIn.RequireConfirmedAccount = false;
                options.Password.RequiredLength = 6;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = false;
            })
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

        services.AddScoped<IAuthService, Identity.AuthService>();
        services.AddScoped<ICurrentUserService, Services.CurrentUserService>();
        services.AddScoped<IVerificationService, Services.VerificationService>();
        services.AddScoped<IPaymentService, Services.PaymentService>();
        services.AddScoped<ITripService, Services.TripService>();
        services.AddScoped<IMatchService, Services.MatchService>();
        services.AddScoped<IChatService, Services.ChatService>();
        services.AddScoped<IFeatureFlagService, Services.FeatureFlagService>();
        services.AddSingleton<IAirportCatalog, Services.AirportCatalog>();
        services.AddHttpContextAccessor();

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = configuration["JwtSettings:Issuer"],
                ValidAudience = configuration["JwtSettings:Audience"],
                IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(
                    System.Text.Encoding.UTF8.GetBytes(configuration["JwtSettings:Secret"]!))
            };
        });

        services.AddAuthorization();

        return services;
    }

    private static string BuildConnectionStringFromDatabaseUrl(string databaseUrl)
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

    private static void ApplyQueryOptions(NpgsqlConnectionStringBuilder builder, string query)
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

    private static void SetChannelBinding(NpgsqlConnectionStringBuilder builder, string value)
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
}
