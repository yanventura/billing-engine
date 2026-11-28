using BillingEngine.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BillingEngine.Infrastructure.Persistence.Configuration;

/// <summary>
/// Configures the PostgreSQL table mapping for the BillingPlan entity.
/// </summary>

// Sealed class because inheritance is not allowed
public sealed class BillingPlanConfiguration : IEntityTypeConfiguration<BillingPlan>
{
    public void Configure(EntityTypeBuilder<BillingPlan> builder)
    {
        builder.ToTable("billing_plans");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id).HasColumnName("id");
        builder.Property(p => p.CustomerId).HasColumnName("customer_id").IsRequired();
        builder.Property(p => p.Description).HasColumnName("description").HasMaxLength(200).IsRequired();
        builder.Property(p => p.AmountCents).HasColumnName("amount_cents").IsRequired();
        builder.Property(p => p.PaymentMethod).HasColumnName("payment_method").HasConversion<int>().IsRequired();
        builder.Property(p => p.BillingDay).HasColumnName("billing_day").IsRequired();
        builder.Property(p => p.IsActive).HasColumnName("is_active").IsRequired();
        builder.Property(p => p.CreatedAt).HasColumnName("created_at").IsRequired();

        builder.HasOne(p => p.Customer)
               .WithMany()
               .HasForeignKey(p => p.CustomerId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
