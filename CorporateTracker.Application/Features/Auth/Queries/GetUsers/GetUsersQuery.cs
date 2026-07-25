using System.Collections.Generic;
using CorporateTracker.Application.DTOs;
using MediatR;
using CorporateTracker.Domain.Enums;

namespace CorporateTracker.Application.Features.Auth.Queries.GetUsers;

public class GetUsersQuery : IRequest<List<UserDto>>
{
    public UserRole? RoleFilter { get; init; }
    public string? SearchTerm { get; init; }
}
