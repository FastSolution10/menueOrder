using MenueOrder.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MenueOrder.Infrastructure.Persistence.Configurations;

public class MenuItemConfiguration : IEntityTypeConfiguration<MenuItem>
{
    public void Configure(EntityTypeBuilder<MenuItem> builder)
    {
        builder.HasKey(i => i.Id);

        builder.Property(i => i.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(i => i.Description)
            .HasMaxLength(2000);

        // Stores a data: URL (no blob storage exists yet — see Item Editor's client-side FileReader),
        // which can run to hundreds of KB as base64 text, so this deliberately has no length cap.
        builder.Property(i => i.PhotoUrl)
            .HasColumnType("nvarchar(max)");

        builder.Property(i => i.Price)
            .HasColumnType("decimal(10,2)");

        builder.Property(i => i.Availability)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(30);

        builder.Property(i => i.CreatedBy).HasMaxLength(256);
        builder.Property(i => i.UpdatedBy).HasMaxLength(256);
        builder.Property(i => i.RowVersion).IsRowVersion();

        builder.HasOne(i => i.Branch)
            .WithMany()
            .HasForeignKey(i => i.BranchId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(i => i.Category)
            .WithMany(c => c.Items)
            .HasForeignKey(i => i.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(i => i.Station)
            .WithMany()
            .HasForeignKey(i => i.StationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(i => i.ModifierGroups)
            .WithMany(g => g.Items)
            .UsingEntity(j => j.ToTable("MenuItemModifierGroups"));

        builder.HasIndex(i => i.BranchId);
        builder.HasIndex(i => i.CategoryId);
    }
}
