using MenueOrder.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MenueOrder.Infrastructure.Persistence.Configurations;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.HasKey(o => o.Id);

        builder.Property(o => o.CreatedBy).HasMaxLength(256);
        builder.Property(o => o.UpdatedBy).HasMaxLength(256);
        builder.Property(o => o.RowVersion).IsRowVersion();

        builder.HasOne(o => o.CustomerSession)
            .WithMany()
            .HasForeignKey(o => o.CustomerSessionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(o => o.TableSession)
            .WithMany()
            .HasForeignKey(o => o.TableSessionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(o => o.CustomerSessionId);
        builder.HasIndex(o => o.TableSessionId);
        builder.HasIndex(o => o.BranchId);
    }
}
