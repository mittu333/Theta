using Theta.Application.DTOs.Trips;

namespace Theta.Application.Common.Interfaces;

public interface ITripService
{
    Task<List<TripDto>> GetTripsAsync(string? userId = null);
    Task<TripDto> GetTripAsync(int id);
    Task<TripDto> CreateTripAsync(string userId, CreateTripDto request);
    Task UpdateTripStatusAsync(int id, string userId, string status);
}

public interface IMatchService
{
    Task<List<MatchDto>> GetMatchesAsync(string userId);
    Task<MatchDto> ProposeMatchAsync(string userId, ProposeMatchDto request);
    Task AcceptMatchAsync(int matchId, string userId);
    Task RejectMatchAsync(int matchId, string userId);
}

public interface IChatService
{
    Task<List<ChatDto>> GetChatsAsync(string userId);
    Task<List<MessageDto>> GetMessagesAsync(int chatId, string userId);
    Task<MessageDto> SendMessageAsync(int chatId, string userId, SendMessageDto request);
}
