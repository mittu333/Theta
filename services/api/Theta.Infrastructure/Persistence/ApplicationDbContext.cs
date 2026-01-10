using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Theta.Domain.Entities;

namespace Theta.Infrastructure.Persistence;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<UserProfile> UserProfiles { get; set; }
    public DbSet<TravelRequest> TravelRequests { get; set; }
    public DbSet<VerificationSubmission> VerificationSubmissions { get; set; }
    public DbSet<Match> Matches { get; set; }
    public DbSet<Chat> Chats { get; set; }
    public DbSet<Message> Messages { get; set; }
    public DbSet<Payment> Payments { get; set; }
    public DbSet<ContactUnlock> ContactUnlocks { get; set; }
    public DbSet<CreditWallet> CreditWallets { get; set; }
    public DbSet<CreditTransaction> CreditTransactions { get; set; }
    public DbSet<RefreshToken> RefreshTokens { get; set; }
    public DbSet<Notification> Notifications { get; set; }
    public DbSet<Flag> Flags { get; set; }
    public DbSet<AuditLog> AuditLogs { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<UserProfile>()
            .Property(p => p.Languages)
            .HasColumnType("text[]");
            
        builder.Entity<TravelRequest>()
            .Property(t => t.OfferAmount)
            .HasColumnType("decimal(18,2)");

        builder.Entity<TravelRequest>()
            .HasIndex(t => new { t.OriginAirport, t.DestinationAirport });

        builder.Entity<TravelRequest>()
            .HasIndex(t => t.TravelDate);

        builder.Entity<TravelRequest>()
            .HasIndex(t => t.Status);

        builder.Entity<TravelRequest>()
            .HasIndex(t => t.CreatedAt);
    }
}
