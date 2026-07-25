using System;
using System.Collections.Generic;
using CorporateTracker.Domain.Common;
using CorporateTracker.Domain.Enums;

namespace CorporateTracker.Domain.Entities;

public class User : AuditableEntity
{
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public UserRole Role { get; set; }

    public Guid? DepartmentId { get; set; }
    public Department? Department { get; set; }

    // Navigation properties
    public ICollection<Expense> Expenses { get; set; } = new List<Expense>();
}
