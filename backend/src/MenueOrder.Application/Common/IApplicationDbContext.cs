using MenueOrder.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace MenueOrder.Application.Common;

public interface IApplicationDbContext
{
    DbSet<Restaurant> Restaurants { get; }
    DbSet<Branch> Branches { get; }
    DbSet<StaffUser> StaffUsers { get; }
    DbSet<StaffAssignment> StaffAssignments { get; }
    DbSet<Station> Stations { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
