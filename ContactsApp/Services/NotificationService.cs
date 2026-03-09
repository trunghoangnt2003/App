using Microsoft.Extensions.Logging;

namespace ContactsApp.Services;

/// <summary>
/// Fallback notification service for platforms other than Android/iOS
/// (Windows, MacCatalyst, etc.)
/// This is only used if no platform-specific implementation is available
/// </summary>
public class NotificationService : INotificationService
{
    private readonly ILogger<NotificationService>? _logger;

    public NotificationService(ILogger<NotificationService>? logger = null)
    {
        _logger = logger;
        _logger?.LogWarning("Using fallback NotificationService - notifications not fully supported on this platform");
    }

    public Task<bool> RequestPermissionAsync()
    {
        _logger?.LogWarning("Notification service not implemented for this platform");
        return Task.FromResult(false);
    }

    public Task ScheduleNotificationAsync(int notificationId, string title, string message, DateTime notifyTime)
    {
        _logger?.LogWarning("ScheduleNotificationAsync not implemented for this platform. Notification: {Title}", title);
        return Task.CompletedTask;
    }

    public Task CancelNotificationAsync(int notificationId)
    {
        _logger?.LogWarning("CancelNotificationAsync not implemented for this platform. ID: {Id}", notificationId);
        return Task.CompletedTask;
    }

    public Task CancelAllNotificationsAsync()
    {
        _logger?.LogWarning("CancelAllNotificationsAsync not implemented for this platform");
        return Task.CompletedTask;
    }
}
