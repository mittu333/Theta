using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Theta.Domain.Entities;

public class Match
{
    public int Id { get; set; }

    public int TripId { get; set; }
    public TravelRequest Trip { get; set; } = null!;

    [Required]
    public string CompanionId { get; set; } = string.Empty;
    [ForeignKey("CompanionId")]
    public ApplicationUser Companion { get; set; } = null!;

    public decimal Score { get; set; }
    public string Status { get; set; } = "Proposed"; // Proposed, Accepted, Rejected, Cancelled, Completed

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? AcceptedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
}
