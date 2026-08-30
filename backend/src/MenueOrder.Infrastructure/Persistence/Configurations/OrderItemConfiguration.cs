using MenueOrder.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MenueOrder.Infrastructure.Persistence.Configurations;

public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.HasKey(i => i.Id);

        builder.Property(i => i.ItemNameSnapshot).IsRequired().HasMaxLength(200);
        builder.Property(i => i.UnitPriceSnapshot).HasColumnType("decimal(10,2)");
        builder.Property(i => i.RejectionReason).HasMaxLength(200);

        builder.Property(i => i.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(i => i.CreatedBy).HasMaxLength(256);
        builder.Property(i => i.UpdatedBy).HasMaxLength(256);
        builder.Property(i => i.RowVersion).IsRowVersion();

        builder.HasOne(i => i.Order)
            .WithMany(o => o.Items)
            .HasForeignKey(i => i.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(i => i.MenuItem)
            .WithMany()
            .HasForeignKey(i => i.MenuItemId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(i => i.Station)
            .WithMany()
            .HasForeignKey(i => i.StationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(i => i.Ticket)
            .WithMany(t => t.Items)
            .HasForeignKey(i => i.TicketId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(i => i.OrderId);
        builder.HasIndex(i => i.MenuItemId);
        builder.HasIndex(i => i.StationId);
        builder.HasIndex(i => i.TicketId);
    }
}
