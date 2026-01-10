using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Theta.Application.Common.Interfaces;
using Theta.Application.DTOs.Payments;

namespace Theta.API.Controllers;

[Authorize]
[ApiController]
[Route("api/v1/[controller]")]
public class CreditsController : ControllerBase
{
    private readonly IPaymentService _paymentService;
    private readonly ICurrentUserService _currentUser;
    private readonly IFeatureFlagService _featureFlags;

    public CreditsController(IPaymentService paymentService, ICurrentUserService currentUser, IFeatureFlagService featureFlags)
    {
        _paymentService = paymentService;
        _currentUser = currentUser;
        _featureFlags = featureFlags;
    }

    [HttpPost("purchase")]
    public async Task<ActionResult<PaymentSessionDto>> PurchaseCredits(CreateCheckoutDto request)
    {
        var flags = _featureFlags.GetFlags();
        if (!flags.PaymentsEnabled || !flags.CreditsEnabled)
        {
            return StatusCode(501, new { code = "feature_disabled", message = "Credits are not available yet." });
        }

        try
        {
            var result = await _paymentService.CreateCheckoutSessionAsync(_currentUser.UserId!, request);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
