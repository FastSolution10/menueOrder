using MenueOrder.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MenueOrder.Infrastructure.Persistence.Configurations;

public class TicketConfiguration : IEntityTypeConfiguration<Ticket>
{
    public void Configure(EntityTypeBuilder<Ticket> builder)
    {
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(t => t.CreatedBy).HasMaxLength(256);
        builder.Property(t => t.UpdatedBy).HasMaxLength(256);
        builder.Property(t => t.RowVersion).IsRowVersion();

        builder.HasOne(t => t.Station)
            .WithMany()
            .HasForeignKey(t => t.StationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(t => t.Table)
            .WithMany()
            .HasForeignKey(t => t.TableId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(t => t.StationId);
        builder.HasIndex(t => t.TableId);
    }
}
