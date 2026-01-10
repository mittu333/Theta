using Microsoft.EntityFrameworkCore;
using Theta.Application.Common.Interfaces;
using Theta.Application.DTOs.Trips;
using Theta.Domain.Entities;
using Theta.Infrastructure.Persistence;

namespace Theta.Infrastructure.Services;

public class MatchService : IMatchService
{
    private readonly ApplicationDbContext _context;
    private readonly IPaymentService _paymentService;

    public MatchService(ApplicationDbContext context, IPaymentService paymentService)
    {
        _context = context;
        _paymentService = paymentService;
    }

    public async Task<List<MatchDto>> GetMatchesAsync(string userId)
    {
        var matches = await _context.Matches
            .Where(m => m.CompanionId == userId || m.Trip.UserId == userId)
            .Include(m => m.Trip)
            .Include(m => m.Companion)
            .ToListAsync();

        return matches.Select(m => new MatchDto
        {
            Id = m.Id,
            TripId = m.TripId,
            CompanionId = m.CompanionId,
            Status = m.Status,
            Score = m.Score
        }).ToList();
    }

    public async Task<MatchDto> ProposeMatchAsync(string userId, ProposeMatchDto request)
    {
        var existing = await _context.Matches
            .FirstOrDefaultAsync(m => m.TripId == request.TripId && m.CompanionId == userId);
        
        if (existing != null) throw new Exception("Already proposed");

        var trip = await _context.TravelRequests.FindAsync(request.TripId);
        if (trip == null) throw new Exception("Trip not found");

        var companion = await _context.Users.FindAsync(userId);
        if (companion == null) throw new Exception("Companion not found");

        var score = CalculateMatchScore(trip, companion);

        var match = new Match
        {
            TripId = request.TripId,
            CompanionId = userId,
            Status = "Proposed",
            Score = score, 
            CreatedAt = DateTime.UtcNow
        };

        _context.Matches.Add(match);
        await _context.SaveChangesAsync();

        return new MatchDto
        {
            Id = match.Id,
            TripId = match.TripId,
            CompanionId = match.CompanionId,
            Status = match.Status,
            Score = match.Score
        };
    }

    public decimal CalculateMatchScore(TravelRequest trip, ApplicationUser companion)
    {
        decimal score = 50; // Base score

        // 1. Verification Bonus (+30)
        if (companion.IsVerified) score += 30;

        // 2. Trust Score Weight (+20 max)
        score += (companion.TrustScore / 100m) * 20;

        // 3. Language Match (Mocked logic as Languages is text[])
        // In real app, check intersection. For now, assume English match logic if available.

        // Cap at 100
        if (score > 100) score = 100;

        return Math.Round(score, 1);
    }

    public async Task AcceptMatchAsync(int matchId, string userId)
    {
        var match = await _context.Matches.Include(m => m.Trip).FirstOrDefaultAsync(m => m.Id == matchId);
        if (match == null || match.Trip.UserId != userId) throw new Exception("Match not found or access denied");

        match.Status = "Accepted";
        match.AcceptedAt = DateTime.UtcNow;

        // Create Chat
        if (!await _context.Chats.AnyAsync(c => c.MatchId == match.Id))
        {
            var chat = new Chat { MatchId = match.Id };
            _context.Chats.Add(chat);
        }

        await _context.SaveChangesAsync();
    }

    public async Task RejectMatchAsync(int matchId, string userId)
    {
        var match = await _context.Matches.Include(m => m.Trip).FirstOrDefaultAsync(m => m.Id == matchId);
        if (match == null || match.Trip.UserId != userId) throw new Exception("Match not found or access denied");

        match.Status = "Rejected";
        await _context.SaveChangesAsync();
    }

    public async Task CancelMatchAsync(int matchId, string userId)
    {
        var match = await _context.Matches.Include(m => m.Trip).FirstOrDefaultAsync(m => m.Id == matchId);
        if (match == null) throw new Exception("Match not found");
        if (match.Trip.UserId != userId && match.CompanionId != userId) throw new Exception("Access denied");

        match.Status = "Cancelled";
        await _context.SaveChangesAsync();
    }

    public async Task CompleteMatchAsync(int matchId, string userId)
    {
        var match = await _context.Matches.Include(m => m.Trip).FirstOrDefaultAsync(m => m.Id == matchId);
        if (match == null) throw new Exception("Match not found");
        if (match.Trip.UserId != userId && match.CompanionId != userId) throw new Exception("Access denied");

        match.Status = "Completed";
        match.CompletedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
    }

    public async Task UnlockContactAsync(int matchId, string userId)
    {
        var match = await _context.Matches.Include(m => m.Trip).FirstOrDefaultAsync(m => m.Id == matchId);
        if (match == null) throw new Exception("Match not found");
        if (match.Trip.UserId != userId && match.CompanionId != userId) throw new Exception("Access denied");
        if (match.Status != "Accepted") throw new Exception("Match must be accepted");

        await _paymentService.UseCreditAsync(userId, matchId);
    }

    public async Task<MatchContactDto> GetMatchContactAsync(int matchId, string userId, bool contactUnlockEnabled)
    {
        var match = await _context.Matches
            .Include(m => m.Trip)
            .ThenInclude(t => t.User)
            .Include(m => m.Companion)
            .FirstOrDefaultAsync(m => m.Id == matchId);
        if (match == null) throw new Exception("Match not found");

        if (match.Trip.UserId != userId && match.CompanionId != userId) throw new Exception("Access denied");

        if (contactUnlockEnabled)
        {
            var unlocked = await _context.ContactUnlocks.AnyAsync(u => u.MatchId == matchId && u.UnlockedByUserId == userId);
            if (!unlocked) throw new Exception("Contact not unlocked");
        }

        var otherUser = match.Trip.UserId == userId ? match.Companion : match.Trip.User;
        var profile = await _context.UserProfiles.FirstOrDefaultAsync(p => p.UserId == otherUser.Id);

        return new MatchContactDto
        {
            MatchId = matchId,
            ContactName = otherUser.FullName,
            ContactEmail = otherUser.Email,
            ContactPhone = profile?.ContactPhone
        };
    }

}
