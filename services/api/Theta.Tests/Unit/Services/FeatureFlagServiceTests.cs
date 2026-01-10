using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Theta.Infrastructure.Services;
using Xunit;

namespace Theta.Tests.Unit.Services;

public class FeatureFlagServiceTests
{
    [Fact]
    public void GetFlags_ShouldDisableContactUnlock_WhenPaymentsOff()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["FeatureFlags:PaymentsEnabled"] = "false",
                ["FeatureFlags:ContactUnlockEnabled"] = "true",
                ["FeatureFlags:CreditsEnabled"] = "true"
            })
            .Build();

        var service = new FeatureFlagService(config);
        var flags = service.GetFlags();

        flags.PaymentsEnabled.Should().BeFalse();
        flags.ContactUnlockEnabled.Should().BeFalse();
        flags.CreditsEnabled.Should().BeTrue();
    }
}
