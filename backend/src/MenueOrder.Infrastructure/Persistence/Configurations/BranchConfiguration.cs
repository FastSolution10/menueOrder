using System.Text.Json;
using MenueOrder.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MenueOrder.Infrastructure.Persistence.Configurations;

public class BranchConfiguration : IEntityTypeConfiguration<Branch>
{
    public void Configure(EntityTypeBuilder<Branch> builder)
    {
        builder.HasKey(b => b.Id);

        builder.Property(b => b.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(b => b.Address)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(b => b.City)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(b => b.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(b => b.Latitude)
            .HasColumnType("decimal(9,6)");

        builder.Property(b => b.Longitude)
            .HasColumnType("decimal(9,6)");

        builder.Property(b => b.TaxRatePercent)
            .HasColumnType("decimal(5,2)");

        builder.Property(b => b.ServiceChargePercent)
            .HasColumnType("decimal(5,2)");

        builder.Property(b => b.CurrencyOverride)
            .HasMaxLength(3);

        builder.Property(b => b.MaxOrdersPerCustomerSessionPerWindow)
            .HasDefaultValue(10);

        builder.Property(b => b.RateLimitWindowMinutes)
            .HasDefaultValue(15);

        builder.Property(b => b.CreatedBy)
            .HasMaxLength(256);

        builder.Property(b => b.UpdatedBy)
            .HasMaxLength(256);

        builder.Property(b => b.RowVersion)
            .IsRowVersion();

        builder.Property(b => b.OpeningHours)
            .HasConversion(
                hours => JsonSerializer.Serialize(hours, (JsonSerializerOptions?)null),
                json => JsonSerializer.Deserialize<List<OpeningHour>>(json, (JsonSerializerOptions?)null) ?? new List<OpeningHour>())
            .Metadata.SetValueComparer(new Microsoft.EntityFrameworkCore.ChangeTracking.ValueComparer<List<OpeningHour>>(
                (a, b) => JsonSerializer.Serialize(a, (JsonSerializerOptions?)null) == JsonSerializer.Serialize(b, (JsonSerializerOptions?)null),
                v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null).GetHashCode(),
                v => JsonSerializer.Deserialize<List<OpeningHour>>(JsonSerializer.Serialize(v, (JsonSerializerOptions?)null), (JsonSerializerOptions?)null)!));

        builder.HasIndex(b => b.RestaurantId);
    }
}
