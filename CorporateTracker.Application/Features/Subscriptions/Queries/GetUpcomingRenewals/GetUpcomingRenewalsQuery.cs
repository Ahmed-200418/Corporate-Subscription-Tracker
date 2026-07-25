using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CorporateTracker.Application.Common.Interfaces;
using CorporateTracker.Application.DTOs;
using CorporateTracker.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CorporateTracker.Application.Features.Subscriptions.Queries.GetUpcomingRenewals;

public record GetUpcomingRenewalsQuery(int DaysAhead = 30) : IRequest<List<SubscriptionDto>>;

public class GetUpcomingRenewalsQueryHandler : IRequestHandler<GetUpcomingRenewalsQuery, List<SubscriptionDto>>
{
    private readonly IApplicationDbContext _context;

    public GetUpcomingRenewalsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<SubscriptionDto>> Handle(GetUpcomingRenewalsQuery request, CancellationToken cancellationToken)
    {
        var cutoffDate = DateTime.UtcNow.AddDays(request.DaysAhead);

        var subscriptions = await _context.Subscriptions
            .Include(s => s.Vendor)
            .Include(s => s.Department)
            .Where(s => s.Status == SubscriptionStatus.Active &&
                        s.RenewalDate >= DateTime.UtcNow &&
                        s.RenewalDate <= cutoffDate)
            .OrderBy(s => s.RenewalDate)
            .ToListAsync(cancellationToken);

        return subscriptions.Select(s => new SubscriptionDto
        {
            Id = s.Id,
            Name = s.Name,
            VendorId = s.VendorId,
            VendorName = s.Vendor.Name,
            DepartmentId = s.DepartmentId,
            DepartmentName = s.Department.Name,
            Cost = s.Cost,
            Currency = s.Currency,
            BillingCycle = s.BillingCycle,
            RenewalDate = s.RenewalDate,
            AutoRenew = s.AutoRenew,
            Status = s.Status,
            SeatsCount = s.SeatsCount
        }).ToList();
    }
}
