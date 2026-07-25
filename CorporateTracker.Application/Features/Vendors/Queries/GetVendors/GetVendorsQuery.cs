using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CorporateTracker.Application.Common.Interfaces;
using CorporateTracker.Application.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CorporateTracker.Application.Features.Vendors.Queries.GetVendors;

public record GetVendorsQuery : IRequest<List<VendorDto>>;

public class GetVendorsQueryHandler : IRequestHandler<GetVendorsQuery, List<VendorDto>>
{
    private readonly IApplicationDbContext _context;

    public GetVendorsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<VendorDto>> Handle(GetVendorsQuery request, CancellationToken cancellationToken)
    {
        var vendors = await _context.Vendors
            .OrderBy(v => v.Name)
            .ToListAsync(cancellationToken);

        return vendors.Select(v => new VendorDto
        {
            Id = v.Id,
            Name = v.Name,
            WebsiteUrl = v.WebsiteUrl,
            ContactEmail = v.ContactEmail,
            Category = v.Category
        }).ToList();
    }
}
