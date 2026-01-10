using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Stripe;
using Stripe.Checkout;
using Theta.Application.Common.Interfaces;
using Theta.Application.DTOs.Payments;
using Theta.Domain.Entities;
using Theta.Infrastructure.Persistence;

namespace Theta.Infrastructure.Services;

public class PaymentService : IPaymentService
{
    private readonly ApplicationDbContext _context;
    private readonly IConfiguration _configuration;

    public PaymentService(ApplicationDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
        StripeConfiguration.ApiKey = _configuration["StripeSettings:SecretKey"];
    }

    public async Task<PaymentSessionDto> CreateCheckoutSessionAsync(string userId, CreateCheckoutDto request)
    {
        var bundleSize = request.BundleSize;
        if (bundleSize != 3 && bundleSize != 5 && bundleSize != 10)
            throw new Exception("Invalid bundle size");

        var domain = _configuration["StripeSettings:Domain"] ?? "http://localhost:3000";
        var unitAmount = GetBundlePrice(bundleSize);

        var options = new SessionCreateOptions
        {
            PaymentMethodTypes = new List<string> { "card" },
            LineItems = new List<SessionLineItemOptions>
            {
                new SessionLineItemOptions
                {
                    PriceData = new SessionLineItemPriceDataOptions
                    {
                        UnitAmount = unitAmount,
                        Currency = "usd",
                        ProductData = new SessionLineItemPriceDataProductDataOptions
                        {
                            Name = $"THETA Contact Credits ({bundleSize})",
                        },
                    },
                    Quantity = 1,
                },
            },
            Mode = "payment",
            SuccessUrl = $"{domain}/app/matches?success=true",
            CancelUrl = $"{domain}/app/matches?canceled=true",
            Metadata = new Dictionary<string, string>
            {
                { "credits_bundle_size", bundleSize.ToString() },
                { "buyer_user_id", userId }
            }
        };

        var service = new SessionService();
        Session session = await service.CreateAsync(options);

        var payment = new Payment
        {
            UserId = userId,
            StripeSessionId = session.Id,
            Amount = unitAmount / 100m,
            Currency = "USD",
            Status = "Pending"
        };
        _context.Payments.Add(payment);
        await _context.SaveChangesAsync();

        return new PaymentSessionDto { SessionId = session.Id, Url = session.Url };
    }

    public async Task HandleStripeWebhookAsync(string json, string signature)
    {
        var endpointSecret = _configuration["StripeSettings:WebhookSecret"];
        try
        {
            var stripeEvent = EventUtility.ConstructEvent(json, signature, endpointSecret);

            if (stripeEvent.Type == EventTypes.CheckoutSessionCompleted)
            {
                var session = stripeEvent.Data.Object as Session;
                if (session == null) return;

                await FulfillCredits(session);
            }
        }
        catch (StripeException e)
        {
            Console.WriteLine(e.Message);
            throw;
        }
    }

    public async Task EnsureWalletAsync(string userId)
    {
        var wallet = await _context.CreditWallets.FirstOrDefaultAsync(w => w.UserId == userId);
        if (wallet == null)
        {
            _context.CreditWallets.Add(new CreditWallet
            {
                UserId = userId,
                Balance = 0,
                UpdatedAt = DateTime.UtcNow
            });
            await _context.SaveChangesAsync();
        }
    }

    public async Task<int> GetCreditBalanceAsync(string userId)
    {
        var wallet = await _context.CreditWallets.FirstOrDefaultAsync(w => w.UserId == userId);
        return wallet?.Balance ?? 0;
    }

    public async Task UseCreditAsync(string userId, int matchId)
    {
        await EnsureWalletAsync(userId);
        var wallet = await _context.CreditWallets.FirstOrDefaultAsync(w => w.UserId == userId);
        if (wallet == null || wallet.Balance <= 0) throw new Exception("Insufficient credits");

        if (!await _context.ContactUnlocks.AnyAsync(u => u.MatchId == matchId && u.UnlockedByUserId == userId))
        {
            wallet.Balance -= 1;
            wallet.UpdatedAt = DateTime.UtcNow;
            _context.CreditTransactions.Add(new CreditTransaction
            {
                UserId = userId,
                Delta = -1,
                Reason = "ContactUnlock",
                MetadataJson = $"{{\"matchId\":{matchId}}}"
            });
            _context.ContactUnlocks.Add(new ContactUnlock
            {
                MatchId = matchId,
                UnlockedByUserId = userId,
                UnlockedAt = DateTime.UtcNow
            });

            await _context.SaveChangesAsync();
        }
    }

    private async Task FulfillCredits(Session session)
    {
        var payment = await _context.Payments.FirstOrDefaultAsync(p => p.StripeSessionId == session.Id);
        if (payment == null || payment.Status == "Succeeded") return;

        payment.Status = "Succeeded";
        payment.StripePaymentIntentId = session.PaymentIntentId ?? string.Empty;

        if (session.Metadata.TryGetValue("buyer_user_id", out var userId) &&
            session.Metadata.TryGetValue("credits_bundle_size", out var bundleStr) &&
            int.TryParse(bundleStr, out var bundleSize))
        {
            await EnsureWalletAsync(userId);
            var wallet = await _context.CreditWallets.FirstAsync(w => w.UserId == userId);
            wallet.Balance += bundleSize;
            wallet.UpdatedAt = DateTime.UtcNow;
            _context.CreditTransactions.Add(new CreditTransaction
            {
                UserId = userId,
                Delta = bundleSize,
                Reason = "Purchase",
                MetadataJson = $"{{\"bundle\":{bundleSize}}}"
            });
        }

        await _context.SaveChangesAsync();
    }

    private static long GetBundlePrice(int bundleSize)
    {
        return bundleSize switch
        {
            3 => 1500,
            5 => 2300,
            10 => 4200,
            _ => 0
        };
    }
}
