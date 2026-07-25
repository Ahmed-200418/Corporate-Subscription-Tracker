using System.Collections.Generic;

namespace CorporateTracker.Application.DTOs;

public class DashboardStatsDto
{
    public decimal TotalMonthlyBurn { get; set; }
    public decimal TotalAnnualBudget { get; set; }
    public decimal TotalYtdSpend { get; set; }
    public decimal RemainingBudget => TotalAnnualBudget - TotalYtdSpend;
    public decimal SaaSWaste { get; set; }
    public int PendingExpensesCount { get; set; }
    public decimal PendingExpensesAmount { get; set; }

    public List<MonthlySpendDto> MonthlySpendTrend { get; set; } = new();
    public List<DepartmentBudgetActualDto> DepartmentBreakdown { get; set; } = new();
    public List<CategorySpendDto> CategoryBreakdown { get; set; } = new();
}

public class MonthlySpendDto
{
    public string MonthName { get; set; } = string.Empty;
    public decimal SubscriptionsAmount { get; set; }
    public decimal ExpensesAmount { get; set; }
    public decimal Total => SubscriptionsAmount + ExpensesAmount;
}

public class DepartmentBudgetActualDto
{
    public string DepartmentName { get; set; } = string.Empty;
    public string DepartmentCode { get; set; } = string.Empty;
    public decimal AnnualBudget { get; set; }
    public decimal YtdSpend { get; set; }
    public decimal Variance => AnnualBudget - YtdSpend;
}

public class CategorySpendDto
{
    public string CategoryName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
}
