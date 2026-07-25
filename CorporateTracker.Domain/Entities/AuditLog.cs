using System;
using CorporateTracker.Domain.Common;

namespace CorporateTracker.Domain.Entities;

public class AuditLog : BaseEntity
{
    public string EntityName { get; set; } = string.Empty;
    public Guid EntityId { get; set; }
    public string Action { get; set; } = string.Empty; // Create, Update, Delete, Approval, StatusChange
    public string ChangedBy { get; set; } = string.Empty;
    public DateTime TimestampUtc { get; set; } = DateTime.UtcNow;
    public string ChangesJson { get; set; } = string.Empty; // Old values and new values
}
