using System;
using CorporateTracker.Domain.Common;
using CorporateTracker.Domain.Enums;

namespace CorporateTracker.Domain.Entities;

public class Subscription : AuditableEntity
{
    public string Name { get; set; } = string.Empty;

    public Guid VendorId { get; set; }
    public Vendor Vendor { get; set; } = null!;

    public Guid DepartmentId { get; set; }
    public Department Department { get; set; } = null!;

    public decimal Cost { get; set; }
    public string Currency { get; set; } = "USD";
    public BillingCycle BillingCycle { get; set; }
    public DateTime RenewalDate { get; set; }
    public bool AutoRenew { get; set; }
    public SubscriptionStatus Status { get; set; }
    public int SeatsCount { get; set; }
}
