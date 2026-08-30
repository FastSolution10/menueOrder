using MenueOrder.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MenueOrder.Infrastructure.Persistence.Configurations;

public class StaffAssignmentConfiguration : IEntityTypeConfiguration<StaffAssignment>
{
    public void Configure(EntityTypeBuilder<StaffAssignment> builder)
    {
        builder.HasKey(a => a.Id);

        builder.Property(a => a.Role)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(a => a.CreatedBy)
            .HasMaxLength(256);

        builder.Property(a => a.UpdatedBy)
            .HasMaxLength(256);

        builder.Property(a => a.RowVersion)
            .IsRowVersion();

        builder.HasOne(a => a.StaffUser)
            .WithMany(u => u.Assignments)
            .HasForeignKey(a => a.StaffUserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(a => a.Branch)
            .WithMany()
            .HasForeignKey(a => a.BranchId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(a => a.Stations)
            .WithMany(s => s.Assignments)
            .UsingEntity(j => j.ToTable("StaffAssignmentStations"));

        builder.HasIndex(a => a.StaffUserId);
        builder.HasIndex(a => a.BranchId);
    }
}
