using Microsoft.Extensions.Configuration;
using Theta.Application.Common.Interfaces;
using Theta.Application.DTOs.Trips;

namespace Theta.Infrastructure.Services;

public class FeatureFlagService : IFeatureFlagService
{
    private readonly IConfiguration _configuration;

    public FeatureFlagService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public FeatureFlagsDto GetFlags()
    {
        var paymentsEnabled = GetBool("FeatureFlags:PaymentsEnabled", "PAYMENTS_ENABLED");
        var creditsEnabled = GetBool("FeatureFlags:CreditsEnabled", "CREDITS_ENABLED");
        var contactUnlockEnabled = paymentsEnabled && GetBool("FeatureFlags:ContactUnlockEnabled", "CONTACT_UNLOCK_ENABLED");

        return new FeatureFlagsDto
        {
            PaymentsEnabled = paymentsEnabled,
            CreditsEnabled = creditsEnabled,
            ContactUnlockEnabled = contactUnlockEnabled
        };
    }

    private bool GetBool(string configKey, string envKey)
    {
        var envValue = _configuration[envKey];
        if (bool.TryParse(envValue, out var envBool)) return envBool;
        return bool.TryParse(_configuration[configKey], out var value) && value;
    }
}
