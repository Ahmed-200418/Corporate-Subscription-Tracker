using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CorporateTracker.Application.Common.Interfaces;
using CorporateTracker.Application.Common.Models;
using CorporateTracker.Application.DTOs;
using CorporateTracker.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CorporateTracker.Application.Features.Subscriptions.Queries.GetSubscriptionsWithPagination;

public record GetSubscriptionsWithPaginationQuery : IRequest<PaginatedList<SubscriptionDto>>
{
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
    public string? SearchTerm { get; init; }
    public SubscriptionStatus? Status { get; init; }
    public Guid? VendorId { get; init; }
    public Guid? DepartmentId { get; init; }
    public string SortColumn { get; init; } = "Name";
    public string SortOrder { get; init; } = "asc";
}

public class GetSubscriptionsWithPaginationQueryHandler : IRequestHandler<GetSubscriptionsWithPaginationQuery, PaginatedList<SubscriptionDto>>
{
    private readonly IApplicationDbContext _context;

    public GetSubscriptionsWithPaginationQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PaginatedList<SubscriptionDto>> Handle(GetSubscriptionsWithPaginationQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Subscriptions
            .Include(s => s.Vendor)
            .Include(s => s.Department)
            .AsNoTracking();

        // Filters
        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var search = request.SearchTerm.ToLower();
            query = query.Where(s => s.Name.ToLower().Contains(search) || 
                                     s.Vendor.Name.ToLower().Contains(search) ||
                                     s.Department.Name.ToLower().Contains(search));
        }

        if (request.Status.HasValue)
        {
            query = query.Where(s => s.Status == request.Status.Value);
        }

        if (request.VendorId.HasValue)
        {
            query = query.Where(s => s.VendorId == request.VendorId.Value);
        }

        if (request.DepartmentId.HasValue)
        {
            query = query.Where(s => s.DepartmentId == request.DepartmentId.Value);
        }

        // Sorting
        query = request.SortColumn.ToLower() switch
        {
            "cost" => request.SortOrder == "desc" ? query.OrderByDescending(s => s.Cost) : query.OrderBy(s => s.Cost),
            "renewaldate" => request.SortOrder == "desc" ? query.OrderByDescending(s => s.RenewalDate) : query.OrderBy(s => s.RenewalDate),
            "status" => request.SortOrder == "desc" ? query.OrderByDescending(s => s.Status) : query.OrderBy(s => s.Status),
            "vendor" => request.SortOrder == "desc" ? query.OrderByDescending(s => s.Vendor.Name) : query.OrderBy(s => s.Vendor.Name),
            "department" => request.SortOrder == "desc" ? query.OrderByDescending(s => s.Department.Name) : query.OrderBy(s => s.Department.Name),
            _ => request.SortOrder == "desc" ? query.OrderByDescending(s => s.Name) : query.OrderBy(s => s.Name)
        };

        var projected = query.Select(s => new SubscriptionDto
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
        });

        return await PaginatedList<SubscriptionDto>.CreateAsync(projected, request.PageNumber, request.PageSize, cancellationToken);
    }
}
