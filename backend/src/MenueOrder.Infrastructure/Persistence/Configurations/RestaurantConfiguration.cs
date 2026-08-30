using MenueOrder.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MenueOrder.Infrastructure.Persistence.Configurations;

public class RestaurantConfiguration : IEntityTypeConfiguration<Restaurant>
{
    public void Configure(EntityTypeBuilder<Restaurant> builder)
    {
        builder.HasKey(r => r.Id);

        builder.Property(r => r.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(r => r.LegalName)
            .HasMaxLength(200);

        builder.Property(r => r.LogoUrl)
            .HasMaxLength(2048);

        builder.Property(r => r.DefaultCurrency)
            .IsRequired()
            .HasMaxLength(3);

        builder.Property(r => r.CreatedBy)
            .HasMaxLength(256);

        builder.Property(r => r.UpdatedBy)
            .HasMaxLength(256);

        builder.Property(r => r.RowVersion)
            .IsRowVersion();

        builder.HasMany(r => r.Branches)
            .WithOne(b => b.Restaurant)
            .HasForeignKey(b => b.RestaurantId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
