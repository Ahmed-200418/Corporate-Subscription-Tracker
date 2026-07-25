using System;
using System.Threading;
using System.Threading.Tasks;
using CorporateTracker.Application.Common.Interfaces;
using CorporateTracker.Application.Common.Models;
using CorporateTracker.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CorporateTracker.Application.Features.Expenses.Commands.UpdateExpenseStatus;

public record UpdateExpenseStatusCommand(Guid Id, ExpenseStatus Status) : IRequest<Result>;

public class UpdateExpenseStatusCommandValidator : AbstractValidator<UpdateExpenseStatusCommand>
{
    public UpdateExpenseStatusCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty().WithMessage("Expense ID is required.");
        RuleFor(x => x.Status).IsInEnum().WithMessage("A valid status is required.");
    }
}

public class UpdateExpenseStatusCommandHandler : IRequestHandler<UpdateExpenseStatusCommand, Result>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public UpdateExpenseStatusCommandHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result> Handle(UpdateExpenseStatusCommand request, CancellationToken cancellationToken)
    {
        var userRoleStr = _currentUserService.UserRole;
        if (string.IsNullOrEmpty(userRoleStr) || 
            (userRoleStr != nameof(UserRole.Admin) && 
             userRoleStr != nameof(UserRole.Finance) && 
             userRoleStr != nameof(UserRole.Manager)))
        {
            return Result.Failure("Unauthorized: Only Admins, Finance, or Managers can approve/reject expenses.");
        }

        var expense = await _context.Expenses
            .FirstOrDefaultAsync(e => e.Id == request.Id, cancellationToken);

        if (expense == null)
        {
            return Result.Failure("Expense not found.");
        }

        expense.Status = request.Status;
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
