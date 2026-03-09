using ContactsApp.Services;
using Foundation;
using Microsoft.Extensions.Logging;
using UserNotifications;

namespace ContactsApp.Platforms.iOS.Services;

public class iOSNotificationService : INotificationService
{
    private readonly ILogger<iOSNotificationService>? _logger;
    private readonly UNUserNotificationCenter _notificationCenter;

    public iOSNotificationService(ILogger<iOSNotificationService>? logger = null)
    {
        _logger = logger;
        _notificationCenter = UNUserNotificationCenter.Current;
    }

    public async Task<bool> RequestPermissionAsync()
    {
        try
        {
            _logger?.LogInformation("Requesting notification permission on iOS");

            var (granted, error) = await _notificationCenter.RequestAuthorizationAsync(
                UNAuthorizationOptions.Alert | 
                UNAuthorizationOptions.Badge | 
                UNAuthorizationOptions.Sound);

            if (error != null)
            {
                _logger?.LogError("Error requesting notification permission: {Error}", error.LocalizedDescription);
                return false;
            }

            _logger?.LogInformation("Notification permission: {Result}", granted);
            return granted;
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error requesting notification permission");
            return false;
        }
    }

    public async Task ScheduleNotificationAsync(int notificationId, string title, string message, DateTime notifyTime)
    {
        try
        {
            _logger?.LogInformation("Scheduling notification: ID={Id}, Time={Time}", notificationId, notifyTime);

            var hasPermission = await RequestPermissionAsync();
            if (!hasPermission)
            {
                _logger?.LogWarning("No notification permission, cannot schedule notification");
                return;
            }

            // Create notification content
            var content = new UNMutableNotificationContent
            {
                Title = title,
                Body = message,
                Sound = UNNotificationSound.Default,
                Badge = 1,
                CategoryIdentifier = "REMINDER_CATEGORY"
            };

            // Add user info for handling tap
            content.UserInfo = NSDictionary.FromObjectsAndKeys(
                new object[] { notificationId },
                new object[] { new NSString("notificationId") }
            );

            // Create trigger
            var dateComponents = GetDateComponents(notifyTime);
            var trigger = UNCalendarNotificationTrigger.CreateTrigger(dateComponents, false);

            // Create request
            var request = UNNotificationRequest.FromIdentifier(
                notificationId.ToString(),
                content,
                trigger);

            // Schedule notification
            await _notificationCenter.AddNotificationRequestAsync(request);

            _logger?.LogInformation("Notification scheduled successfully: ID={Id}", notificationId);
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error scheduling notification");
            throw;
        }
    }

    public async Task CancelNotificationAsync(int notificationId)
    {
        try
        {
            _logger?.LogInformation("Cancelling notification: ID={Id}", notificationId);

            var identifiers = new[] { notificationId.ToString() };
            
            // Remove pending notification
            _notificationCenter.RemovePendingNotificationRequests(identifiers);
            
            // Remove delivered notification
            _notificationCenter.RemoveDeliveredNotifications(identifiers);

            _logger?.LogInformation("Notification cancelled: ID={Id}", notificationId);
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error cancelling notification");
        }
    }

    public async Task CancelAllNotificationsAsync()
    {
        try
        {
            _logger?.LogInformation("Cancelling all notifications");
            
            _notificationCenter.RemoveAllPendingNotificationRequests();
            _notificationCenter.RemoveAllDeliveredNotifications();

            _logger?.LogInformation("All notifications cancelled");
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error cancelling all notifications");
        }
    }

    private static NSDateComponents GetDateComponents(DateTime dateTime)
    {
        return new NSDateComponents
        {
            Year = dateTime.Year,
            Month = dateTime.Month,
            Day = dateTime.Day,
            Hour = dateTime.Hour,
            Minute = dateTime.Minute,
            Second = dateTime.Second
        };
    }
}
