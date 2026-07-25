using System;
using System.Threading;
using System.Threading.Tasks;
using CorporateTracker.Application.Common.Interfaces;
using CorporateTracker.Application.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CorporateTracker.Application.Features.Subscriptions.Commands.DeleteSubscription;

public record DeleteSubscriptionCommand(Guid Id) : IRequest<Result>;

public class DeleteSubscriptionCommandHandler : IRequestHandler<DeleteSubscriptionCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public DeleteSubscriptionCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result> Handle(DeleteSubscriptionCommand request, CancellationToken cancellationToken)
    {
        var subscription = await _context.Subscriptions
            .FirstOrDefaultAsync(s => s.Id == request.Id, cancellationToken);

        if (subscription == null)
        {
            return Result.Failure("Subscription not found.");
        }

        subscription.IsDeleted = true;
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
