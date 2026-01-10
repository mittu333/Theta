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
    private readonly IFeatureFlagService _featureFlags;

    public MatchesController(IMatchService matchService, ICurrentUserService currentUser, IFeatureFlagService featureFlags)
    {
        _matchService = matchService;
        _currentUser = currentUser;
        _featureFlags = featureFlags;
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

    [HttpPost("{id}/cancel")]
    public async Task<IActionResult> CancelMatch(int id)
    {
        await _matchService.CancelMatchAsync(id, _currentUser.UserId!);
        return Ok();
    }

    [HttpPost("{id}/complete")]
    public async Task<IActionResult> CompleteMatch(int id)
    {
        await _matchService.CompleteMatchAsync(id, _currentUser.UserId!);
        return Ok();
    }

    [HttpPost("{id}/unlock-contact")]
    public async Task<IActionResult> UnlockContact(int id)
    {
        var flags = _featureFlags.GetFlags();
        if (!flags.ContactUnlockEnabled)
        {
            return StatusCode(501, new { code = "feature_disabled", message = "Contact unlock is not available yet." });
        }

        await _matchService.UnlockContactAsync(id, _currentUser.UserId!);
        return Ok();
    }

    [HttpGet("{id}/contact")]
    public async Task<ActionResult<MatchContactDto>> GetContact(int id)
    {
        var flags = _featureFlags.GetFlags();
        if (!flags.ContactUnlockEnabled)
        {
            return StatusCode(501, new { code = "feature_disabled", message = "Contact details are not available yet." });
        }

        return Ok(await _matchService.GetMatchContactAsync(id, _currentUser.UserId!, flags.ContactUnlockEnabled));
    }
}
