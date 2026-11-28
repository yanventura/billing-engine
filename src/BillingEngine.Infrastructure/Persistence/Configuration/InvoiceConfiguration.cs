using BillingEngine.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BillingEngine.Infrastructure.Persistence.Configuration;

/// <summary>
/// Configures the PostgreSQL table mapping for the Invoice entity.
/// </summary>

// Sealed class because inheritance is not allowed
public sealed class InvoiceConfiguration : IEntityTypeConfiguration<Invoice>
{
    public void Configure(EntityTypeBuilder<Invoice> builder)
    {
        builder.ToTable("invoices");

        builder.HasKey(i => i.Id);
        
        builder.Property(i => i.Id).HasColumnName("id");
        builder.Property(i => i.PlanId).HasColumnName("plan_id").IsRequired();
        builder.Property(i => i.CustomerId).HasColumnName("customer_id").IsRequired();
        builder.Property(i => i.AmountCents).HasColumnName("amount_cents").IsRequired();
        builder.Property(i => i.DueDate).HasColumnName("due_date").IsRequired();
        builder.Property(i => i.Status).HasColumnName("status").HasConversion<int>().IsRequired();
        builder.Property(i => i.ExternalReference).HasColumnName("external_reference").HasMaxLength(100).IsRequired();
        builder.Property(i => i.PaidAt).HasColumnName("paid_at");
        builder.Property(i => i.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(i => i.UpdatedAt).HasColumnName("updated_at").IsRequired();

        builder.HasIndex(i => i.ExternalReference).IsUnique();

        // Composite index to optimize scheduled worker scans for pending and overdue invoices.
        builder.HasIndex(i => new { i.Status, i.DueDate });

        builder.HasOne(i => i.Plan)
               .WithMany()
               .HasForeignKey(i => i.PlanId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(i => i.Customer)
               .WithMany()
               .HasForeignKey(i => i.CustomerId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
