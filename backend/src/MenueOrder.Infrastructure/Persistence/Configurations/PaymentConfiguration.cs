using MenueOrder.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MenueOrder.Infrastructure.Persistence.Configurations;

public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Amount).HasColumnType("decimal(10,2)");
        builder.Property(p => p.Reference).HasMaxLength(200);

        builder.Property(p => p.Method)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(p => p.CreatedBy).HasMaxLength(256);
        builder.Property(p => p.UpdatedBy).HasMaxLength(256);
        builder.Property(p => p.RowVersion).IsRowVersion();

        builder.HasOne(p => p.TableSession)
            .WithMany()
            .HasForeignKey(p => p.TableSessionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.Check)
            .WithMany()
            .HasForeignKey(p => p.CheckId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.CustomerSession)
            .WithMany()
            .HasForeignKey(p => p.CustomerSessionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(p => p.TableSessionId);
        builder.HasIndex(p => p.CheckId);
    }
}
