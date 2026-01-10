using Microsoft.EntityFrameworkCore;
using Theta.Domain.Entities;
using Theta.Domain.Enums;
using Theta.Infrastructure.Persistence;

namespace Theta.Infrastructure.Seed;

public sealed class SeedOptions
{
    public int Users { get; set; }
    public int Trips { get; set; }
    public int Matches { get; set; }
    public int Messages { get; set; }
    public int Notifications { get; set; }
    public int Flags { get; set; }
    public bool Reset { get; set; }
}

public static class SeedGenerator
{
    private static readonly string[] FirstNames =
    [
        "Aria", "Liam", "Noah", "Mia", "Ava", "Ethan", "Leo", "Zoe", "Isha", "Anya", "Ravi", "Tara",
        "Neel", "Kiran", "Riya", "Anil", "Priya", "Ayaan", "Diya", "Eli", "Nora", "Maya", "Omar", "Sana"
    ];

    private static readonly string[] LastNames =
    [
        "Patel", "Sharma", "Singh", "Khan", "Gupta", "Mehta", "Iyer", "Nair", "Das", "Reddy", "Kapoor",
        "Brown", "Johnson", "Lee", "Garcia", "Lopez", "Smith", "Anderson", "Chen", "Wong"
    ];

    private static readonly string[] Languages =
    [
        "English", "Hindi", "Telugu", "Spanish", "French", "Arabic", "Tamil", "Kannada", "Malayalam"
    ];

    private static readonly (string From, string To)[] Routes =
    [
        ("HYD", "JFK"), ("DEL", "SFO"), ("BLR", "JFK"), ("BOM", "EWR"), ("LHR", "JFK"),
        ("DXB", "JFK"), ("SFO", "JFK"), ("LAX", "SEA"), ("BOS", "MIA"), ("ORD", "ATL"),
        ("SIN", "LAX"), ("SYD", "MEL"), ("DXB", "LHR"), ("CDG", "LHR"), ("FRA", "JFK")
    ];

    private static readonly string[] MessageSnippets =
    [
        "Happy to help at arrivals.",
        "I can meet you near baggage claim.",
        "Let me know your terminal.",
        "I will be there 30 minutes early.",
        "I can guide you to the taxi stand.",
        "If you need wheelchair support, I can coordinate.",
        "I speak Telugu and English.",
        "First time flyer, need a bit of guidance.",
        "I can help with check-in kiosks.",
        "Let me know if you need luggage help."
    ];

    public static async Task SeedBulkAsync(ApplicationDbContext context, SeedOptions options)
    {
        if (options.Reset)
        {
            await TruncateAsync(context);
        }

        context.ChangeTracker.AutoDetectChangesEnabled = false;

        var rng = new Random();
        var now = DateTime.UtcNow;

        var existingUsers = await context.Users.CountAsync();
        var targetUsers = Math.Max(options.Users, existingUsers);
        var usersToCreate = targetUsers - existingUsers;

        var newUsers = new List<ApplicationUser>(usersToCreate);
        for (var i = 0; i < usersToCreate; i++)
        {
            var name = $"{Pick(FirstNames, rng)} {Pick(LastNames, rng)}";
            var index = existingUsers + i + 1;
            newUsers.Add(new ApplicationUser
            {
                Id = Guid.NewGuid().ToString(),
                UserName = $"user{index}@example.test",
                Email = $"user{index}@example.test",
                FullName = name,
                CreatedAt = now.AddMinutes(-rng.Next(0, 20000)),
                IsVerified = rng.NextDouble() < 0.35,
                TrustScore = rng.Next(45, 96),
                PasswordHash = null
            });
        }

        await AddInBatches(context, context.Users, newUsers, 500);

        var userIds = await context.Users.Select(u => u.Id).ToListAsync();

        var profiles = new List<UserProfile>(Math.Min(options.Users, userIds.Count));
        foreach (var userId in userIds)
        {
            if (await context.UserProfiles.AnyAsync(p => p.UserId == userId)) continue;
            profiles.Add(new UserProfile
            {
                UserId = userId,
                Bio = "Ready to help fellow travelers.",
                Languages = new[] { Pick(Languages, rng) },
                AgeRange = rng.NextDouble() < 0.5 ? "26-35" : "36-50",
                IsAvailableAsCompanion = rng.NextDouble() < 0.6,
                CreatedAt = now.AddDays(-rng.Next(0, 120)),
                UpdatedAt = now
            });
        }
        await AddInBatches(context, context.UserProfiles, profiles, 500);

        var openTripsTarget = options.Trips;
        var totalTripsTarget = options.Trips + Math.Max(1, options.Trips / 10);
        var trips = new List<TravelRequest>(totalTripsTarget);

        for (var i = 0; i < 200; i++)
        {
            trips.Add(new TravelRequest
            {
                UserId = Pick(userIds, rng),
                OriginAirport = "HYD",
                DestinationAirport = "JFK",
                TravelDate = new DateTime(2026, 1, rng.Next(1, 29), rng.Next(0, 23), 0, 0, DateTimeKind.Utc),
                AssistanceNeeded = AssistanceType.Language,
                Notes = "Language: Telugu. First time flyer.",
                OfferAmount = rng.Next(60, 160),
                Status = TravelStatus.Open,
                CreatedAt = now.AddDays(-rng.Next(1, 25))
            });
        }

        for (var i = trips.Count; i < totalTripsTarget; i++)
        {
            var route = Pick(Routes, rng);
            var travelDate = rng.NextDouble() < 0.8
                ? now.AddDays(rng.Next(1, 120))
                : now.AddDays(rng.Next(121, 360));

            var assistance = PickAssistance(rng);
            var notes = BuildNotes(assistance, rng);

            var status = i < openTripsTarget
                ? TravelStatus.Open
                : (rng.NextDouble() < 0.5 ? TravelStatus.Completed : TravelStatus.Cancelled);

            trips.Add(new TravelRequest
            {
                UserId = Pick(userIds, rng),
                OriginAirport = route.From,
                DestinationAirport = route.To,
                TravelDate = travelDate,
                AssistanceNeeded = assistance,
                Notes = notes,
                OfferAmount = rng.Next(50, 180),
                Status = status,
                CreatedAt = travelDate.AddDays(-rng.Next(1, 30))
            });
        }

        await AddInBatches(context, context.TravelRequests, trips, 500);

        var tripRows = await context.TravelRequests
            .Select(t => new { t.Id, t.UserId })
            .ToListAsync();

        var matches = new List<Match>(options.Matches);
        for (var i = 0; i < options.Matches; i++)
        {
            var trip = Pick(tripRows, rng);
            var companionId = Pick(userIds, rng);
            if (companionId == trip.UserId)
            {
                companionId = Pick(userIds, rng);
            }

            var status = PickMatchStatus(rng);
            matches.Add(new Match
            {
                TripId = trip.Id,
                CompanionId = companionId,
                Status = status,
                Score = rng.Next(60, 99),
                CreatedAt = now.AddDays(-rng.Next(0, 30)),
                AcceptedAt = status == "Accepted" ? now.AddDays(-rng.Next(0, 15)) : null
            });
        }
        await AddInBatches(context, context.Matches, matches, 500);

        var acceptedMatchIds = await context.Matches
            .Where(m => m.Status == "Accepted")
            .Select(m => m.Id)
            .Take(options.Messages / 5 + 1)
            .ToListAsync();

        var chats = new List<Chat>(acceptedMatchIds.Count);
        foreach (var matchId in acceptedMatchIds)
        {
            if (await context.Chats.AnyAsync(c => c.MatchId == matchId)) continue;
            chats.Add(new Chat { MatchId = matchId, CreatedAt = now.AddDays(-rng.Next(0, 14)) });
        }
        await AddInBatches(context, context.Chats, chats, 300);

        var chatIds = await context.Chats.Select(c => c.Id).ToListAsync();
        var messages = new List<Message>(options.Messages);
        for (var i = 0; i < options.Messages; i++)
        {
            messages.Add(new Message
            {
                ChatId = Pick(chatIds, rng),
                SenderId = Pick(userIds, rng),
                Body = Pick(MessageSnippets, rng),
                CreatedAt = now.AddMinutes(-rng.Next(0, 20000)),
                IsFlagged = false
            });
        }
        await AddInBatches(context, context.Messages, messages, 1000);

        var notifications = new List<Notification>(options.Notifications);
        for (var i = 0; i < options.Notifications; i++)
        {
            notifications.Add(new Notification
            {
                UserId = Pick(userIds, rng),
                Type = "Match",
                Title = "New match activity",
                Body = "A traveler viewed your profile.",
                IsRead = rng.NextDouble() < 0.4,
                CreatedAt = now.AddDays(-rng.Next(0, 20))
            });
        }
        await AddInBatches(context, context.Notifications, notifications, 500);

        var flags = new List<Flag>(options.Flags);
        for (var i = 0; i < options.Flags; i++)
        {
            flags.Add(new Flag
            {
                ReporterId = Pick(userIds, rng),
                TargetUserId = Pick(userIds, rng),
                Reason = "Seeded flag for review",
                Status = "Open",
                CreatedAt = now.AddDays(-rng.Next(0, 10))
            });
        }
        await AddInBatches(context, context.Flags, flags, 200);

        var auditLogs = new List<AuditLog>
        {
            new AuditLog
            {
                ActorUserId = null,
                Action = "Seed",
                EntityType = "SeedData",
                EntityId = Guid.NewGuid().ToString(),
                MetadataJson = $"{{\"users\":{options.Users},\"trips\":{options.Trips},\"matches\":{options.Matches}}}",
                CreatedAt = now
            }
        };
        await AddInBatches(context, context.AuditLogs, auditLogs, 50);

        context.ChangeTracker.AutoDetectChangesEnabled = true;
    }

    private static async Task AddInBatches<TEntity>(ApplicationDbContext context, DbSet<TEntity> set, List<TEntity> entities, int batchSize)
        where TEntity : class
    {
        for (var i = 0; i < entities.Count; i += batchSize)
        {
            var chunk = entities.Skip(i).Take(batchSize).ToList();
            if (chunk.Count == 0) continue;
            await set.AddRangeAsync(chunk);
            await context.SaveChangesAsync();
        }
    }

    private static async Task TruncateAsync(ApplicationDbContext context)
    {
        await context.Database.ExecuteSqlRawAsync(
            "TRUNCATE TABLE \"Messages\", \"Chats\", \"Matches\", \"TravelRequests\", \"Notifications\", \"Flags\", \"AuditLogs\", \"UserProfiles\", \"AspNetUsers\" RESTART IDENTITY CASCADE;");
    }

    private static T Pick<T>(IReadOnlyList<T> list, Random rng) => list[rng.Next(list.Count)];

    private static AssistanceType PickAssistance(Random rng)
    {
        var roll = rng.NextDouble();
        if (roll < 0.2) return AssistanceType.Language;
        if (roll < 0.3) return AssistanceType.Wheelchair;
        if (roll < 0.45) return AssistanceType.GeneralSupport;
        if (roll < 0.6) return AssistanceType.Luggage;
        if (roll < 0.75) return AssistanceType.CheckIn;
        if (roll < 0.8) return AssistanceType.Medical;
        return AssistanceType.Navigation;
    }

    private static string BuildNotes(AssistanceType assistance, Random rng)
    {
        return assistance switch
        {
            AssistanceType.Language => rng.NextDouble() < 0.5 ? "Language: Telugu." : "Language: Hindi.",
            AssistanceType.Wheelchair => "Wheelchair assistance requested.",
            AssistanceType.CheckIn => "First time flying, need check-in help.",
            AssistanceType.Medical => "Medical travel support needed.",
            _ => "Looking for general travel help."
        };
    }

    private static string PickMatchStatus(Random rng)
    {
        var roll = rng.NextDouble();
        if (roll < 0.4) return "Proposed";
        if (roll < 0.7) return "Accepted";
        if (roll < 0.9) return "Rejected";
        return "Cancelled";
    }
}
