using BillingEngine.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BillingEngine.Infrastructure.Persistence.Configuration;

/// <summary>
/// Configures the PostgreSQL table mapping for the NotificationLog entity.
/// </summary>

// Sealed class because inheritance is not allowed
public sealed class NotificationLogConfiguration : IEntityTypeConfiguration<NotificationLog>
{
    public void Configure(EntityTypeBuilder<NotificationLog> builder)
    {
        builder.ToTable("notification_logs");

        builder.HasKey(n => n.Id);

        builder.Property(n => n.Id).HasColumnName("id");
        builder.Property(n => n.InvoiceId).HasColumnName("invoice_id").IsRequired();
        builder.Property(n => n.IdempotencyKey).HasColumnName("idempotency_key").HasMaxLength(150).IsRequired();
        builder.Property(n => n.EventType).HasColumnName("event_type").HasMaxLength(50).IsRequired();
        builder.Property(n => n.Channel).HasColumnName("channel").HasMaxLength(50).IsRequired();
        builder.Property(n => n.Status).HasColumnName("status").HasConversion<int>().IsRequired();
        builder.Property(n => n.AttemptCount).HasColumnName("attempt_count").IsRequired();
        builder.Property(n => n.SentAt).HasColumnName("sent_at").IsRequired();
        builder.Property(n => n.ErrorMessage).HasColumnName("error_message").HasMaxLength(500);

        // Enforces database-level idempotency for reminder dispatches
        builder.HasIndex(n => n.IdempotencyKey).IsUnique();

        builder.HasOne(n => n.Invoice)
               .WithMany()
               .HasForeignKey(n => n.InvoiceId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
