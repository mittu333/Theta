using Microsoft.AspNetCore.Mvc;
using Theta.Application.Common.Interfaces;

namespace Theta.API.Controllers;

[ApiController]
[Route("api/v1/config")]
public class ConfigController : ControllerBase
{
    private readonly IFeatureFlagService _featureFlags;

    public ConfigController(IFeatureFlagService featureFlags)
    {
        _featureFlags = featureFlags;
    }

    [HttpGet("features")]
    public IActionResult GetFeatures()
    {
        return Ok(_featureFlags.GetFlags());
    }
}
