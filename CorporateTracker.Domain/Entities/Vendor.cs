using System.Collections.Generic;
using CorporateTracker.Domain.Common;
using CorporateTracker.Domain.Enums;

namespace CorporateTracker.Domain.Entities;

public class Vendor : AuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public string WebsiteUrl { get; set; } = string.Empty;
    public string ContactEmail { get; set; } = string.Empty;
    public VendorCategory Category { get; set; }

    // Navigation properties
    public ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();
}
