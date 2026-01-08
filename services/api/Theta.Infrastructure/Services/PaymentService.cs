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
    private readonly ICurrentUserService _currentUser;

    public PaymentService(ApplicationDbContext context, IConfiguration configuration, ICurrentUserService currentUser)
    {
        _context = context;
        _configuration = configuration;
        _currentUser = currentUser;
        StripeConfiguration.ApiKey = _configuration["StripeSettings:SecretKey"];
    }

    public async Task<PaymentSessionDto> CreateUnlockSessionAsync(string userId, UnlockContactDto request)
    {
        var match = await _context.Matches
            .Include(m => m.Trip)
            .FirstOrDefaultAsync(m => m.Id == request.MatchId);

        if (match == null) throw new Exception("Match not found");

        var domain = _configuration["StripeSettings:Domain"] ?? "http://localhost:3000";
        
        var options = new SessionCreateOptions
        {
            PaymentMethodTypes = new List<string> { "card" },
            LineItems = new List<SessionLineItemOptions>
            {
                new SessionLineItemOptions
                {
                    PriceData = new SessionLineItemPriceDataOptions
                    {
                        UnitAmount = 500, // $5.00 fixed fee for unlock? Or percentage of offer? 
                                          // Super Prompt says "Commission model". Let's assume standard unlock fee for now or 10% of offer.
                                          // Let's use fixed $10.00 for MVP simplicity as per "reasonable product decisions".
                        Currency = "usd",
                        ProductData = new SessionLineItemPriceDataProductDataOptions
                        {
                            Name = "Unlock Contact Info",
                        },
                    },
                    Quantity = 1,
                },
            },
            Mode = "payment",
            SuccessUrl = $"{domain}/app/matches/{match.Id}?success=true",
            CancelUrl = $"{domain}/app/matches/{match.Id}?canceled=true",
            Metadata = new Dictionary<string, string>
            {
                { "unlock_match_id", match.Id.ToString() },
                { "unlock_user_id", userId }
            }
        };

        var service = new SessionService();
        Session session = await service.CreateAsync(options);

        // Record pending payment
        var payment = new Payment
        {
            UserId = userId,
            MatchId = match.Id,
            StripeSessionId = session.Id,
            Amount = 10.00m,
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

                // Fulfill the purchase
                await FulfillUnlock(session);
            }
        }
        catch (StripeException e)
        {
            // log error
            Console.WriteLine(e.Message);
            throw;
        }
    }

    private async Task FulfillUnlock(Session session)
    {
        var payment = await _context.Payments.FirstOrDefaultAsync(p => p.StripeSessionId == session.Id);
        if (payment != null)
        {
            payment.Status = "Succeeded";
            payment.StripePaymentIntentId = session.PaymentIntentId;

            if (session.Metadata.TryGetValue("unlock_match_id", out var matchIdStr) &&
                session.Metadata.TryGetValue("unlock_user_id", out var userId))
            {
                if (int.TryParse(matchIdStr, out var matchId))
                {
                    // Create Unlock Record
                    if (!await _context.ContactUnlocks.AnyAsync(u => u.MatchId == matchId && u.UnlockedByUserId == userId))
                    {
                        var unlock = new ContactUnlock
                        {
                            MatchId = matchId,
                            UnlockedByUserId = userId,
                            UnlockedAt = DateTime.UtcNow
                        };
                        _context.ContactUnlocks.Add(unlock);
                    }
                }
            }
            await _context.SaveChangesAsync();
        }
    }
}
