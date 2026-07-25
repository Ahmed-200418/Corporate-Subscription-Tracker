using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using CorporateTracker.Application.Common.Interfaces;
using CorporateTracker.Domain.Common;
using CorporateTracker.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace CorporateTracker.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext, IApplicationDbContext
{
    private readonly ICurrentUserService _currentUserService;

    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options,
        ICurrentUserService currentUserService) : base(options)
    {
        _currentUserService = currentUserService;
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<CostCenter> CostCenters => Set<CostCenter>();
    public DbSet<Vendor> Vendors => Set<Vendor>();
    public DbSet<Subscription> Subscriptions => Set<Subscription>();
    public DbSet<Expense> Expenses => Set<Expense>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure User unique index
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        // Configure Subscription Indexes
        modelBuilder.Entity<Subscription>()
            .HasIndex(s => s.RenewalDate);
        modelBuilder.Entity<Subscription>()
            .HasIndex(s => s.Status);

        // Configure Decimal Precision
        foreach (var property in modelBuilder.Model.GetEntityTypes()
            .SelectMany(t => t.GetProperties())
            .Where(p => p.ClrType == typeof(decimal) || p.ClrType == typeof(decimal?)))
        {
            property.SetPrecision(18);
            property.SetScale(2);
        }

        // Configure global Query Filter for soft delete
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (typeof(ISoftDelete).IsAssignableFrom(entityType.ClrType))
            {
                var parameter = Expression.Parameter(entityType.ClrType, "e");
                var property = Expression.Property(parameter, nameof(ISoftDelete.IsDeleted));
                var comparison = Expression.Equal(property, Expression.Constant(false));
                var lambda = Expression.Lambda(comparison, parameter);
                
                modelBuilder.Entity(entityType.ClrType).HasQueryFilter(lambda);
            }
        }
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var currentUserId = _currentUserService.UserId ?? "System";
        var auditEntries = new List<AuditEntry>();

        // 1. Audit Metadata & Capture Changes
        foreach (var entry in ChangeTracker.Entries())
        {
            if (entry.Entity is AuditableEntity auditable)
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        auditable.CreatedAtUtc = DateTime.UtcNow;
                        auditable.CreatedBy = currentUserId;
                        break;
                    case EntityState.Modified:
                        auditable.LastModifiedAtUtc = DateTime.UtcNow;
                        auditable.LastModifiedBy = currentUserId;
                        break;
                    case EntityState.Deleted:
                        // Intercept and convert to soft-delete
                        entry.State = EntityState.Modified;
                        auditable.IsDeleted = true;
                        auditable.LastModifiedAtUtc = DateTime.UtcNow;
                        auditable.LastModifiedBy = currentUserId;
                        break;
                }
            }

            // Capture audit details for Subscription & Expense changes
            if ((entry.Entity is Subscription || entry.Entity is Expense) && 
                (entry.State == EntityState.Added || entry.State == EntityState.Modified || entry.State == EntityState.Deleted || (entry.Entity is ISoftDelete sd && sd.IsDeleted)))
            {
                var auditEntry = new AuditEntry(entry)
                {
                    TableName = entry.Entity.GetType().Name,
                    ChangedBy = currentUserId
                };
                auditEntries.Add(auditEntry);
            }
        }

        // Save changes first to get database-generated IDs for added entities
        var result = await base.SaveChangesAsync(cancellationToken);

        // 2. Write captured audit logs
        if (auditEntries.Any())
        {
            var logs = auditEntries.Select(e => e.ToAuditLog()).ToList();
            AuditLogs.AddRange(logs);
            await base.SaveChangesAsync(cancellationToken);
        }

        return result;
    }

    // Helper class for capturing EF changes
    private class AuditEntry
    {
        public EntityEntry Entry { get; }
        public string TableName { get; set; } = string.Empty;
        public string ChangedBy { get; set; } = string.Empty;
        public Dictionary<string, object?> OldValues { get; } = new();
        public Dictionary<string, object?> NewValues { get; } = new();
        public string Action { get; set; } = string.Empty;

        public AuditEntry(EntityEntry entry)
        {
            Entry = entry;
            ParseValues();
        }

        private void ParseValues()
        {
            var isSoftDelete = Entry.Entity is ISoftDelete sd && sd.IsDeleted;

            if (Entry.State == EntityState.Added)
            {
                Action = "Create";
                foreach (var prop in Entry.Properties)
                {
                    NewValues[prop.Metadata.Name] = prop.CurrentValue;
                }
            }
            else if (Entry.State == EntityState.Deleted || isSoftDelete)
            {
                Action = isSoftDelete ? "SoftDelete" : "Delete";
                foreach (var prop in Entry.Properties)
                {
                    OldValues[prop.Metadata.Name] = prop.OriginalValue;
                }
            }
            else if (Entry.State == EntityState.Modified)
            {
                Action = "Update";
                foreach (var prop in Entry.Properties)
                {
                    if (prop.IsModified)
                    {
                        OldValues[prop.Metadata.Name] = prop.OriginalValue;
                        NewValues[prop.Metadata.Name] = prop.CurrentValue;
                    }
                }
            }
        }

        public AuditLog ToAuditLog()
        {
            var entityId = Entry.Property("Id").CurrentValue is Guid id ? id : Guid.Empty;
            
            var changes = new
            {
                Old = OldValues,
                New = NewValues
            };

            return new AuditLog
            {
                EntityName = TableName,
                EntityId = entityId,
                Action = Action,
                ChangedBy = ChangedBy,
                TimestampUtc = DateTime.UtcNow,
                ChangesJson = JsonSerializer.Serialize(changes)
            };
        }
    }
}
