using MenueOrder.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MenueOrder.Infrastructure.Persistence.Configurations;

public class OrderItemModifierConfiguration : IEntityTypeConfiguration<OrderItemModifier>
{
    public void Configure(EntityTypeBuilder<OrderItemModifier> builder)
    {
        builder.HasKey(m => m.Id);

        builder.Property(m => m.NameSnapshot).IsRequired().HasMaxLength(200);
        builder.Property(m => m.PriceAdjustmentSnapshot).HasColumnType("decimal(10,2)");

        builder.Property(m => m.CreatedBy).HasMaxLength(256);
        builder.Property(m => m.UpdatedBy).HasMaxLength(256);
        builder.Property(m => m.RowVersion).IsRowVersion();

        builder.HasOne(m => m.OrderItem)
            .WithMany(i => i.Modifiers)
            .HasForeignKey(m => m.OrderItemId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<Modifier>()
            .WithMany()
            .HasForeignKey(m => m.ModifierId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(m => m.OrderItemId);
    }
}
