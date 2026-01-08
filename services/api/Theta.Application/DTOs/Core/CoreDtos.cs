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
