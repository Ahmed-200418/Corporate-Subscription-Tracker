using System;
using System.Threading;
using System.Threading.Tasks;
using CorporateTracker.Application.Common.Interfaces;
using CorporateTracker.Application.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CorporateTracker.Application.Features.Auth.Commands.DeleteUser;

public record DeleteUserCommand(Guid Id) : IRequest<Result<bool>>;

public class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand, Result<bool>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public DeleteUserCommandHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<bool>> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == request.Id, cancellationToken);
        if (user == null)
        {
            return Result<bool>.Failure("User not found.");
        }

        // Prevent self-deletion
        var currentUserIdStr = _currentUserService.UserId;
        var currentUserEmail = _currentUserService.UserEmail;

        if (Guid.TryParse(currentUserIdStr, out var currentUserId) && currentUserId == request.Id)
        {
            return Result<bool>.Failure("You cannot delete your own user account.");
        }

        if (string.Equals(user.Email, currentUserEmail, StringComparison.OrdinalIgnoreCase))
        {
            return Result<bool>.Failure("You cannot delete your own user account.");
        }

        _context.Users.Remove(user);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<bool>.Success(true);
    }
}
