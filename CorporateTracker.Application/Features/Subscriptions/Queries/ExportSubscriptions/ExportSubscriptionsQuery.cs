using System;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using CorporateTracker.Application.Common.Interfaces;
using CorporateTracker.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CorporateTracker.Application.Features.Subscriptions.Queries.ExportSubscriptions;

public record ExportSubscriptionsQuery : IRequest<byte[]>
{
    public string? SearchTerm { get; init; }
    public Guid? DepartmentId { get; init; }
}

public class ExportSubscriptionsQueryHandler : IRequestHandler<ExportSubscriptionsQuery, byte[]>
{
    private readonly IApplicationDbContext _context;

    public ExportSubscriptionsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<byte[]> Handle(ExportSubscriptionsQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Subscriptions
            .Include(s => s.Department)
            .Include(s => s.Vendor)
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var search = request.SearchTerm.ToLower();
            query = query.Where(s => s.Name.ToLower().Contains(search) || 
                                     s.Department.Name.ToLower().Contains(search) ||
                                     s.Vendor.Name.ToLower().Contains(search));
        }

        if (request.DepartmentId.HasValue)
        {
            query = query.Where(s => s.DepartmentId == request.DepartmentId.Value);
        }

        var subscriptions = await query
            .OrderByDescending(s => s.RenewalDate)
            .ToListAsync(cancellationToken);

        var csv = new StringBuilder();
        csv.AppendLine("Id,Name,Vendor,Department,Cost,Currency,BillingCycle,RenewalDate,AutoRenew,Status,SeatsCount");

        foreach (var s in subscriptions)
        {
            var name = EscapeCsv(s.Name);
            var vendorName = EscapeCsv(s.Vendor.Name);
            var dept = EscapeCsv(s.Department.Name);
            
            csv.AppendLine($"{s.Id},{name},{vendorName},{dept},{s.Cost},{s.Currency},{s.BillingCycle},{s.RenewalDate:yyyy-MM-dd},{s.AutoRenew},{s.Status},{s.SeatsCount}");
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
