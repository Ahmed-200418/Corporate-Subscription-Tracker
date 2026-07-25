using System;
using System.Threading;
using System.Threading.Tasks;
using CorporateTracker.Application.Common.Interfaces;
using CorporateTracker.Application.Common.Models;
using CorporateTracker.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CorporateTracker.Application.Features.Subscriptions.Commands.UpdateSubscription;

public record UpdateSubscriptionCommand : IRequest<Result>
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public Guid VendorId { get; init; }
    public Guid DepartmentId { get; init; }
    public decimal Cost { get; init; }
    public string Currency { get; init; } = "USD";
    public BillingCycle BillingCycle { get; init; }
    public DateTime RenewalDate { get; init; }
    public bool AutoRenew { get; init; }
    public SubscriptionStatus Status { get; init; }
    public int SeatsCount { get; init; }
}

public class UpdateSubscriptionCommandValidator : AbstractValidator<UpdateSubscriptionCommand>
{
    public UpdateSubscriptionCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty().WithMessage("Subscription ID is required.");
        RuleFor(x => x.Name).NotEmpty().WithMessage("Subscription name is required.");
        RuleFor(x => x.VendorId).NotEmpty().WithMessage("Vendor is required.");
        RuleFor(x => x.DepartmentId).NotEmpty().WithMessage("Department is required.");
        RuleFor(x => x.Cost).GreaterThanOrEqualTo(0).WithMessage("Cost must be positive.");
        RuleFor(x => x.SeatsCount).GreaterThanOrEqualTo(0).WithMessage("Seats count must be non-negative.");
        RuleFor(x => x.RenewalDate).NotEmpty().WithMessage("Renewal date is required.");
    }
}

public class UpdateSubscriptionCommandHandler : IRequestHandler<UpdateSubscriptionCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public UpdateSubscriptionCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result> Handle(UpdateSubscriptionCommand request, CancellationToken cancellationToken)
    {
        var subscription = await _context.Subscriptions
            .FirstOrDefaultAsync(s => s.Id == request.Id, cancellationToken);

        if (subscription == null)
        {
            return Result.Failure("Subscription not found.");
        }

        // Keep track of price changes for financial auditing (implied by NFRs)
        // If the cost changes, we could write to our audit logs explicitly or let our db interceptor log it.
        // Let's log it explicitly here or let the DB context save changes interceptor handle it. 
        // We will make sure the SaveChanges interceptor covers general modifications.

        subscription.Name = request.Name;
        subscription.VendorId = request.VendorId;
        subscription.DepartmentId = request.DepartmentId;
        subscription.Cost = request.Cost;
        subscription.Currency = request.Currency;
        subscription.BillingCycle = request.BillingCycle;
        subscription.RenewalDate = request.RenewalDate;
        subscription.AutoRenew = request.AutoRenew;
        subscription.Status = request.Status;
        subscription.SeatsCount = request.SeatsCount;

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
