using Theta.Domain.Entities;

namespace Theta.Application.DTOs.Trips;

public class TripDto
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string FromAirport { get; set; } = string.Empty;
    public string ToAirport { get; set; } = string.Empty;
    public DateTime WindowStart { get; set; }
    public DateTime WindowEnd { get; set; }
    public decimal OfferAmount { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public List<string> NeedsTags { get; set; } = new();
}

public class CreateTripDto
{
    public string FromAirport { get; set; } = string.Empty;
    public string ToAirport { get; set; } = string.Empty;
    public DateTime WindowStart { get; set; }
    public DateTime WindowEnd { get; set; }
    public decimal OfferAmount { get; set; }
    public string Notes { get; set; } = string.Empty;
    public List<string> NeedsTags { get; set; } = new();
}

public class PublicTripDto
{
    public int TripId { get; set; }
    public string FromAirport { get; set; } = string.Empty;
    public string ToAirport { get; set; } = string.Empty;
    public DateTime WindowStart { get; set; }
    public DateTime WindowEnd { get; set; }
    public List<string> NeedsTags { get; set; } = new();
    public DateTime PostedAt { get; set; }
    public string TravelerPublicBadge { get; set; } = "Standard";
    public string TrustScoreRange { get; set; } = "50-70";
    public int MatchCount { get; set; }
}

public class PaginatedResult<T>
{
    public List<T> Items { get; set; } = new();
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int Total { get; set; }
}

public class PopularRouteDto
{
    public string FromAirport { get; set; } = string.Empty;
    public string ToAirport { get; set; } = string.Empty;
    public int Count { get; set; }
}

public class ExploreStatsDto
{
    public int TotalTrips { get; set; }
    public int NewTripsToday { get; set; }
    public int CompanionsOnline { get; set; }
    public int MatchesThisWeek { get; set; }
    public List<PopularRouteDto> PopularRoutes { get; set; } = new();
}

public class ContactDto
{
    public string Id { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string AgeRange { get; set; } = string.Empty;
    public List<string> Languages { get; set; } = new();
    public bool IsVerified { get; set; }
    public decimal TrustScore { get; set; }
    public string? AvatarUrl { get; set; }
}

public class MatchDto
{
    public int Id { get; set; }
    public int TripId { get; set; }
    public string CompanionId { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public decimal Score { get; set; }
    // Add Companion profile summary here if needed
}

public class ProposeMatchDto
{
    public int TripId { get; set; }
}

public class MatchContactDto
{
    public int MatchId { get; set; }
    public string ContactName { get; set; } = string.Empty;
    public string? ContactEmail { get; set; }
    public string? ContactPhone { get; set; }
}

public class ChatDto
{
    public int Id { get; set; }
    public int MatchId { get; set; }
    public string OtherUserId { get; set; } = string.Empty;
    public string OtherUserName { get; set; } = string.Empty;
    public string? LastMessage { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class MessageDto
{
    public int Id { get; set; }
    public int ChatId { get; set; }
    public string SenderId { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public bool IsFlagged { get; set; }
}

public class SendMessageDto
{
    public string Body { get; set; } = string.Empty;
}

public class FeatureFlagsDto
{
    public bool PaymentsEnabled { get; set; }
    public bool ContactUnlockEnabled { get; set; }
    public bool CreditsEnabled { get; set; }
}

public class CreateFlagDto
{
    public string TargetUserId { get; set; } = string.Empty;
    public int? MatchId { get; set; }
    public int? MessageId { get; set; }
    public string Reason { get; set; } = string.Empty;
}
