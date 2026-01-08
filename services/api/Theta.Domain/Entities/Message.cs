using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Theta.Domain.Entities;

public class Message
{
    public int Id { get; set; }

    public int ChatId { get; set; }
    public Chat Chat { get; set; } = null!;

    [Required]
    public string SenderId { get; set; } = string.Empty;
    [ForeignKey("SenderId")]
    public ApplicationUser Sender { get; set; } = null!;

    [Required]
    public string Body { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsFlagged { get; set; }
}
