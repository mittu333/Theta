using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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

        return Ok(new { Users = users, Trips = trips, Matches = matches, Revenue = payments });
    }

    [HttpGet("verification/queue")]
    public async Task<ActionResult> GetVerificationQueue()
    {
        var params_ = await _context.VerificationSubmissions
            .Where(x => x.Status == "Pending")
            .OrderBy(x => x.SubmittedAt)
            .ToListAsync();
        return Ok(params_);
    }

    [HttpPost("verification/{userId}/approve")]
    public async Task<IActionResult> ApproveUser(string userId)
    {
        var sub = await _context.VerificationSubmissions.FirstOrDefaultAsync(x => x.UserId == userId);
        if (sub != null)
        {
            sub.Status = "Verified";
            sub.ReviewedAt = DateTime.UtcNow;
            
            var user = await _context.Users.FindAsync(userId);
            if (user != null)
            {
                user.IsVerified = true;
                user.TrustScore = 100; // Boost score
            }
            
            await _context.SaveChangesAsync();
        }
        return Ok();
    }
}
