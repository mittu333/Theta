using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Theta.Application.Common.Interfaces;
using Theta.Application.DTOs.Trips;

namespace Theta.API.Controllers;

[Authorize]
[ApiController]
[Route("api/v1/[controller]")]
public class TripsController : ControllerBase
{
    private readonly ITripService _tripService;
    private readonly ICurrentUserService _currentUser;

    public TripsController(ITripService tripService, ICurrentUserService currentUser)
    {
        _tripService = tripService;
        _currentUser = currentUser;
    }

    [HttpGet]
    public async Task<ActionResult<List<TripDto>>> GetTrips([FromQuery] string? userId)
    {
        return Ok(await _tripService.GetTripsAsync(userId));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TripDto>> GetTrip(int id)
    {
        return Ok(await _tripService.GetTripAsync(id));
    }

    [HttpPost]
    public async Task<ActionResult<TripDto>> CreateTrip(CreateTripDto request)
    {
        return Ok(await _tripService.CreateTripAsync(_currentUser.UserId!, request));
    }

    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] string status)
    {
        await _tripService.UpdateTripStatusAsync(id, _currentUser.UserId!, status);
        return Ok();
    }
}
