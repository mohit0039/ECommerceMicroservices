using Microsoft.EntityFrameworkCore;
using PaymentService.Models;

namespace PaymentService.Data;


public class PaymentsDbContext(DbContextOptions<PaymentsDbContext> options)
    : DbContext(options)
{
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<ProcessedMessage> ProcessedMessages => Set<ProcessedMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.Property(p => p.Amount)
                .HasPrecision(18, 2);

            entity.Property(p => p.Status)
                .HasConversion<int>();
        });

        modelBuilder.Entity<ProcessedMessage>(entity =>
        {
            entity.ToTable("ProcessedMessages");

            entity.HasIndex(pm => pm.EventId)
                .IsUnique();

            entity.Property(pm => pm.EventType)
                .IsRequired()
                .HasMaxLength(100);
        });
    }
}