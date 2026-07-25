using System.Collections.Generic;
using CorporateTracker.Domain.Common;

namespace CorporateTracker.Domain.Entities;

public class Department : AuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public decimal AnnualBudget { get; set; }

    // Navigation properties
    public ICollection<CostCenter> CostCenters { get; set; } = new List<CostCenter>();
    public ICollection<User> Users { get; set; } = new List<User>();
    public ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();
    public ICollection<Expense> Expenses { get; set; } = new List<Expense>();
}
