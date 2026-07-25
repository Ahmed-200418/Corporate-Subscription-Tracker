using System;

namespace CorporateTracker.Application.DTOs;

public class NotificationDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string Type { get; set; } = "info"; // info, success, warning, danger
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }
}
