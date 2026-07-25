using System;
using CorporateTracker.Domain.Enums;

namespace CorporateTracker.Application.DTOs;

public class UserDto
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public Guid? DepartmentId { get; set; }
    public string? DepartmentName { get; set; }
}
