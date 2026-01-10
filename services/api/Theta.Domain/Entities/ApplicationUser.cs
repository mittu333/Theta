using Microsoft.AspNetCore.Identity;

namespace Theta.Domain.Entities;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsVerified { get; set; } = false;
    public decimal TrustScore { get; set; } = 50.0m; // Start at neutral 50
    public string? ProfileImageUrl { get; set; }
    public bool IsBanned { get; set; } = false;
}
