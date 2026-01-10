using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Theta.Application.Common.Interfaces;
using Theta.Application.DTOs.Profile;
using Theta.Domain.Entities;
using Theta.Infrastructure.Persistence;

namespace Theta.API.Controllers;

[Authorize]
[ApiController]
[Route("api/v1/[controller]")]
public class ProfilesController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public ProfilesController(ApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    [HttpGet("me")]
    public async Task<ActionResult<UserProfileDto>> GetMyProfile()
    {
        var userId = _currentUserService.UserId;
        var user = await _context.Users.FindAsync(userId);
        if (user == null) return NotFound();

        var profile = await _context.UserProfiles.FirstOrDefaultAsync(p => p.UserId == userId);
        
        // Return default if no profile exists yet, or structured DTO
        if (profile == null)
        {
            return Ok(new UserProfileDto(
                userId!,
                user.FullName,
                "",
                Array.Empty<string>(),
                "",
                false,
                user.ProfileImageUrl,
                user.TrustScore,
                user.IsVerified));
        }

        return Ok(new UserProfileDto(
            userId!, 
            user.FullName,
            profile.Bio ?? "",
            profile.Languages,
            profile.AgeRange ?? "",
            profile.IsAvailableAsCompanion,
            user.ProfileImageUrl,
            user.TrustScore,
            user.IsVerified
        ));
    }

    [HttpPost]
    public async Task<ActionResult> UpsertProfile(CreateProfileDto request)
    {
        var userId = _currentUserService.UserId;
        var user = await _context.Users.FindAsync(userId);
        if (user == null) return NotFound();
        var profile = await _context.UserProfiles.FirstOrDefaultAsync(p => p.UserId == userId);

        user.FullName = request.DisplayName;
        user.ProfileImageUrl = request.ProfileImageUrl;

        if (profile == null)
        {
            profile = new UserProfile
            {
                UserId = userId!,
                Bio = request.Bio,
                Languages = request.Languages,
                AgeRange = request.AgeRange,
                ContactPhone = request.ContactPhone,
                IsAvailableAsCompanion = request.IsAvailableAsCompanion,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            _context.UserProfiles.Add(profile);
        }
        else
        {
            profile.Bio = request.Bio;
            profile.Languages = request.Languages;
            profile.AgeRange = request.AgeRange;
            profile.ContactPhone = request.ContactPhone;
            profile.IsAvailableAsCompanion = request.IsAvailableAsCompanion;
            profile.UpdatedAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();
        return Ok();
    }
}
