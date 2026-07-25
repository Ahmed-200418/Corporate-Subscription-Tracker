using System;
using CorporateTracker.Domain.Common;
using CorporateTracker.Domain.Enums;

namespace CorporateTracker.Domain.Entities;

public class Expense : AuditableEntity
{
    public string Title { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "USD";
    public DateTime PaymentDate { get; set; }
    public ExpenseCategory Category { get; set; }
    public string? ReceiptUrl { get; set; }

    public Guid DepartmentId { get; set; }
    public Department Department { get; set; } = null!;

    public Guid SubmittedById { get; set; }
    public User SubmittedBy { get; set; } = null!;

    public ExpenseStatus Status { get; set; }
}
