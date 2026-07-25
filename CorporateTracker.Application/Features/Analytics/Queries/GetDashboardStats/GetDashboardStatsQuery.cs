using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CorporateTracker.Application.Common.Interfaces;
using CorporateTracker.Application.DTOs;
using CorporateTracker.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CorporateTracker.Application.Features.Analytics.Queries.GetDashboardStats;

public record GetDashboardStatsQuery : IRequest<DashboardStatsDto>;

public class GetDashboardStatsQueryHandler : IRequestHandler<GetDashboardStatsQuery, DashboardStatsDto>
{
    private readonly IApplicationDbContext _context;

    public GetDashboardStatsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardStatsDto> Handle(GetDashboardStatsQuery request, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var currentYearStart = new DateTime(now.Year, 1, 1);
        var currentMonthStart = new DateTime(now.Year, now.Month, 1);

        // Fetch subscriptions & expenses in memory to perform calculations easily (it's safe as our seeder sizes are small)
        var subscriptions = await _context.Subscriptions
            .Include(s => s.Department)
            .Include(s => s.Vendor)
            .ToListAsync(cancellationToken);

        var expenses = await _context.Expenses
            .Include(e => e.Department)
            .ToListAsync(cancellationToken);

        var departments = await _context.Departments
            .ToListAsync(cancellationToken);

        // 1. Calculate Monthly Burn
        // Active subscription monthly equivalents
        decimal activeSubscriptionsMonthlyEquivalent = 0;
        foreach (var sub in subscriptions.Where(s => s.Status == SubscriptionStatus.Active))
        {
            activeSubscriptionsMonthlyEquivalent += sub.BillingCycle == BillingCycle.Monthly 
                ? sub.Cost 
                : sub.Cost / 12;
        }

        // Expenses paid in the current month
        decimal currentMonthExpenses = expenses
            .Where(e => e.PaymentDate >= currentMonthStart && e.Status == ExpenseStatus.Approved)
            .Sum(e => e.Amount);

        decimal totalMonthlyBurn = activeSubscriptionsMonthlyEquivalent + currentMonthExpenses;

        // 2. Budgets & YTD Spend
        decimal totalAnnualBudget = departments.Sum(d => d.AnnualBudget);

        // YTD Spend = Approved Expenses in current year + active subscriptions pro-rated YTD
        decimal ytdApprovedExpenses = expenses
            .Where(e => e.PaymentDate >= currentYearStart && e.Status == ExpenseStatus.Approved)
            .Sum(e => e.Amount);

        // For YTD subscriptions, we multiply active subscriptions monthly equivalent by current elapsed months
        int elapsedMonthsInYear = now.Month;
        decimal ytdSubscriptionsSpend = activeSubscriptionsMonthlyEquivalent * elapsedMonthsInYear;
        decimal totalYtdSpend = ytdApprovedExpenses + ytdSubscriptionsSpend;

        // 3. SaaS Waste
        // Defined as Active subscriptions with 0 seats, or Paused subscriptions
        decimal saasWaste = 0;
        foreach (var sub in subscriptions)
        {
            if (sub.Status == SubscriptionStatus.Paused)
            {
                saasWaste += sub.BillingCycle == BillingCycle.Monthly ? sub.Cost : sub.Cost / 12;
            }
            else if (sub.Status == SubscriptionStatus.Active && sub.SeatsCount == 0)
            {
                saasWaste += sub.BillingCycle == BillingCycle.Monthly ? sub.Cost : sub.Cost / 12;
            }
        }

        // 4. Pending Expenses
        var pendingExpenses = expenses.Where(e => e.Status == ExpenseStatus.Pending).ToList();
        int pendingExpensesCount = pendingExpenses.Count;
        decimal pendingExpensesAmount = pendingExpenses.Sum(e => e.Amount);

        // 5. Monthly Spend Trend (Last 6 months)
        var monthlySpendTrend = new List<MonthlySpendDto>();
        for (int i = 5; i >= 0; i--)
        {
            var monthDate = now.AddMonths(-i);
            var monthStart = new DateTime(monthDate.Year, monthDate.Month, 1);
            var monthEnd = monthStart.AddMonths(1).AddTicks(-1);

            // Expenses in that month
            decimal monthExpenses = expenses
                .Where(e => e.PaymentDate >= monthStart && e.PaymentDate <= monthEnd && e.Status == ExpenseStatus.Approved)
                .Sum(e => e.Amount);

            // Subscriptions active in that month (approximate based on current active ones)
            decimal monthSubs = activeSubscriptionsMonthlyEquivalent;

            monthlySpendTrend.Add(new MonthlySpendDto
            {
                MonthName = monthStart.ToString("MMM yyyy", CultureInfo.InvariantCulture),
                SubscriptionsAmount = monthSubs,
                ExpensesAmount = monthExpenses
            });
        }

        // 6. Department Breakdown
        var departmentBreakdown = new List<DepartmentBudgetActualDto>();
        foreach (var dept in departments)
        {
            decimal deptYtdExpenses = expenses
                .Where(e => e.DepartmentId == dept.Id && e.PaymentDate >= currentYearStart && e.Status == ExpenseStatus.Approved)
                .Sum(e => e.Amount);

            decimal deptActiveSubsMonthly = subscriptions
                .Where(s => s.DepartmentId == dept.Id && s.Status == SubscriptionStatus.Active)
                .Sum(s => s.BillingCycle == BillingCycle.Monthly ? s.Cost : s.Cost / 12);

            decimal deptYtdSubs = deptActiveSubsMonthly * elapsedMonthsInYear;
            decimal deptYtdSpend = deptYtdExpenses + deptYtdSubs;

            departmentBreakdown.Add(new DepartmentBudgetActualDto
            {
                DepartmentName = dept.Name,
                DepartmentCode = dept.Code,
                AnnualBudget = dept.AnnualBudget,
                YtdSpend = deptYtdSpend
            });
        }

        // 7. Category Breakdown
        var categoryBreakdown = new List<CategorySpendDto>
        {
            new() { CategoryName = "Subscriptions (Monthly Burn)", Amount = activeSubscriptionsMonthlyEquivalent }
        };

        var groupedExpenses = expenses
            .Where(e => e.PaymentDate >= currentMonthStart && e.Status == ExpenseStatus.Approved)
            .GroupBy(e => e.Category)
            .Select(g => new CategorySpendDto
            {
                CategoryName = g.Key.ToString(),
                Amount = g.Sum(e => e.Amount)
            }).ToList();

        categoryBreakdown.AddRange(groupedExpenses);

        return new DashboardStatsDto
        {
            TotalMonthlyBurn = totalMonthlyBurn,
            TotalAnnualBudget = totalAnnualBudget,
            TotalYtdSpend = totalYtdSpend,
            SaaSWaste = saasWaste,
            PendingExpensesCount = pendingExpensesCount,
            PendingExpensesAmount = pendingExpensesAmount,
            MonthlySpendTrend = monthlySpendTrend,
            DepartmentBreakdown = departmentBreakdown,
            CategoryBreakdown = categoryBreakdown
        };
    }
}
