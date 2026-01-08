using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Theta.Application.Common.Interfaces;
using Theta.Application.DTOs.Verification;

namespace Theta.API.Controllers;

[Authorize]
[ApiController]
[Route("api/v1/[controller]")]
public class VerificationController : ControllerBase
{
    private readonly IVerificationService _service;
    private readonly ICurrentUserService _currentUser;

    public VerificationController(IVerificationService service, ICurrentUserService currentUser)
    {
        _service = service;
        _currentUser = currentUser;
    }

    [HttpGet("status")]
    public async Task<ActionResult<VerificationStatusDto>> GetStatus()
    {
        return Ok(await _service.GetStatusAsync(_currentUser.UserId!));
    }

    [HttpPost("upload-id")]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<VerificationStatusDto>> UploadId([FromForm] UploadIdDto request)
    {
        return Ok(await _service.UploadIdAsync(_currentUser.UserId!, request));
    }

    [HttpPost("upload-selfie")]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<VerificationStatusDto>> UploadSelfie([FromForm] UploadSelfieDto request)
    {
        return Ok(await _service.UploadSelfieAsync(_currentUser.UserId!, request));
    }

    [HttpPost("submit")]
    public async Task<ActionResult> Submit()
    {
        await _service.SubmitAsync(_currentUser.UserId!);
        return Ok();
    }
}
