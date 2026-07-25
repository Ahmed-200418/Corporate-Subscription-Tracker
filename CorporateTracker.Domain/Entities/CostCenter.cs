using System;
using CorporateTracker.Domain.Common;

namespace CorporateTracker.Domain.Entities;

public class CostCenter : AuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;

    public Guid DepartmentId { get; set; }
    public Department Department { get; set; } = null!;
}
