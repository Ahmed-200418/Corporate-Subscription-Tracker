using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using CorporateTracker.Domain.Entities;

namespace CorporateTracker.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<User> Users { get; }
    DbSet<Department> Departments { get; }
    DbSet<CostCenter> CostCenters { get; }
    DbSet<Vendor> Vendors { get; }
    DbSet<Subscription> Subscriptions { get; }
    DbSet<Expense> Expenses { get; }
    DbSet<AuditLog> AuditLogs { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
