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
    private readonly IAirportCatalog _airportCatalog;

    public TripsController(ITripService tripService, ICurrentUserService currentUser, IAirportCatalog airportCatalog)
    {
        _tripService = tripService;
        _currentUser = currentUser;
        _airportCatalog = airportCatalog;
    }

    [HttpGet]
    public async Task<ActionResult<List<TripDto>>> GetTrips([FromQuery] string? userId)
    {
        var resolvedUserId = string.IsNullOrWhiteSpace(userId) ? _currentUser.UserId : userId;
        return Ok(await _tripService.GetTripsAsync(resolvedUserId));
    }

    [AllowAnonymous]
    [HttpGet("public")]
    public async Task<ActionResult<PaginatedResult<PublicTripDto>>> GetPublicTrips(
        [FromQuery] string? from,
        [FromQuery] string? to,
        [FromQuery] DateTime? start,
        [FromQuery] DateTime? end,
        [FromQuery] string? sort,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 12)
    {
        if (!string.IsNullOrWhiteSpace(from) && !_airportCatalog.IsValid(from))
        {
            return BadRequest(new { message = "Invalid from airport code." });
        }
        if (!string.IsNullOrWhiteSpace(to) && !_airportCatalog.IsValid(to))
        {
            return BadRequest(new { message = "Invalid to airport code." });
        }
        return Ok(await _tripService.GetPublicTripsAsync(from, to, start, end, page, pageSize, sort));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TripDto>> GetTrip(int id)
    {
        return Ok(await _tripService.GetTripAsync(id));
    }

    [HttpPost]
    public async Task<ActionResult<TripDto>> CreateTrip(CreateTripDto request)
    {
        if (!_airportCatalog.IsValid(request.FromAirport) || !_airportCatalog.IsValid(request.ToAirport))
        {
            return BadRequest(new { message = "Invalid airport code." });
        }
        var created = await _tripService.CreateTripAsync(_currentUser.UserId!, request);
        return CreatedAtAction(nameof(GetTrip), new { id = created.Id }, created);
    }

    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] string status)
    {
        await _tripService.UpdateTripStatusAsync(id, _currentUser.UserId!, status);
        return Ok();
    }
}
