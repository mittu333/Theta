using System.ComponentModel.DataAnnotations;
using Theta.Domain.Enums;

namespace Theta.Domain.Entities;

public class TravelRequest
{
    [Key]
    public int Id { get; set; }

    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;

    public string OriginAirport { get; set; } = string.Empty; // IATA Code
    public string DestinationAirport { get; set; } = string.Empty; // IATA Code
    
    public DateTime TravelDate { get; set; }
    public string? FlightNumber { get; set; } // Optional for privacy initially

    public AssistanceType AssistanceNeeded { get; set; }
    public string? Notes { get; set; }

    public decimal OfferAmount { get; set; }
    
    public TravelStatus Status { get; set; } = TravelStatus.Open;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
