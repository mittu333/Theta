using FluentAssertions;
using Moq;
using Theta.Application.Common.Interfaces;
using Theta.Domain.Entities;
using Theta.Infrastructure.Services;
using Xunit;

namespace Theta.Tests.Unit.Services;

public class MatchServiceTests
{
    [Fact]
    public void CalculateMatchScore_ShouldCalculateCorrectly()
    {
        // Arrange
        var service = new MatchService(null!, new Mock<IPaymentService>().Object); // Context not needed for this method
        var trip = new TravelRequest();
        var companion = new ApplicationUser 
        { 
            IsVerified = true,
            TrustScore = 80
        };

        // Act
        var score = service.CalculateMatchScore(trip, companion);

        // Assert
        // Base 50 + Verified 30 + Trust (80/100 * 20 = 16) = 96
        score.Should().Be(96);
    }

    [Fact]
    public void CalculateMatchScore_ShouldCapAt100()
    {
        // Arrange
        var service = new MatchService(null!, new Mock<IPaymentService>().Object);
        var trip = new TravelRequest();
        var companion = new ApplicationUser 
        { 
            IsVerified = true,
            TrustScore = 150 // Super trusted
        };

        // Act
        var score = service.CalculateMatchScore(trip, companion);

        // Assert
        score.Should().Be(100);
    }
}
