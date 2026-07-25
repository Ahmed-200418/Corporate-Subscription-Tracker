using System;
using System.Threading;
using System.Threading.Tasks;
using CorporateTracker.Application.Common.Interfaces;
using CorporateTracker.Application.Common.Models;
using CorporateTracker.Domain.Entities;
using CorporateTracker.Domain.Enums;
using FluentValidation;
using MediatR;

namespace CorporateTracker.Application.Features.Expenses.Commands.CreateExpense;

public record CreateExpenseCommand : IRequest<Result<Guid>>
{
    public string Title { get; init; } = string.Empty;
    public decimal Amount { get; init; }
    public string Currency { get; init; } = "USD";
    public DateTime PaymentDate { get; init; }
    public ExpenseCategory Category { get; init; }
    public string? ReceiptUrl { get; init; }
    public Guid DepartmentId { get; init; }
    public Guid SubmittedById { get; init; }
}

public class CreateExpenseCommandValidator : AbstractValidator<CreateExpenseCommand>
{
    public CreateExpenseCommandValidator()
    {
        RuleFor(x => x.Title).NotEmpty().WithMessage("Expense title is required.");
        RuleFor(x => x.Amount).GreaterThan(0).WithMessage("Amount must be greater than zero.");
        RuleFor(x => x.DepartmentId).NotEmpty().WithMessage("Department is required.");
        RuleFor(x => x.SubmittedById).NotEmpty().WithMessage("Submitted by user is required.");
    }
}

public class CreateExpenseCommandHandler : IRequestHandler<CreateExpenseCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;

    public CreateExpenseCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<Guid>> Handle(CreateExpenseCommand request, CancellationToken cancellationToken)
    {
        var expense = new Expense
        {
            Title = request.Title,
            Amount = request.Amount,
            Currency = request.Currency,
            PaymentDate = request.PaymentDate,
            Category = request.Category,
            ReceiptUrl = request.ReceiptUrl,
            DepartmentId = request.DepartmentId,
            SubmittedById = request.SubmittedById,
            Status = ExpenseStatus.Pending
        };

        _context.Expenses.Add(expense);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(expense.Id);
    }
}
