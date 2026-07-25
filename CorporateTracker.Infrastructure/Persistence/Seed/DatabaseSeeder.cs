using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Bogus;
using CorporateTracker.Application.Common.Security;
using CorporateTracker.Domain.Entities;
using CorporateTracker.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace CorporateTracker.Infrastructure.Persistence.Seed;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context)
    {
        // Check if database already has data
        if (await context.Departments.AnyAsync())
        {
            return; // Already seeded
        }

        // 1. Seed Departments & Cost Centers
        var departments = new List<Department>
        {
            new() { Name = "Engineering", Code = "ENG", AnnualBudget = 500000 },
            new() { Name = "Marketing", Code = "MKT", AnnualBudget = 300000 },
            new() { Name = "Human Resources", Code = "HR", AnnualBudget = 150000 },
            new() { Name = "Operations", Code = "OPS", AnnualBudget = 400000 },
            new() { Name = "Sales", Code = "SLS", AnnualBudget = 250000 }
        };

        foreach (var dept in departments)
        {
            dept.CostCenters.Add(new CostCenter { Name = $"{dept.Name} - Main", Code = $"{dept.Code}-MAIN" });
            dept.CostCenters.Add(new CostCenter { Name = $"{dept.Name} - R&D", Code = $"{dept.Code}-RD" });
        }

        context.Departments.AddRange(departments);
        await context.SaveChangesAsync();

        // 2. Seed Vendors
        var vendorNames = new[]
        {
            ("AWS", "https://aws.amazon.com", "billing@aws.com", VendorCategory.Cloud),
            ("GitHub", "https://github.com", "billing@github.com", VendorCategory.SaaS),
            ("Slack", "https://slack.com", "accounts@slack.com", VendorCategory.SaaS),
            ("Zoom", "https://zoom.us", "sales@zoom.us", VendorCategory.SaaS),
            ("OpenAI", "https://openai.com", "billing@openai.com", VendorCategory.SaaS),
            ("JetBrains", "https://jetbrains.com", "sales@jetbrains.com", VendorCategory.SaaS),
            ("Microsoft 365", "https://microsoft.com", "billing@microsoft.com", VendorCategory.SaaS),
            ("Google Workspace", "https://workspace.google.com", "billing@google.com", VendorCategory.SaaS),
            ("Datadog", "https://datadoghq.com", "billing@datadog.com", VendorCategory.SaaS),
            ("Salesforce", "https://salesforce.com", "accounts@salesforce.com", VendorCategory.SaaS),
            ("Figma", "https://figma.com", "billing@figma.com", VendorCategory.SaaS),
            ("Canva", "https://canva.com", "billing@canva.com", VendorCategory.SaaS),
            ("ZoomInfo", "https://zoominfo.com", "sales@zoominfo.com", VendorCategory.SaaS),
            ("Mailchimp", "https://mailchimp.com", "accounts@mailchimp.com", VendorCategory.SaaS),
            ("HubSpot", "https://hubspot.com", "billing@hubspot.com", VendorCategory.SaaS)
        };

        var vendors = vendorNames.Select(v => new Vendor
        {
            Name = v.Item1,
            WebsiteUrl = v.Item2,
            ContactEmail = v.Item3,
            Category = v.Item4
        }).ToList();

        context.Vendors.AddRange(vendors);
        await context.SaveChangesAsync();

        // 3. Seed Users
        var hashedDefaultPassword = PasswordHasher.HashPassword("Password123!");
        
        var users = new List<User>
        {
            new() { Email = "admin@corp.com", FullName = "Sarah Admin", Role = UserRole.Admin, PasswordHash = hashedDefaultPassword },
            new() { Email = "finance@corp.com", FullName = "John Finance", Role = UserRole.Finance, PasswordHash = hashedDefaultPassword },
            
            // Managers
            new() { Email = "eng.manager@corp.com", FullName = "Alex EngManager", Role = UserRole.Manager, PasswordHash = hashedDefaultPassword, DepartmentId = departments[0].Id },
            new() { Email = "mkt.manager@corp.com", FullName = "Emma MktManager", Role = UserRole.Manager, PasswordHash = hashedDefaultPassword, DepartmentId = departments[1].Id },
            new() { Email = "hr.manager@corp.com", FullName = "David HrManager", Role = UserRole.Manager, PasswordHash = hashedDefaultPassword, DepartmentId = departments[2].Id },

            // Employees
            new() { Email = "employee1@corp.com", FullName = "James Developer", Role = UserRole.Employee, PasswordHash = hashedDefaultPassword, DepartmentId = departments[0].Id },
            new() { Email = "employee2@corp.com", FullName = "Sophia Designer", Role = UserRole.Employee, PasswordHash = hashedDefaultPassword, DepartmentId = departments[1].Id },
            new() { Email = "employee3@corp.com", FullName = "Oliver OpsSpecialist", Role = UserRole.Employee, PasswordHash = hashedDefaultPassword, DepartmentId = departments[3].Id },
            new() { Email = "employee4@corp.com", FullName = "Isabella SalesRep", Role = UserRole.Employee, PasswordHash = hashedDefaultPassword, DepartmentId = departments[4].Id },
            new() { Email = "employee5@corp.com", FullName = "Lucas HRCoordinator", Role = UserRole.Employee, PasswordHash = hashedDefaultPassword, DepartmentId = departments[2].Id }
        };

        context.Users.AddRange(users);
        await context.SaveChangesAsync();

        // 4. Seed Subscriptions
        var faker = new Faker();
        var subscriptionFaker = new Faker<Subscription>()
            .RuleFor(s => s.Name, (f, s) => f.Commerce.ProductName() + " Subscription")
            .RuleFor(s => s.VendorId, f => f.PickRandom(vendors).Id)
            .RuleFor(s => s.DepartmentId, f => f.PickRandom(departments).Id)
            .RuleFor(s => s.Cost, f => f.Random.Decimal(10, 3000))
            .RuleFor(s => s.Currency, "USD")
            .RuleFor(s => s.BillingCycle, f => f.PickRandom<BillingCycle>())
            // Distribute renewal dates (past year to next 6 months)
            .RuleFor(s => s.RenewalDate, f => f.Date.Between(DateTime.UtcNow.AddMonths(-6), DateTime.UtcNow.AddMonths(6)))
            .RuleFor(s => s.AutoRenew, f => f.Random.Bool(0.7f)) // 70% auto-renew
            .RuleFor(s => s.Status, f => f.PickRandom<SubscriptionStatus>())
            .RuleFor(s => s.SeatsCount, f => f.Random.Number(0, 150)); // 0 seats will trigger SaaS Waste

        var subscriptions = subscriptionFaker.Generate(50);
        
        // Ensure some are specific renewal alert cases (e.g. active, auto-renew, renewing in exactly 30, 14, 7, or 1 days)
        var today = DateTime.UtcNow.Date;
        subscriptions[0].Status = SubscriptionStatus.Active;
        subscriptions[0].AutoRenew = true;
        subscriptions[0].RenewalDate = today.AddDays(30);

        subscriptions[1].Status = SubscriptionStatus.Active;
        subscriptions[1].AutoRenew = true;
        subscriptions[1].RenewalDate = today.AddDays(14);

        subscriptions[2].Status = SubscriptionStatus.Active;
        subscriptions[2].AutoRenew = true;
        subscriptions[2].RenewalDate = today.AddDays(7);

        subscriptions[3].Status = SubscriptionStatus.Active;
        subscriptions[3].AutoRenew = true;
        subscriptions[3].RenewalDate = today.AddDays(1);

        // Ensure some have 0 seats and status Active to simulate SaaS waste
        subscriptions[4].SeatsCount = 0;
        subscriptions[4].Status = SubscriptionStatus.Active;
        subscriptions[5].SeatsCount = 0;
        subscriptions[5].Status = SubscriptionStatus.Active;

        context.Subscriptions.AddRange(subscriptions);
        await context.SaveChangesAsync();

        // 5. Seed One-off Expenses
        // Distribute 150 expenses across the current calendar year
        var submitterUsers = users.Where(u => u.Role == UserRole.Employee || u.Role == UserRole.Manager).ToList();
        
        var expenseFaker = new Faker<Expense>()
            .RuleFor(e => e.Title, f => f.Commerce.Department() + " Equipment/Service")
            .RuleFor(e => e.Amount, f => f.Random.Decimal(20, 2500))
            .RuleFor(e => e.Currency, "USD")
            .RuleFor(e => e.PaymentDate, f => f.Date.Between(new DateTime(DateTime.UtcNow.Year, 1, 1), DateTime.UtcNow.AddMonths(1)))
            .RuleFor(e => e.Category, f => f.PickRandom<ExpenseCategory>())
            .RuleFor(e => e.ReceiptUrl, f => f.Image.PicsumUrl())
            .RuleFor(e => e.Status, f => f.PickRandomParam(ExpenseStatus.Approved, ExpenseStatus.Approved, ExpenseStatus.Pending, ExpenseStatus.Rejected)) // Weighted towards Approved
            .RuleFor(e => e.SubmittedById, f => f.PickRandom(submitterUsers).Id);

        var expenses = expenseFaker.Generate(150);

        // Map department and submitted user alignment
        foreach (var exp in expenses)
        {
            var user = submitterUsers.First(u => u.Id == exp.SubmittedById);
            exp.DepartmentId = user.DepartmentId ?? departments[0].Id;
        }

        context.Expenses.AddRange(expenses);
        await context.SaveChangesAsync();
    }
}
