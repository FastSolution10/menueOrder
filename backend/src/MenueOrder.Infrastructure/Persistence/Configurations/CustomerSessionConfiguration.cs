using MenueOrder.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MenueOrder.Infrastructure.Persistence.Configurations;

public class CustomerSessionConfiguration : IEntityTypeConfiguration<CustomerSession>
{
    public void Configure(EntityTypeBuilder<CustomerSession> builder)
    {
        builder.HasKey(s => s.Id);

        builder.Property(s => s.Label)
            .IsRequired()
            .HasMaxLength(10);

        builder.Property(s => s.SessionToken)
            .IsRequired()
            .HasMaxLength(64);

        builder.Property(s => s.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(s => s.CreatedBy).HasMaxLength(256);
        builder.Property(s => s.UpdatedBy).HasMaxLength(256);
        builder.Property(s => s.RowVersion).IsRowVersion();

        builder.HasOne(s => s.TableSession)
            .WithMany(t => t.CustomerSessions)
            .HasForeignKey(s => s.TableSessionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(s => s.TableSessionId);
        builder.HasIndex(s => s.SessionToken).IsUnique();
    }
}
