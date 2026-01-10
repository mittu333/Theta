using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Theta.Infrastructure.Persistence;
using Theta.Infrastructure.Services;
using Theta.Domain.Entities;
using Theta.Domain.Enums;

namespace Theta.Tests.Unit.Services;

public class TripServiceTests
{
    private static ApplicationDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options);
    }

    [Fact]
    public async Task GetPublicTripsAsync_ShouldReturnPaginatedResults()
    {
        await using var context = CreateContext();
        var user = new ApplicationUser { Id = "user", FullName = "Seed User", TrustScore = 75, IsVerified = true };
        context.Users.Add(user);
        context.TravelRequests.AddRange(Enumerable.Range(0, 40).Select(i => new TravelRequest
        {
            UserId = "user",
            User = user,
            OriginAirport = "HYD",
            DestinationAirport = "JFK",
            TravelDate = DateTime.UtcNow.AddDays(i),
            AssistanceNeeded = AssistanceType.Language,
            Notes = "Language: Telugu.",
            OfferAmount = 50,
            Status = TravelStatus.Open,
            CreatedAt = DateTime.UtcNow.AddMinutes(-i)
        }));
        await context.SaveChangesAsync();

        var service = new TripService(context);
        var result = await service.GetPublicTripsAsync("HYD", "JFK", null, null, 1, 25, "recent");

        result.Items.Should().HaveCount(25);
        result.Total.Should().Be(40);
    }

    [Fact]
    public async Task GetPublicTripsAsync_ShouldFilterByDateRange()
    {
        await using var context = CreateContext();
        var start = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var end = new DateTime(2026, 1, 31, 0, 0, 0, DateTimeKind.Utc);
        var user = new ApplicationUser { Id = "user", FullName = "Seed User", TrustScore = 75, IsVerified = false };
        context.Users.Add(user);
        context.TravelRequests.AddRange(
            new TravelRequest
            {
                UserId = "user",
                User = user,
                OriginAirport = "HYD",
                DestinationAirport = "JFK",
                TravelDate = new DateTime(2026, 1, 15, 0, 0, 0, DateTimeKind.Utc),
                AssistanceNeeded = AssistanceType.Language,
                Status = TravelStatus.Open
            },
            new TravelRequest
            {
                UserId = "user",
                User = user,
                OriginAirport = "HYD",
                DestinationAirport = "JFK",
                TravelDate = new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc),
                AssistanceNeeded = AssistanceType.Language,
                Status = TravelStatus.Open
            }
        );
        await context.SaveChangesAsync();

        var service = new TripService(context);
        var result = await service.GetPublicTripsAsync("HYD", "JFK", start, end, 1, 25, "recent");

        result.Items.Should().HaveCount(1);
    }
}
