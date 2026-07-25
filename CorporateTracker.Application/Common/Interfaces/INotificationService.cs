using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CorporateTracker.Application.DTOs;

namespace CorporateTracker.Application.Common.Interfaces;

public interface INotificationService
{
    Task<List<NotificationDto>> GetNotificationsAsync(string email);
    Task AddNotificationAsync(string email, string title, string message, string type);
    Task MarkAsReadAsync(Guid notificationId);
    Task MarkAllAsReadAsync(string email);
    event Action OnNotificationsChanged;
}
