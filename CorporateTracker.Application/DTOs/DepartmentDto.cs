using System;
using System.Collections.Generic;

namespace CorporateTracker.Application.DTOs;

public class DepartmentDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public decimal AnnualBudget { get; set; }
    public List<CostCenterDto> CostCenters { get; set; } = new();
}
