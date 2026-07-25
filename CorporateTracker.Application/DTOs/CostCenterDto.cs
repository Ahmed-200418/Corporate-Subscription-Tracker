using System;

namespace CorporateTracker.Application.DTOs;

public class CostCenterDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public Guid DepartmentId { get; set; }
}
