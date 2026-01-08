namespace Theta.Application.DTOs.Profile;

public record CreateProfileDto(string Bio, string[] Languages, string ContactPhone, bool IsAvailableAsCompanion);

public record UpdateProfileDto(string Bio, string[] Languages, string ContactPhone, bool IsAvailableAsCompanion);

public record UserProfileDto(string UserId, string FullName, string Bio, string[] Languages, bool IsAvailableAsCompanion, decimal TrustScore, bool IsVerified);
