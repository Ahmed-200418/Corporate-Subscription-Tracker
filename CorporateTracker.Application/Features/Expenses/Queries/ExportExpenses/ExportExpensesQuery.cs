using System;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using CorporateTracker.Application.Common.Interfaces;
using CorporateTracker.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CorporateTracker.Application.Features.Expenses.Queries.ExportExpenses;

public record ExportExpensesQuery : IRequest<byte[]>
{
    public string? SearchTerm { get; init; }
    public ExpenseCategory? Category { get; init; }
    public ExpenseStatus? Status { get; init; }
    public Guid? DepartmentId { get; init; }
}

public class ExportExpensesQueryHandler : IRequestHandler<ExportExpensesQuery, byte[]>
{
    private readonly IApplicationDbContext _context;

    public ExportExpensesQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<byte[]> Handle(ExportExpensesQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Expenses
            .Include(e => e.Department)
            .Include(e => e.SubmittedBy)
            .AsNoTracking();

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

        var expenses = await query
            .OrderByDescending(e => e.PaymentDate)
            .ToListAsync(cancellationToken);

        var csv = new StringBuilder();
        csv.AppendLine("Id,Title,Amount,Currency,PaymentDate,Category,Department,SubmittedBy,Status");

        foreach (var e in expenses)
        {
            var title = EscapeCsv(e.Title);
            var dept = EscapeCsv(e.Department.Name);
            var user = EscapeCsv(e.SubmittedBy.FullName);
            
            csv.AppendLine($"{e.Id},{title},{e.Amount},{e.Currency},{e.PaymentDate:yyyy-MM-dd},{e.Category},{dept},{user},{e.Status}");
        }

        return Encoding.UTF8.GetBytes(csv.ToString());
    }

    private string EscapeCsv(string? value)
    {
        if (string.IsNullOrEmpty(value)) return string.Empty;
        if (value.Contains(",") || value.Contains("\"") || value.Contains("\n") || value.Contains("\r"))
        {
            return $"\"{value.Replace("\"", "\"\"")}\"";
        }
        return value;
    }
}
