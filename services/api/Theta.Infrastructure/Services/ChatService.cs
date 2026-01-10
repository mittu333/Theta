using Microsoft.EntityFrameworkCore;
using Theta.Application.Common.Interfaces;
using Theta.Application.DTOs.Trips;
using Theta.Domain.Entities;
using Theta.Infrastructure.Persistence;

namespace Theta.Infrastructure.Services;

public class ChatService : IChatService
{
    private readonly ApplicationDbContext _context;

    public ChatService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<ChatDto>> GetChatsAsync(string userId)
    {
        // Find chats where current user is Traveler OR Companion
        var chats = await _context.Chats
            .AsNoTracking()
            .Include(c => c.Match)
            .ThenInclude(m => m.Trip)
            .Include(c => c.Match)
            .ThenInclude(m => m.Companion)
            .Where(c => c.Match.CompanionId == userId || c.Match.Trip.UserId == userId)
            .OrderByDescending(c => c.CreatedAt)
            .Take(100)
            .ToListAsync();

        var result = new List<ChatDto>();
        foreach (var chat in chats)
        {
            var otherId = chat.Match.CompanionId == userId ? chat.Match.Trip.UserId : chat.Match.CompanionId;
            // Ideally fetch User Profile for name, here simplified
            result.Add(new ChatDto
            {
                Id = chat.Id,
                MatchId = chat.MatchId,
                OtherUserId = otherId,
                OtherUserName = "User " + otherId.Substring(0, 5), // Placeholder
                LastMessage = "Start chatting...", 
                UpdatedAt = chat.CreatedAt
            });
        }
        return result;
    }

    public async Task<List<MessageDto>> GetMessagesAsync(int chatId, string userId)
    {
        var chat = await _context.Chats
            .Include(c => c.Match)
            .ThenInclude(m => m.Trip)
            .FirstOrDefaultAsync(c => c.Id == chatId);
        if (chat == null) throw new Exception("Chat not found");

        if (chat.Match.Status != "Accepted")
            throw new Exception("Chat is only available after match acceptance");

        if (chat.Match.CompanionId != userId && chat.Match.Trip.UserId != userId)
            throw new Exception("Access denied");

        await EnsureProfileCompleted(userId);

        return await _context.Messages
            .Where(m => m.ChatId == chatId)
            .OrderBy(m => m.CreatedAt)
            .Select(m => new MessageDto
            {
                Id = m.Id,
                ChatId = m.ChatId,
                SenderId = m.SenderId,
                Body = m.Body,
                CreatedAt = m.CreatedAt,
                IsFlagged = m.IsFlagged
            })
            .ToListAsync();
    }

    public async Task<MessageDto> SendMessageAsync(int chatId, string userId, SendMessageDto request)
    {
        var chat = await _context.Chats
            .Include(c => c.Match)
            .ThenInclude(m => m.Trip)
            .FirstOrDefaultAsync(c => c.Id == chatId);
        if (chat == null) throw new Exception("Chat not found");

        if (chat.Match.Status != "Accepted")
            throw new Exception("Chat is only available after match acceptance");

        if (chat.Match.CompanionId != userId && chat.Match.Trip.UserId != userId)
            throw new Exception("Access denied");

        try 
        {
            Theta.Application.Common.Rules.ChatRules.ValidateMessage(request.Body);
        }
        catch (InvalidOperationException ex)
        {
            throw new Exception(ex.Message); // Re-throw as generic exception for now to match API response expectations or keep exact
        }
        catch (ArgumentException ex)
        {
            throw new Exception(ex.Message);
        }

        await EnsureProfileCompleted(userId);

        var message = new Message
        {
            ChatId = chatId,
            SenderId = userId,
            Body = request.Body,
            CreatedAt = DateTime.UtcNow,
            IsFlagged = false
        };

        _context.Messages.Add(message);
        await _context.SaveChangesAsync();

        return new MessageDto
        {
            Id = message.Id,
            ChatId = message.ChatId,
            SenderId = message.SenderId,
            Body = message.Body,
            CreatedAt = message.CreatedAt,
            IsFlagged = message.IsFlagged
        };
    }

    private async Task EnsureProfileCompleted(string userId)
    {
        var user = await _context.Users.FindAsync(userId);
        var profile = await _context.UserProfiles.FirstOrDefaultAsync(p => p.UserId == userId);
        if (user == null || profile == null)
        {
            throw new Exception("Profile completion required");
        }

        if (string.IsNullOrWhiteSpace(user.FullName) ||
            string.IsNullOrWhiteSpace(profile.AgeRange) ||
            profile.Languages.Length == 0)
        {
            throw new Exception("Profile completion required");
        }
    }
}
