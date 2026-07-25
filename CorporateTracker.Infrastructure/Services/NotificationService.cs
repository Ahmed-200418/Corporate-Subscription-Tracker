using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CorporateTracker.Application.Common.Interfaces;
using CorporateTracker.Application.DTOs;

namespace CorporateTracker.Infrastructure.Services;

public class NotificationService : INotificationService
{
    private static readonly ConcurrentDictionary<string, List<NotificationDto>> _notifications = new();
    public event Action? OnNotificationsChanged;

    public Task<List<NotificationDto>> GetNotificationsAsync(string email)
    {
        if (string.IsNullOrWhiteSpace(email)) return Task.FromResult(new List<NotificationDto>());
        
        var list = _notifications.GetOrAdd(email, _ => SeedDefaultNotifications(email));
        return Task.FromResult(list.OrderByDescending(n => n.CreatedAt).ToList());
    }

    public Task AddNotificationAsync(string email, string title, string message, string type)
    {
        if (string.IsNullOrWhiteSpace(email)) return Task.CompletedTask;

        var list = _notifications.GetOrAdd(email, _ => new List<NotificationDto>());
        lock (list)
        {
            list.Add(new NotificationDto
            {
                Id = Guid.NewGuid(),
                Title = title,
                Message = message,
                Type = type,
                IsRead = false,
                CreatedAt = DateTime.Now
            });
        }

        OnNotificationsChanged?.Invoke();
        return Task.CompletedTask;
    }

    public Task MarkAsReadAsync(Guid notificationId)
    {
        foreach (var list in _notifications.Values)
        {
            lock (list)
            {
                var item = list.FirstOrDefault(n => n.Id == notificationId);
                if (item != null)
                {
                    item.IsRead = true;
                    break;
                }
            }
        }

        OnNotificationsChanged?.Invoke();
        return Task.CompletedTask;
    }

    public Task MarkAllAsReadAsync(string email)
    {
        if (string.IsNullOrWhiteSpace(email)) return Task.CompletedTask;

        if (_notifications.TryGetValue(email, out var list))
        {
            lock (list)
            {
                foreach (var item in list)
                {
                    item.IsRead = true;
                }
            }
        }

        OnNotificationsChanged?.Invoke();
        return Task.CompletedTask;
    }

    private List<NotificationDto> SeedDefaultNotifications(string email)
    {
        return new List<NotificationDto>
        {
            new NotificationDto
            {
                Id = Guid.NewGuid(),
                Title = "Welcome to CorpTracker!",
                Message = "Explore your new expenses dashboard, SaaS subscription metrics and manager approvals.",
                Type = "info",
                IsRead = false,
                CreatedAt = DateTime.Now.AddHours(-2)
            },
            new NotificationDto
            {
                Id = Guid.NewGuid(),
                Title = "Annual Budget Allocated",
                Message = "Your department's annual budget has been updated and is ready for tracking.",
                Type = "success",
                IsRead = false,
                CreatedAt = DateTime.Now.AddDays(-1)
            }
        };
    }
}
