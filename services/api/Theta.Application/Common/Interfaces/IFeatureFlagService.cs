using Theta.Application.DTOs.Trips;

namespace Theta.Application.Common.Interfaces;

public interface IFeatureFlagService
{
    FeatureFlagsDto GetFlags();
}
