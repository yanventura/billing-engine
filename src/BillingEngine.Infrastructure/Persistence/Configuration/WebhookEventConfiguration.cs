using BillingEngine.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BillingEngine.Infrastructure.Persistence.Configuration;

/// <summary>
/// Configures the PostgreSQL table mapping for the WebhookEvent entity.
/// </summary>

// Sealed class because inheritance is not allowed
public sealed class WebhookEventConfiguration : IEntityTypeConfiguration<WebhookEvent>
{
    public void Configure(EntityTypeBuilder<WebhookEvent> builder)
    {
        builder.ToTable("webhook_events");

        builder.HasKey(w => w.Id);

        builder.Property(w => w.Id).HasColumnName("id");
        builder.Property(w => w.ExternalEventId).HasColumnName("external_event_id").HasMaxLength(120).IsRequired();
        builder.Property(w => w.Payload).HasColumnName("payload").HasColumnType("jsonb").IsRequired();
        builder.Property(w => w.SignatureValid).HasColumnName("signature_valid").IsRequired();
        builder.Property(w => w.ProcessedAt).HasColumnName("processed_at").IsRequired();

        // Prevents replay attacks and duplicate webhook processing.
        builder.HasIndex(w => w.ExternalEventId).IsUnique();
    }
}
