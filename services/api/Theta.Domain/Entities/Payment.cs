using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Theta.Domain.Entities;

public class Payment
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;
    [ForeignKey("UserId")]
    public ApplicationUser User { get; set; } = null!;

    public int? MatchId { get; set; }
    public Match? Match { get; set; }

    public string StripeSessionId { get; set; } = string.Empty;
    public string StripePaymentIntentId { get; set; } = string.Empty;
    
    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "USD";
    
    public string Status { get; set; } = "Pending"; // Pending, Succeeded, Failed

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
