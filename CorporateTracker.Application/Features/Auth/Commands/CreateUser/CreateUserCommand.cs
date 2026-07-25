using System;
using System.Threading;
using System.Threading.Tasks;
using CorporateTracker.Application.Common.Interfaces;
using CorporateTracker.Application.Common.Models;
using CorporateTracker.Application.Common.Security;
using CorporateTracker.Application.DTOs;
using CorporateTracker.Domain.Entities;
using CorporateTracker.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CorporateTracker.Application.Features.Auth.Commands.CreateUser;

public record CreateUserCommand(string Email, string Password, string FullName, UserRole Role, Guid? DepartmentId) : IRequest<Result<UserDto>>;

public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
{
    public CreateUserCommandValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("A valid email address is required.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required.")
            .MinimumLength(6).WithMessage("Password must be at least 6 characters.");

        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("Full Name is required.")
            .MaximumLength(100).WithMessage("Full Name must not exceed 100 characters.");

        RuleFor(x => x.Role)
            .IsInEnum().WithMessage("A valid role is required.");
    }
}

public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, Result<UserDto>>
{
    private readonly IApplicationDbContext _context;

    public CreateUserCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<UserDto>> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        var exists = await _context.Users.AnyAsync(u => u.Email == request.Email, cancellationToken);
        if (exists)
        {
            return Result<UserDto>.Failure("A user with this email address already exists.");
        }

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = request.Email,
            FullName = request.FullName,
            PasswordHash = PasswordHasher.HashPassword(request.Password),
            Role = request.Role,
            DepartmentId = request.DepartmentId
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync(cancellationToken);

        // Load department name if assigned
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
