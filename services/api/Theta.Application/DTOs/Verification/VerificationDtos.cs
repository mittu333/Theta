using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace Theta.Application.DTOs.Verification;

public class StartVerificationDto
{
    // Minimal initial data if needed
}

public class UploadIdDto
{
    [Required]
    public IFormFile File { get; set; } = null!;
    [Required]
    public string Side { get; set; } = "front"; // front or back
}

public class UploadSelfieDto
{
    [Required]
    public IFormFile File { get; set; } = null!;
}

public class VerificationStatusDto
{
    public string Status { get; set; } = string.Empty;
    public string? FrontUrl { get; set; }
    public string? BackUrl { get; set; }
    public string? SelfieUrl { get; set; }
    public string? Notes { get; set; }
}
