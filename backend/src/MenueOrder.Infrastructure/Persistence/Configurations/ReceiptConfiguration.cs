using MenueOrder.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MenueOrder.Infrastructure.Persistence.Configurations;

public class ReceiptConfiguration : IEntityTypeConfiguration<Receipt>
{
    public void Configure(EntityTypeBuilder<Receipt> builder)
    {
        builder.HasKey(r => r.Id);

        builder.Property(r => r.GrandTotal).HasColumnType("decimal(10,2)");
        builder.Property(r => r.SnapshotJson).IsRequired();

        builder.Property(r => r.CreatedBy).HasMaxLength(256);
        builder.Property(r => r.UpdatedBy).HasMaxLength(256);
        builder.Property(r => r.RowVersion).IsRowVersion();

        builder.HasOne(r => r.TableSession)
            .WithMany()
            .HasForeignKey(r => r.TableSessionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(r => r.TableSessionId).IsUnique();
    }
}
