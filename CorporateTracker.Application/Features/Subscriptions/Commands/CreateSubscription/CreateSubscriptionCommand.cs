using System;
using System.Threading;
using System.Threading.Tasks;
using CorporateTracker.Application.Common.Interfaces;
using CorporateTracker.Application.Common.Models;
using CorporateTracker.Domain.Entities;
using CorporateTracker.Domain.Enums;
using FluentValidation;
using MediatR;

namespace CorporateTracker.Application.Features.Subscriptions.Commands.CreateSubscription;

public record CreateSubscriptionCommand : IRequest<Result<Guid>>
{
    public string Name { get; init; } = string.Empty;
    public Guid VendorId { get; init; }
    public Guid DepartmentId { get; init; }
    public decimal Cost { get; init; }
    public string Currency { get; init; } = "USD";
    public BillingCycle BillingCycle { get; init; }
    public DateTime RenewalDate { get; init; }
    public bool AutoRenew { get; init; }
    public SubscriptionStatus Status { get; init; } = SubscriptionStatus.Active;
    public int SeatsCount { get; init; }
}

public class CreateSubscriptionCommandValidator : AbstractValidator<CreateSubscriptionCommand>
{
    public CreateSubscriptionCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().WithMessage("Subscription name is required.");
        RuleFor(x => x.VendorId).NotEmpty().WithMessage("Vendor is required.");
        RuleFor(x => x.DepartmentId).NotEmpty().WithMessage("Department is required.");
        RuleFor(x => x.Cost).GreaterThanOrEqualTo(0).WithMessage("Cost must be positive.");
        RuleFor(x => x.SeatsCount).GreaterThanOrEqualTo(0).WithMessage("Seats count must be non-negative.");
        RuleFor(x => x.RenewalDate).NotEmpty().WithMessage("Renewal date is required.");
    }
}

public class CreateSubscriptionCommandHandler : IRequestHandler<CreateSubscriptionCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;

    public CreateSubscriptionCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<Guid>> Handle(CreateSubscriptionCommand request, CancellationToken cancellationToken)
    {
        var subscription = new Subscription
        {
            Name = request.Name,
            VendorId = request.VendorId,
            DepartmentId = request.DepartmentId,
            Cost = request.Cost,
            Currency = request.Currency,
            BillingCycle = request.BillingCycle,
            RenewalDate = request.RenewalDate,
            AutoRenew = request.AutoRenew,
            Status = request.Status,
            SeatsCount = request.SeatsCount
        };

        _context.Subscriptions.Add(subscription);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(subscription.Id);
    }
}
