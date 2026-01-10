using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Theta.Application.DTOs.Trips;
using Theta.Infrastructure.Persistence;

namespace Theta.API.Controllers;

[Authorize]
[ApiController]
[Route("api/v1/[controller]")]
public class ContactsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public ContactsController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<PaginatedResult<ContactDto>>> GetContacts(
        [FromQuery] string? q,
        [FromQuery] string? ageRange,
        [FromQuery] string? language,
        [FromQuery] bool verifiedOnly = false,
        [FromQuery] int? trustMin = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 12)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 12;
        if (pageSize > 50) pageSize = 50;

        var query = _context.UserProfiles
            .AsNoTracking()
            .Include(p => p.User)
            .Where(p => p.IsAvailableAsCompanion);

        if (!string.IsNullOrWhiteSpace(q))
        {
            var search = q.Trim().ToLowerInvariant();
            query = query.Where(p => p.User.FullName.ToLower().Contains(search));
        }

        if (!string.IsNullOrWhiteSpace(ageRange))
        {
            query = query.Where(p => p.AgeRange == ageRange);
        }

        if (!string.IsNullOrWhiteSpace(language))
        {
            var langs = language.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (langs.Length > 0)
            {
                query = query.Where(p => langs.Any(lang => p.Languages.Contains(lang)));
            }
        }

        if (verifiedOnly)
        {
            query = query.Where(p => p.User.IsVerified);
        }

        if (trustMin.HasValue)
        {
            query = query.Where(p => p.User.TrustScore >= trustMin.Value);
        }

        var total = await query.CountAsync();
        var profiles = await query
            .OrderByDescending(p => p.User.TrustScore)
            .ThenByDescending(p => p.User.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new ContactDto
            {
                Id = p.UserId,
                DisplayName = p.User.FullName,
                AgeRange = p.AgeRange ?? string.Empty,
                Languages = p.Languages.ToList(),
                IsVerified = p.User.IsVerified,
                TrustScore = p.User.TrustScore,
                AvatarUrl = p.User.ProfileImageUrl
            })
            .ToListAsync();

        return Ok(new PaginatedResult<ContactDto>
        {
            Items = profiles,
            Page = page,
            PageSize = pageSize,
            Total = total
        });
    }
}
