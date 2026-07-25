using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CorporateTracker.Application.Common.Interfaces;
using CorporateTracker.Application.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CorporateTracker.Application.Features.Departments.Queries.GetDepartments;

public record GetDepartmentsQuery : IRequest<List<DepartmentDto>>;

public class GetDepartmentsQueryHandler : IRequestHandler<GetDepartmentsQuery, List<DepartmentDto>>
{
    private readonly IApplicationDbContext _context;

    public GetDepartmentsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<DepartmentDto>> Handle(GetDepartmentsQuery request, CancellationToken cancellationToken)
    {
        var departments = await _context.Departments
            .Include(d => d.CostCenters)
            .OrderBy(d => d.Name)
            .ToListAsync(cancellationToken);

        return departments.Select(d => new DepartmentDto
        {
            Id = d.Id,
            Name = d.Name,
            Code = d.Code,
            AnnualBudget = d.AnnualBudget,
            CostCenters = d.CostCenters.Select(cc => new CostCenterDto
            {
                Id = cc.Id,
                Name = cc.Name,
                Code = cc.Code,
                DepartmentId = cc.DepartmentId
            }).ToList()
        }).ToList();
    }
}
