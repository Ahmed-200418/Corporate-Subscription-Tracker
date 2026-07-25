using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CorporateTracker.Application.Common.Interfaces;
using CorporateTracker.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace CorporateTracker.Infrastructure.BackgroundJobs;

public class RenewalAlertJob : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<RenewalAlertJob> _logger;

    public RenewalAlertJob(IServiceProvider serviceProvider, ILogger<RenewalAlertJob> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Renewal Alert Background Job is starting.");

        // Loop until service stops. Runs once every 24 hours.
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await EvaluateRenewalsAndSendAlertsAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while evaluating renewals.");
            }

            // Wait 24 hours
            await Task.Delay(TimeSpan.FromHours(24), stoppingToken);
        }

        _logger.LogInformation("Renewal Alert Background Job is stopping.");
    }

    public async Task EvaluateRenewalsAndSendAlertsAsync()
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<IApplicationDbContext>();
        var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();

        var today = DateTime.UtcNow.Date;
        var alertDays = new[] { 30, 14, 7, 1 };

        // Load all active subscriptions that auto-renew
        var activeSubscriptions = await context.Subscriptions
            .Include(s => s.Vendor)
            .Include(s => s.Department)
            .Where(s => s.Status == SubscriptionStatus.Active && s.AutoRenew)
            .ToListAsync();

        _logger.LogInformation("Evaluating {Count} active, auto-renewing subscriptions.", activeSubscriptions.Count);

        foreach (var sub in activeSubscriptions)
        {
            var renewalDate = sub.RenewalDate.Date;
            var daysUntilRenewal = (renewalDate - today).Days;

            if (alertDays.Contains(daysUntilRenewal))
            {
                // Find users in this department or managers to notify
                var managers = await context.Users
                    .Where(u => u.DepartmentId == sub.DepartmentId && u.Role == UserRole.Manager)
                    .Select(u => u.Email)
                    .ToListAsync();

                // If no department manager, default to notifying admin/finance
                if (!managers.Any())
                {
                    managers = await context.Users
                        .Where(u => u.Role == UserRole.Admin || u.Role == UserRole.Finance)
                        .Select(u => u.Email)
                        .ToListAsync();
                }

                var subject = $"Renewal Warning: {sub.Name} renewing in {daysUntilRenewal} days!";
                var body = $@"<h2>Subscription Renewal Warning</h2>
                    <p>The subscription <strong>{sub.Name}</strong> from vendor <strong>{sub.Vendor.Name}</strong> is scheduled for auto-renewal on <strong>{sub.RenewalDate:yyyy-MM-dd}</strong> ({daysUntilRenewal} days from now).</p>
                    <p><strong>Cost:</strong> {sub.Cost} {sub.Currency} ({sub.BillingCycle})</p>
                    <p><strong>Department:</strong> {sub.Department.Name}</p>
                    <p><strong>Seats:</strong> {sub.SeatsCount}</p>
                    <br/>
                    <p>Please review this subscription. If it is no longer required, please disable Auto-Renew or Cancel the subscription in the Corporate Expense & Subscription Tracker.</p>";

                foreach (var email in managers)
                {
                    await emailService.SendEmailAsync(email, subject, body);
                }

                _logger.LogInformation("Sent T-{Days} renewal alert for subscription '{Name}' (ID: {Id}) to {Count} managers.",
                    daysUntilRenewal, sub.Name, sub.Id, managers.Count);
            }
        }
    }
}
