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
    public DbSet<Notification> Notifications { get; set; }
    public DbSet<Flag> Flags { get; set; }
    public DbSet<AuditLog> AuditLogs { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<UserProfile>()
            .Property(p => p.Languages);
            //.HasColumnType("text[]"); // PostgreSQL Array (Not supported in SQLite, letting EF Core handle primitive collection if possible or JSON conversion)
            
        builder.Entity<TravelRequest>()
            .Property(t => t.OfferAmount)
            .HasColumnType("decimal(18,2)");
    }
}
