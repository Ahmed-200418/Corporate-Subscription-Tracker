using System.Threading;
using System.Threading.Tasks;
using CorporateTracker.Application.Common.Interfaces;
using CorporateTracker.Application.Common.Models;
using CorporateTracker.Application.Common.Security;
using CorporateTracker.Application.DTOs;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CorporateTracker.Application.Features.Auth.Commands.AuthenticateUser;

public record AuthenticateUserCommand(string Email, string Password) : IRequest<Result<UserDto>>;

public class AuthenticateUserCommandValidator : AbstractValidator<AuthenticateUserCommand>
{
    public AuthenticateUserCommandValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("A valid email address is required.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required.")
            .MinimumLength(6).WithMessage("Password must be at least 6 characters.");
    }
}

public class AuthenticateUserCommandHandler : IRequestHandler<AuthenticateUserCommand, Result<UserDto>>
{
    private readonly IApplicationDbContext _context;

    public AuthenticateUserCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<UserDto>> Handle(AuthenticateUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _context.Users
            .Include(u => u.Department)
            .FirstOrDefaultAsync(u => u.Email == request.Email, cancellationToken);

        if (user == null || !PasswordHasher.VerifyPassword(request.Password, user.PasswordHash))
        {
            return Result<UserDto>.Failure("Invalid email or password.");
        }

        var dto = new UserDto
        {
            Id = user.Id,
            Email = user.Email,
            FullName = user.FullName,
            Role = user.Role,
            DepartmentId = user.DepartmentId,
            DepartmentName = user.Department?.Name
        };

        return Result<UserDto>.Success(dto);
    }
}
