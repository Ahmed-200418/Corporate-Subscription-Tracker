using System;
using System.Threading;
using System.Threading.Tasks;
using CorporateTracker.Application.Common.Interfaces;
using CorporateTracker.Application.Common.Models;
using CorporateTracker.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CorporateTracker.Application.Features.Expenses.Commands.UpdateExpense;

public record UpdateExpenseCommand : IRequest<Result>
{
    public Guid Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public decimal Amount { get; init; }
    public ExpenseCategory Category { get; init; }
    public DateTime PaymentDate { get; init; }
    public string? ReceiptUrl { get; init; }
    public Guid DepartmentId { get; init; }
}

public class UpdateExpenseCommandValidator : AbstractValidator<UpdateExpenseCommand>
{
    public UpdateExpenseCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty().WithMessage("Expense ID is required.");
        RuleFor(x => x.Title).NotEmpty().WithMessage("Expense title is required.");
        RuleFor(x => x.Amount).GreaterThan(0).WithMessage("Amount must be greater than zero.");
        RuleFor(x => x.DepartmentId).NotEmpty().WithMessage("Department is required.");
    }
}

public class UpdateExpenseCommandHandler : IRequestHandler<UpdateExpenseCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public UpdateExpenseCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result> Handle(UpdateExpenseCommand request, CancellationToken cancellationToken)
    {
        var expense = await _context.Expenses
            .FirstOrDefaultAsync(e => e.Id == request.Id, cancellationToken);

        if (expense == null)
        {
            return Result.Failure("Expense not found.");
        }

        expense.Title = request.Title;
        expense.Amount = request.Amount;
        expense.Category = request.Category;
        expense.PaymentDate = request.PaymentDate;
        expense.ReceiptUrl = request.ReceiptUrl;
        expense.DepartmentId = request.DepartmentId;

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}

