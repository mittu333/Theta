using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Theta.Domain.Entities;

public class Flag
{
    public int Id { get; set; }

    [Required]
    public string ReporterId { get; set; } = string.Empty;
    [ForeignKey("ReporterId")]
    public ApplicationUser Reporter { get; set; } = null!;

    [Required]
    public string TargetUserId { get; set; } = string.Empty;
    [ForeignKey("TargetUserId")]
    public ApplicationUser TargetUser { get; set; } = null!;

    public int? MatchId { get; set; }
    public int? MessageId { get; set; }

    public string Reason { get; set; } = string.Empty;
    public string Status { get; set; } = "Open"; // Open, Resolved, Dismissed

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ResolvedAt { get; set; }
}
