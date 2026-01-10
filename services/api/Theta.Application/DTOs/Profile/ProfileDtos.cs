namespace Theta.Application.DTOs.Profile;

public record CreateProfileDto(
    string DisplayName,
    string Bio,
    string[] Languages,
    string AgeRange,
    string? ContactPhone,
    string? ProfileImageUrl,
    bool IsAvailableAsCompanion);

public record UpdateProfileDto(
    string DisplayName,
    string Bio,
    string[] Languages,
    string AgeRange,
    string? ContactPhone,
    string? ProfileImageUrl,
    bool IsAvailableAsCompanion);

public record UserProfileDto(
    string UserId,
    string DisplayName,
    string Bio,
    string[] Languages,
    string AgeRange,
    bool IsAvailableAsCompanion,
    string? ProfileImageUrl,
    decimal TrustScore,
    bool IsVerified);
