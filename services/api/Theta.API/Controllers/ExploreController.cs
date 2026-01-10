using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Theta.Application.Common.Interfaces;
using Theta.Application.DTOs.Trips;

namespace Theta.API.Controllers;

[AllowAnonymous]
[ApiController]
[Route("api/v1/explore")]
public class ExploreController : ControllerBase
{
    private readonly ITripService _tripService;

    public ExploreController(ITripService tripService)
    {
        _tripService = tripService;
    }

    [HttpGet("stats")]
    public async Task<ActionResult<ExploreStatsDto>> GetStats()
    {
        return Ok(await _tripService.GetExploreStatsAsync());
    }
}
