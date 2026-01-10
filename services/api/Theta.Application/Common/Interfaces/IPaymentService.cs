using Theta.Application.DTOs.Payments;

namespace Theta.Application.Common.Interfaces;

public interface IPaymentService
{
    Task<PaymentSessionDto> CreateCheckoutSessionAsync(string userId, CreateCheckoutDto request);
    Task HandleStripeWebhookAsync(string json, string signature);
    Task EnsureWalletAsync(string userId);
    Task<int> GetCreditBalanceAsync(string userId);
    Task UseCreditAsync(string userId, int matchId);
}
