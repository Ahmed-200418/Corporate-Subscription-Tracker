using System;
using System.Threading;
using System.Threading.Tasks;
using CorporateTracker.Application.Common.Interfaces;
using CorporateTracker.Application.Common.Models;
using CorporateTracker.Application.DTOs;
using CorporateTracker.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CorporateTracker.Application.Features.Auth.Commands.UpdateUser;

public record UpdateUserCommand(Guid Id, string Email, string FullName, UserRole Role, Guid? DepartmentId) : IRequest<Result<UserDto>>;

public class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
{
    public UpdateUserCommandValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("A valid email address is required.");

        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("Full Name is required.")
            .MaximumLength(100).WithMessage("Full Name must not exceed 100 characters.");

        RuleFor(x => x.Role)
            .IsInEnum().WithMessage("A valid role is required.");
    }
}

public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, Result<UserDto>>
{
    private readonly IApplicationDbContext _context;

    public UpdateUserCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<UserDto>> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == request.Id, cancellationToken);

        if (user == null)
        {
            return Result<UserDto>.Failure("User not found.");
        }

        // Check if email changed and is taken by another user
        if (!string.Equals(user.Email, request.Email, StringComparison.OrdinalIgnoreCase))
        {
            var exists = await _context.Users.AnyAsync(u => u.Email == request.Email && u.Id != request.Id, cancellationToken);
            if (exists)
            {
                return Result<UserDto>.Failure("A user with this email address already exists.");
            }
        }

        user.Email = request.Email;
        user.FullName = request.FullName;
        user.Role = request.Role;
        user.DepartmentId = request.DepartmentId;

        await _context.SaveChangesAsync(cancellationToken);

        string? deptName = null;
        if (user.DepartmentId.HasValue)
        {
            var dept = await _context.Departments.FindAsync(new object[] { user.DepartmentId.Value }, cancellationToken);
            deptName = dept?.Name;
        }

        var dto = new UserDto
        {
            Id = user.Id,
            Email = user.Email,
            FullName = user.FullName,
            Role = user.Role,
            DepartmentId = user.DepartmentId,
            DepartmentName = deptName
        };

        return Result<UserDto>.Success(dto);
    }
}
