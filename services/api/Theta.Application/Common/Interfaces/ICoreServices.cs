using Theta.Application.DTOs.Trips;

namespace Theta.Application.Common.Interfaces;

public interface ITripService
{
    Task<List<TripDto>> GetTripsAsync(string? userId = null);
    Task<PaginatedResult<PublicTripDto>> GetPublicTripsAsync(string? from, string? to, DateTime? start, DateTime? end, int page, int pageSize, string? sort);
    Task<TripDto> GetTripAsync(int id);
    Task<TripDto> CreateTripAsync(string userId, CreateTripDto request);
    Task UpdateTripStatusAsync(int id, string userId, string status);
    Task<ExploreStatsDto> GetExploreStatsAsync();
}

public interface IMatchService
{
    Task<List<MatchDto>> GetMatchesAsync(string userId);
    Task<MatchDto> ProposeMatchAsync(string userId, ProposeMatchDto request);
    Task AcceptMatchAsync(int matchId, string userId);
    Task RejectMatchAsync(int matchId, string userId);
    Task CancelMatchAsync(int matchId, string userId);
    Task CompleteMatchAsync(int matchId, string userId);
    Task<MatchContactDto> GetMatchContactAsync(int matchId, string userId, bool contactUnlockEnabled);
    Task UnlockContactAsync(int matchId, string userId);
}

public interface IChatService
{
    Task<List<ChatDto>> GetChatsAsync(string userId);
    Task<List<MessageDto>> GetMessagesAsync(int chatId, string userId);
    Task<MessageDto> SendMessageAsync(int chatId, string userId, SendMessageDto request);
}
