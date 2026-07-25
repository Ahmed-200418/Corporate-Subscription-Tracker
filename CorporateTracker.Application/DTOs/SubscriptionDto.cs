using System;
using CorporateTracker.Domain.Enums;

namespace CorporateTracker.Application.DTOs;

public class SubscriptionDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public Guid VendorId { get; set; }
    public string VendorName { get; set; } = string.Empty;
    public Guid DepartmentId { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
    public decimal Cost { get; set; }
    public string Currency { get; set; } = "USD";
    public BillingCycle BillingCycle { get; set; }
    public DateTime RenewalDate { get; set; }
    public bool AutoRenew { get; set; }
    public SubscriptionStatus Status { get; set; }
    public int SeatsCount { get; set; }

    // Risk indicator calculated dynamically
    public bool IsRenewalRisk => Status == SubscriptionStatus.Active && AutoRenew && (RenewalDate - DateTime.UtcNow).TotalDays <= 30;
}
