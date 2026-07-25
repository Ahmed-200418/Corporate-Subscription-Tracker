using System;
using CorporateTracker.Domain.Enums;

namespace CorporateTracker.Application.DTOs;

public class VendorDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string WebsiteUrl { get; set; } = string.Empty;
    public string ContactEmail { get; set; } = string.Empty;
    public VendorCategory Category { get; set; }
}
