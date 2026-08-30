using MenueOrder.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MenueOrder.Infrastructure.Persistence.Configurations;

public class CheckConfiguration : IEntityTypeConfiguration<Check>
{
    public void Configure(EntityTypeBuilder<Check> builder)
    {
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Subtotal).HasColumnType("decimal(10,2)");
        builder.Property(c => c.DiscountAmount).HasColumnType("decimal(10,2)");
        builder.Property(c => c.DiscountLabel).HasMaxLength(200);
        builder.Property(c => c.TaxAmount).HasColumnType("decimal(10,2)");
        builder.Property(c => c.ServiceChargeAmount).HasColumnType("decimal(10,2)");
        builder.Property(c => c.GrandTotal).HasColumnType("decimal(10,2)");

        builder.Property(c => c.CreatedBy).HasMaxLength(256);
        builder.Property(c => c.UpdatedBy).HasMaxLength(256);
        builder.Property(c => c.RowVersion).IsRowVersion();

        builder.HasOne(c => c.TableSession)
            .WithMany()
            .HasForeignKey(c => c.TableSessionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(c => c.TableSessionId).IsUnique();
    }
}
