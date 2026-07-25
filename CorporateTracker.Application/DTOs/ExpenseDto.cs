using System;
using CorporateTracker.Domain.Enums;

namespace CorporateTracker.Application.DTOs;

public class ExpenseDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "USD";
    public DateTime PaymentDate { get; set; }
    public ExpenseCategory Category { get; set; }
    public string? ReceiptUrl { get; set; }
    public Guid DepartmentId { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
    public Guid SubmittedById { get; set; }
    public string SubmittedByName { get; set; } = string.Empty;
    public ExpenseStatus Status { get; set; }
}
