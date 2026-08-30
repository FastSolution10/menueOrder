using MenueOrder.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MenueOrder.Infrastructure.Persistence.Configurations;

public class CheckCustomerBreakdownConfiguration : IEntityTypeConfiguration<CheckCustomerBreakdown>
{
    public void Configure(EntityTypeBuilder<CheckCustomerBreakdown> builder)
    {
        builder.HasKey(b => b.Id);

        builder.Property(b => b.CustomerSessionLabel).IsRequired().HasMaxLength(10);
        builder.Property(b => b.Subtotal).HasColumnType("decimal(10,2)");
        builder.Property(b => b.DiscountShare).HasColumnType("decimal(10,2)");
        builder.Property(b => b.TaxShare).HasColumnType("decimal(10,2)");
        builder.Property(b => b.ServiceChargeShare).HasColumnType("decimal(10,2)");
        builder.Property(b => b.Total).HasColumnType("decimal(10,2)");

        builder.Property(b => b.CreatedBy).HasMaxLength(256);
        builder.Property(b => b.UpdatedBy).HasMaxLength(256);
        builder.Property(b => b.RowVersion).IsRowVersion();

        builder.HasOne(b => b.Check)
            .WithMany(c => c.CustomerBreakdowns)
            .HasForeignKey(b => b.CheckId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(b => b.CheckId);
        builder.HasIndex(b => b.CustomerSessionId);
    }
}
