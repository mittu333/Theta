using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Theta.Application.Common.Interfaces;
using Theta.Application.DTOs.Trips;

namespace Theta.API.Controllers;

[Authorize]
[ApiController]
[Route("api/v1/[controller]")]
public class MatchesController : ControllerBase
{
    private readonly IMatchService _matchService;
    private readonly ICurrentUserService _currentUser;

    public MatchesController(IMatchService matchService, ICurrentUserService currentUser)
    {
        _matchService = matchService;
        _currentUser = currentUser;
    }

    [HttpGet]
    public async Task<ActionResult<List<MatchDto>>> GetMatches()
    {
        return Ok(await _matchService.GetMatchesAsync(_currentUser.UserId!));
    }

    [HttpPost("propose")]
    public async Task<ActionResult<MatchDto>> ProposeMatch(ProposeMatchDto request)
    {
        return Ok(await _matchService.ProposeMatchAsync(_currentUser.UserId!, request));
    }

    [HttpPost("{id}/accept")]
    public async Task<IActionResult> AcceptMatch(int id)
    {
        await _matchService.AcceptMatchAsync(id, _currentUser.UserId!);
        return Ok();
    }

    [HttpPost("{id}/reject")]
    public async Task<IActionResult> RejectMatch(int id)
    {
        await _matchService.RejectMatchAsync(id, _currentUser.UserId!);
        return Ok();
    }
}
