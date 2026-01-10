using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Theta.Domain.Entities;
using Theta.Domain.Enums;
using Theta.Infrastructure.Persistence;

namespace Theta.Infrastructure.Seed;

public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        await context.Database.EnsureCreatedAsync();

        if (!await roleManager.RoleExistsAsync("Admin"))
        {
            await roleManager.CreateAsync(new IdentityRole("Admin"));
        }

        var traveler = await EnsureUser(userManager, "traveler@demo.com", "Demo123!", "Traveler Demo");
        var companion = await EnsureUser(userManager, "companion@demo.com", "Demo123!", "Companion Demo");
        var admin = await EnsureUser(userManager, "admin@demo.com", "Demo123!", "Admin Demo");

        if (!await userManager.IsInRoleAsync(admin, "Admin"))
        {
            await userManager.AddToRoleAsync(admin, "Admin");
        }

        await EnsureProfile(context, traveler.Id, "Traveler Demo", new[] { "English" }, "26-35", true);
        await EnsureProfile(context, companion.Id, "Companion Demo", new[] { "English", "Spanish" }, "26-35", true);

        var seedTrips = new List<TravelRequest>
        {
            new()
            {
                UserId = traveler.Id,
                OriginAirport = "HYD",
                DestinationAirport = "JFK",
                TravelDate = new DateTime(2026, 1, 12, 8, 0, 0, DateTimeKind.Utc),
                AssistanceNeeded = AssistanceType.Luggage,
                Notes = "Traveling with two bags, need help at JFK.",
                OfferAmount = 90,
                Status = TravelStatus.Open,
                CreatedAt = DateTime.UtcNow.AddDays(-5)
            },
            new()
            {
                UserId = traveler.Id,
                OriginAirport = "HYD",
                DestinationAirport = "JFK",
                TravelDate = new DateTime(2026, 1, 22, 5, 0, 0, DateTimeKind.Utc),
                AssistanceNeeded = AssistanceType.CheckIn,
                Notes = "First time flying, need check-in guidance.",
                OfferAmount = 70,
                Status = TravelStatus.Open,
                CreatedAt = DateTime.UtcNow.AddDays(-4)
            },
            new()
            {
                UserId = traveler.Id,
                OriginAirport = "SFO",
                DestinationAirport = "JFK",
                TravelDate = new DateTime(2026, 1, 18, 17, 0, 0, DateTimeKind.Utc),
                AssistanceNeeded = AssistanceType.Navigation,
                Notes = "Need help navigating JFK terminals.",
                OfferAmount = 110,
                Status = TravelStatus.Open,
                CreatedAt = DateTime.UtcNow.AddDays(-3)
            },
            new()
            {
                UserId = traveler.Id,
                OriginAirport = "LAX",
                DestinationAirport = "SEA",
                TravelDate = new DateTime(2026, 1, 9, 14, 0, 0, DateTimeKind.Utc),
                AssistanceNeeded = AssistanceType.GeneralSupport,
                Notes = "Meet at arrivals, help with directions.",
                OfferAmount = 60,
                Status = TravelStatus.Open,
                CreatedAt = DateTime.UtcNow.AddDays(-7)
            },
            new()
            {
                UserId = traveler.Id,
                OriginAirport = "BOS",
                DestinationAirport = "MIA",
                TravelDate = new DateTime(2026, 1, 28, 12, 0, 0, DateTimeKind.Utc),
                AssistanceNeeded = AssistanceType.Language,
                Notes = "Spanish assistance preferred.",
                OfferAmount = 85,
                Status = TravelStatus.Open,
                CreatedAt = DateTime.UtcNow.AddDays(-2)
            },
            new()
            {
                UserId = traveler.Id,
                OriginAirport = "LHR",
                DestinationAirport = "CDG",
                TravelDate = new DateTime(2026, 1, 14, 10, 0, 0, DateTimeKind.Utc),
                AssistanceNeeded = AssistanceType.Language,
                Notes = "English speaker traveling to Paris.",
                OfferAmount = 75,
                Status = TravelStatus.Open,
                CreatedAt = DateTime.UtcNow.AddDays(-6)
            },
            new()
            {
                UserId = traveler.Id,
                OriginAirport = "DXB",
                DestinationAirport = "SIN",
                TravelDate = new DateTime(2026, 1, 16, 22, 0, 0, DateTimeKind.Utc),
                AssistanceNeeded = AssistanceType.Navigation,
                Notes = "Connection help needed.",
                OfferAmount = 95,
                Status = TravelStatus.Open,
                CreatedAt = DateTime.UtcNow.AddDays(-1)
            },
            new()
            {
                UserId = traveler.Id,
                OriginAirport = "ORD",
                DestinationAirport = "ATL",
                TravelDate = new DateTime(2026, 1, 19, 9, 0, 0, DateTimeKind.Utc),
                AssistanceNeeded = AssistanceType.Wheelchair,
                Notes = "Wheelchair assistance requested.",
                OfferAmount = 100,
                Status = TravelStatus.Open,
                CreatedAt = DateTime.UtcNow.AddDays(-8)
            },
            new()
            {
                UserId = traveler.Id,
                OriginAirport = "DEL",
                DestinationAirport = "LAX",
                TravelDate = new DateTime(2026, 1, 26, 6, 0, 0, DateTimeKind.Utc),
                AssistanceNeeded = AssistanceType.Medical,
                Notes = "Medical support needed during layover.",
                OfferAmount = 130,
                Status = TravelStatus.Open,
                CreatedAt = DateTime.UtcNow.AddDays(-9)
            },
            new()
            {
                UserId = traveler.Id,
                OriginAirport = "SYD",
                DestinationAirport = "MEL",
                TravelDate = new DateTime(2026, 1, 11, 3, 0, 0, DateTimeKind.Utc),
                AssistanceNeeded = AssistanceType.GeneralSupport,
                Notes = "Help finding ground transport.",
                OfferAmount = 55,
                Status = TravelStatus.Open,
                CreatedAt = DateTime.UtcNow.AddDays(-10)
            }
        };

        foreach (var seedTrip in seedTrips)
        {
            var exists = await context.TravelRequests.AnyAsync(t =>
                t.OriginAirport == seedTrip.OriginAirport &&
                t.DestinationAirport == seedTrip.DestinationAirport &&
                t.TravelDate == seedTrip.TravelDate);
            if (!exists)
            {
                context.TravelRequests.Add(seedTrip);
            }
        }

        await context.SaveChangesAsync();

        var trip = await context.TravelRequests
            .OrderByDescending(t => t.CreatedAt)
            .FirstAsync(t => t.UserId == traveler.Id);

        var match = await context.Matches.FirstOrDefaultAsync(m => m.TripId == trip.Id && m.CompanionId == companion.Id);
        if (match == null)
        {
            match = new Match
            {
                TripId = trip.Id,
                CompanionId = companion.Id,
                Status = "Accepted",
                Score = 92,
                CreatedAt = DateTime.UtcNow,
                AcceptedAt = DateTime.UtcNow
            };
            context.Matches.Add(match);
            await context.SaveChangesAsync();
        }

        if (!await context.Chats.AnyAsync(c => c.MatchId == match.Id))
        {
            context.Chats.Add(new Chat { MatchId = match.Id, CreatedAt = DateTime.UtcNow });
            await context.SaveChangesAsync();
        }

        if (!await context.Flags.AnyAsync())
        {
            context.Flags.Add(new Flag
            {
                ReporterId = traveler.Id,
                TargetUserId = companion.Id,
                MatchId = match.Id,
                Reason = "Sample flag for review",
                Status = "Open",
                CreatedAt = DateTime.UtcNow
            });
            await context.SaveChangesAsync();
        }
    }

    private static async Task<ApplicationUser> EnsureUser(UserManager<ApplicationUser> userManager, string email, string password, string fullName)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user != null) return user;

        user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            FullName = fullName,
            IsVerified = true,
            TrustScore = 80
        };
        var result = await userManager.CreateAsync(user, password);
        if (!result.Succeeded)
        {
            throw new Exception(string.Join(", ", result.Errors.Select(e => e.Description)));
        }
        return user;
    }

    private static async Task EnsureProfile(ApplicationDbContext context, string userId, string displayName, string[] languages, string ageRange, bool isAvailable)
    {
        var profile = await context.UserProfiles.FirstOrDefaultAsync(p => p.UserId == userId);
        if (profile == null)
        {
            profile = new UserProfile
            {
                UserId = userId,
                Bio = $"{displayName} ready to help.",
                Languages = languages,
                AgeRange = ageRange,
                ContactPhone = null,
                IsAvailableAsCompanion = isAvailable,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            context.UserProfiles.Add(profile);
            await context.SaveChangesAsync();
        }
    }
}
