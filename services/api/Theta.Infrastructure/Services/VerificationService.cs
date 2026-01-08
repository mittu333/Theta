using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Theta.Application.Common.Interfaces;
using Theta.Application.DTOs.Verification;
using Theta.Domain.Entities;
using Theta.Infrastructure.Persistence;

namespace Theta.Infrastructure.Services;

public class VerificationService : IVerificationService
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _environment;

    public VerificationService(ApplicationDbContext context, IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
    }

    public async Task<VerificationStatusDto> GetStatusAsync(string userId)
    {
        var submission = await _context.VerificationSubmissions
            .FirstOrDefaultAsync(x => x.UserId == userId);
        
        if (submission == null) return new VerificationStatusDto { Status = "Unverified" };

        return new VerificationStatusDto
        {
            Status = submission.Status,
            FrontUrl = submission.IdFrontUrl,
            BackUrl = submission.IdBackUrl,
            SelfieUrl = submission.SelfieUrl,
            Notes = submission.Notes
        };
    }

    public async Task<VerificationStatusDto> UploadIdAsync(string userId, UploadIdDto request)
    {
        var path = await SaveFileAsync(request.File, userId, $"id_{request.Side}");
        
        var submission = await GetOrCreateSubmission(userId);
        if (request.Side == "front") submission.IdFrontUrl = path;
        else submission.IdBackUrl = path;

        await _context.SaveChangesAsync();
        return await GetStatusAsync(userId);
    }

    public async Task<VerificationStatusDto> UploadSelfieAsync(string userId, UploadSelfieDto request)
    {
        var path = await SaveFileAsync(request.File, userId, "selfie");
        
        var submission = await GetOrCreateSubmission(userId);
        submission.SelfieUrl = path;
        
        await _context.SaveChangesAsync();
        return await GetStatusAsync(userId);
    }

    public async Task SubmitAsync(string userId)
    {
        var submission = await GetOrCreateSubmission(userId);
        submission.Status = "Pending";
        submission.SubmittedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        
        // Update user IsVerified flag or trust score logic here if needed, 
        // typically user is NOT verified until admin reviews.
    }

    private async Task<VerificationSubmission> GetOrCreateSubmission(string userId)
    {
        var submission = await _context.VerificationSubmissions
            .FirstOrDefaultAsync(x => x.UserId == userId);

        if (submission == null)
        {
            submission = new VerificationSubmission { UserId = userId };
            _context.VerificationSubmissions.Add(submission);
        }
        return submission;
    }

    private async Task<string> SaveFileAsync(Microsoft.AspNetCore.Http.IFormFile file, string userId, string type)
    {
        var uploadsFolder = Path.Combine(_environment.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot"), "uploads", userId);
        Directory.CreateDirectory(uploadsFolder);

        var ext = Path.GetExtension(file.FileName);
        var fileName = $"{type}_{Guid.NewGuid()}{ext}";
        var filePath = Path.Combine(uploadsFolder, fileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        return $"/uploads/{userId}/{fileName}";
    }
}
