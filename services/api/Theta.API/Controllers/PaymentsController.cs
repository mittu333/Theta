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

    public PaymentsController(IPaymentService paymentService, ICurrentUserService currentUser)
    {
        _paymentService = paymentService;
        _currentUser = currentUser;
    }

    [Authorize]
    [HttpPost("unlock")]
    public async Task<ActionResult<PaymentSessionDto>> UnlockContact(UnlockContactDto request)
    {
        try
        {
            var result = await _paymentService.CreateUnlockSessionAsync(_currentUser.UserId!, request);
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
