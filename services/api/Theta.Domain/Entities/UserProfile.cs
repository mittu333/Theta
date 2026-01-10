using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Theta.Domain.Entities;

namespace Theta.Domain.Entities;

public class UserProfile
{
    [Key, ForeignKey("User")]
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;

    public string? Bio { get; set; }
    public string[] Languages { get; set; } = Array.Empty<string>();
    public string? AgeRange { get; set; }
    public string? ContactPhone { get; set; } // Private, only revealed after match
    
    // Companion Specifics
    public bool IsAvailableAsCompanion { get; set; }
    public decimal HourlyRate { get; set; } // Optional, if we go hourly later
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
