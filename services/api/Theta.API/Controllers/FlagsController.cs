using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Theta.Application.Common.Interfaces;
using Theta.Application.DTOs.Trips;
using Theta.Domain.Entities;
using Theta.Infrastructure.Persistence;

namespace Theta.API.Controllers;

[Authorize]
[ApiController]
[Route("api/v1/[controller]")]
public class FlagsController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public FlagsController(ApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    [HttpPost]
    public async Task<IActionResult> CreateFlag(CreateFlagDto request)
    {
        var flag = new Flag
        {
            ReporterId = _currentUser.UserId!,
            TargetUserId = request.TargetUserId,
            MatchId = request.MatchId,
            MessageId = request.MessageId,
            Reason = request.Reason,
            Status = "Open",
            CreatedAt = DateTime.UtcNow
        };

        _context.Flags.Add(flag);
        await _context.SaveChangesAsync();
        return Ok();
    }
}
