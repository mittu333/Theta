using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Theta.Domain.Entities;

public class CreditWallet
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;
    [ForeignKey("UserId")]
    public ApplicationUser User { get; set; } = null!;

    public int Balance { get; set; }
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
