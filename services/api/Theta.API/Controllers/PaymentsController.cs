using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Theta.Application.Common.Interfaces;
using Theta.Application.DTOs.Payments;

namespace Theta.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentService _paymentService;
    private readonly ICurrentUserService _currentUser;
    private readonly IFeatureFlagService _featureFlags;

    public PaymentsController(IPaymentService paymentService, ICurrentUserService currentUser, IFeatureFlagService featureFlags)
    {
        _paymentService = paymentService;
        _currentUser = currentUser;
        _featureFlags = featureFlags;
    }

    [Authorize]
    [HttpPost("checkout")]
    public async Task<ActionResult<PaymentSessionDto>> Checkout(CreateCheckoutDto request)
    {
        var flags = _featureFlags.GetFlags();
        if (!flags.PaymentsEnabled || !flags.CreditsEnabled)
        {
            return StatusCode(501, new { code = "feature_disabled", message = "Payments are not available yet." });
        }

        try
        {
            var result = await _paymentService.CreateCheckoutSessionAsync(_currentUser.UserId!, request);
            return Ok(result);
        }
        catch (System.Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("webhook/stripe")]
    public async Task<IActionResult> StripeWebhook()
    {
        var flags = _featureFlags.GetFlags();
        if (!flags.PaymentsEnabled || !flags.CreditsEnabled)
        {
            return StatusCode(501, new { code = "feature_disabled", message = "Payments are not available yet." });
        }

        var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();
        var signature = Request.Headers["Stripe-Signature"];

        try
        {
            await _paymentService.HandleStripeWebhookAsync(json, signature!);
            return Ok();
        }
        catch (System.Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
