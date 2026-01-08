using System;
using System.ComponentModel.DataAnnotations;

namespace Theta.Domain.Entities;

public class ContactUnlock
{
    public int Id { get; set; }

    public int MatchId { get; set; }
    public Match Match { get; set; } = null!;

    [Required]
    public string UnlockedByUserId { get; set; } = string.Empty;
    public ApplicationUser UnlockedByUser { get; set; } = null!;

    public DateTime UnlockedAt { get; set; } = DateTime.UtcNow;
}
