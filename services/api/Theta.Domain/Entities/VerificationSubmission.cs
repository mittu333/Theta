using System;
using System.ComponentModel.DataAnnotations;

namespace Theta.Domain.Entities;

public class VerificationSubmission
{
    public int Id { get; set; }
    
    [Required]
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;

    public string Status { get; set; } = "Pending"; // Pending, Verified, Rejected
    
    public string? IdFrontUrl { get; set; }
    public string? IdBackUrl { get; set; }
    public string? SelfieUrl { get; set; }
    public string? Notes { get; set; }

    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ReviewedAt { get; set; }
    public string? ReviewedBy { get; set; }
}
