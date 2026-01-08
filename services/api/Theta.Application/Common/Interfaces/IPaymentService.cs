using Theta.Application.DTOs.Payments;

namespace Theta.Application.Common.Interfaces;

public interface IPaymentService
{
    Task<PaymentSessionDto> CreateUnlockSessionAsync(string userId, UnlockContactDto request);
    Task HandleStripeWebhookAsync(string json, string signature);
}
