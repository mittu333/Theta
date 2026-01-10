using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Theta.Domain.Entities;
using Theta.Infrastructure.Persistence;

namespace Theta.API.Controllers;

[Authorize(Roles = "Admin")]
[ApiController]
[Route("api/v1/[controller]")]
public class AdminController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public AdminController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet("stats")]
    public async Task<ActionResult> GetStats()
    {
        var users = await _context.Users.CountAsync();
        var trips = await _context.TravelRequests.CountAsync();
        var matches = await _context.Matches.CountAsync();
        var payments = await _context.Payments.SumAsync(p => p.Amount);

        return Ok(new { users, trips, matches, revenue = payments });
    }

    [HttpGet("users")]
    public async Task<ActionResult> GetUsers()
    {
        var users = await _context.Users
            .OrderByDescending(u => u.CreatedAt)
            .Take(50)
            .Select(u => new { id = u.Id, email = u.Email, fullName = u.FullName, isBanned = u.IsBanned, isVerified = u.IsVerified, trustScore = u.TrustScore })
            .ToListAsync();
        return Ok(users);
    }

    [HttpPost("users/{userId}/ban")]
    public async Task<IActionResult> BanUser(string userId)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user == null) return NotFound();

        user.IsBanned = true;
        _context.AuditLogs.Add(new AuditLog
        {
            ActorUserId = User.FindFirstValue(ClaimTypes.NameIdentifier),
            Action = "BanUser",
            EntityType = "User",
            EntityId = userId,
            MetadataJson = "User banned by admin",
            CreatedAt = DateTime.UtcNow
        });
        await _context.SaveChangesAsync();
        return Ok();
    }

    [HttpGet("flags")]
    public async Task<ActionResult> GetFlagsQueue()
    {
        var flags = await _context.Flags
            .Where(f => f.Status == "Open")
            .OrderBy(f => f.CreatedAt)
            .ToListAsync();
        return Ok(flags);
    }

    [HttpPost("flags/{id}/resolve")]
    public async Task<IActionResult> ResolveFlag(int id, [FromQuery] string status = "Resolved")
    {
        var flag = await _context.Flags.FindAsync(id);
        if (flag == null) return NotFound();

        flag.Status = status;
        flag.ResolvedAt = DateTime.UtcNow;

        _context.AuditLogs.Add(new AuditLog
        {
            ActorUserId = User.FindFirstValue(ClaimTypes.NameIdentifier),
            Action = "ResolveFlag",
            EntityType = "Flag",
            EntityId = id.ToString(),
            MetadataJson = $"Flag marked {status}",
            CreatedAt = DateTime.UtcNow
        });

        await _context.SaveChangesAsync();
        return Ok();
    }

    [HttpGet("audit")]
    public async Task<ActionResult> GetAuditLog()
    {
        var audit = await _context.AuditLogs
            .OrderByDescending(a => a.CreatedAt)
            .Take(200)
            .ToListAsync();
        return Ok(audit);
    }
}
