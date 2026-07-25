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

namespace CorporateTracker.Application.Features.Expenses.Queries.GetExpensesWithPagination;

public record GetExpensesWithPaginationQuery : IRequest<PaginatedList<ExpenseDto>>
{
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
    public string? SearchTerm { get; init; }
    public ExpenseCategory? Category { get; init; }
    public ExpenseStatus? Status { get; init; }
    public Guid? DepartmentId { get; init; }
    public Guid? SubmittedById { get; init; }
    public string SortColumn { get; init; } = "PaymentDate";
    public string SortOrder { get; init; } = "desc";
}

public class GetExpensesWithPaginationQueryHandler : IRequestHandler<GetExpensesWithPaginationQuery, PaginatedList<ExpenseDto>>
{
    private readonly IApplicationDbContext _context;

    public GetExpensesWithPaginationQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PaginatedList<ExpenseDto>> Handle(GetExpensesWithPaginationQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Expenses
            .Include(e => e.Department)
            .Include(e => e.SubmittedBy)
            .AsNoTracking();

        // Filters
        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var search = request.SearchTerm.ToLower();
            query = query.Where(e => e.Title.ToLower().Contains(search) || 
                                     e.Department.Name.ToLower().Contains(search) ||
                                     e.SubmittedBy.FullName.ToLower().Contains(search));
        }

        if (request.Category.HasValue)
        {
            query = query.Where(e => e.Category == request.Category.Value);
        }

        if (request.Status.HasValue)
        {
            query = query.Where(e => e.Status == request.Status.Value);
        }

        if (request.DepartmentId.HasValue)
        {
            query = query.Where(e => e.DepartmentId == request.DepartmentId.Value);
        }

        if (request.SubmittedById.HasValue)
        {
            query = query.Where(e => e.SubmittedById == request.SubmittedById.Value);
        }

        // Sorting
        query = request.SortColumn.ToLower() switch
        {
            "amount" => request.SortOrder == "desc" ? query.OrderByDescending(e => e.Amount) : query.OrderBy(e => e.Amount),
            "title" => request.SortOrder == "desc" ? query.OrderByDescending(e => e.Title) : query.OrderBy(e => e.Title),
            "category" => request.SortOrder == "desc" ? query.OrderByDescending(e => e.Category) : query.OrderBy(e => e.Category),
            "status" => request.SortOrder == "desc" ? query.OrderByDescending(e => e.Status) : query.OrderBy(e => e.Status),
            "department" => request.SortOrder == "desc" ? query.OrderByDescending(e => e.Department.Name) : query.OrderBy(e => e.Department.Name),
            "submittedby" => request.SortOrder == "desc" ? query.OrderByDescending(e => e.SubmittedBy.FullName) : query.OrderBy(e => e.SubmittedBy.FullName),
            _ => request.SortOrder == "desc" ? query.OrderByDescending(e => e.PaymentDate) : query.OrderBy(e => e.PaymentDate)
        };

        var projected = query.Select(e => new ExpenseDto
        {
            Id = e.Id,
            Title = e.Title,
            Amount = e.Amount,
            Currency = e.Currency,
            PaymentDate = e.PaymentDate,
            Category = e.Category,
            ReceiptUrl = e.ReceiptUrl,
            DepartmentId = e.DepartmentId,
            DepartmentName = e.Department.Name,
            SubmittedById = e.SubmittedById,
            SubmittedByName = e.SubmittedBy.FullName,
            Status = e.Status
        });

        return await PaginatedList<ExpenseDto>.CreateAsync(projected, request.PageNumber, request.PageSize, cancellationToken);
    }
}
