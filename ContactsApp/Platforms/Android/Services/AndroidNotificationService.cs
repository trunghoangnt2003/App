using Android.App;
using Android.Content;
using Android.OS;
using AndroidX.Core.App;
using ContactsApp.Platforms.Android.Receivers;
using ContactsApp.Services;
using Microsoft.Extensions.Logging;

namespace ContactsApp.Platforms.Android.Services;

public class AndroidNotificationService : INotificationService
{
    private const string ChannelId = "contact_reminder_channel";
    private const string ChannelName = "Contact Reminders";
    private const string ChannelDescription = "Notifications for contact reminders";
    
    private readonly ILogger<AndroidNotificationService>? _logger;
    private readonly Context _context;
    private readonly NotificationManager? _notificationManager;
    private readonly AlarmManager? _alarmManager;

    public AndroidNotificationService(ILogger<AndroidNotificationService>? logger = null)
    {
        _logger = logger;
        _context = Microsoft.Maui.ApplicationModel.Platform.AppContext;
        _notificationManager = _context.GetSystemService(Context.NotificationService) as NotificationManager;
        _alarmManager = _context.GetSystemService(Context.AlarmService) as AlarmManager;
        
        CreateNotificationChannel();
    }

    private void CreateNotificationChannel()
    {
        if (Build.VERSION.SdkInt >= BuildVersionCodes.O && _notificationManager != null)
        {
            var channel = new NotificationChannel(ChannelId, ChannelName, NotificationImportance.High)
            {
                Description = ChannelDescription,
                LightColor = global::Android.Graphics.Color.Purple,
                LockscreenVisibility = NotificationVisibility.Public
            };
            
            channel.EnableVibration(true);
            channel.SetVibrationPattern(new long[] { 0, 500, 200, 500 });
            channel.EnableLights(true);
            
            _notificationManager.CreateNotificationChannel(channel);
            _logger?.LogInformation("Notification channel created: {ChannelId}", ChannelId);
        }
    }

    public Task<bool> RequestPermissionAsync()
    {
        try
        {
            // Android 13+ (API 33+) requires POST_NOTIFICATIONS permission
            if (Build.VERSION.SdkInt >= BuildVersionCodes.Tiramisu)
            {
                var activity = Microsoft.Maui.ApplicationModel.Platform.CurrentActivity;
                if (activity == null)
                {
                    _logger?.LogWarning("Current activity is null");
                    return Task.FromResult(false);
                }

                // Check if permission is already granted
                if (activity.CheckSelfPermission(global::Android.Manifest.Permission.PostNotifications) 
                    == global::Android.Content.PM.Permission.Granted)
                {
                    _logger?.LogInformation("Notification permission already granted");
                    return Task.FromResult(true);
                }

                // Request permission
                activity.RequestPermissions(
                    new[] { global::Android.Manifest.Permission.PostNotifications }, 
                    1001);
                
                // For simplicity, return true. In production, handle the result in OnRequestPermissionsResult
                return Task.FromResult(true);
            }

            // For Android 12 and below, notifications are enabled by default
            _logger?.LogInformation("Notification permission granted (API < 33)");
            return Task.FromResult(true);
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error requesting notification permission");
            return Task.FromResult(false);
        }
    }

    public Task ScheduleNotificationAsync(int notificationId, string title, string message, DateTime notifyTime)
    {
        try
        {
            _logger?.LogInformation("Scheduling notification: ID={Id}, Time={Time}", notificationId, notifyTime);

            // Create intent for the notification
            var intent = new Intent(_context, typeof(NotificationReceiver));
            intent.PutExtra("notificationId", notificationId);
            intent.PutExtra("title", title);
            intent.PutExtra("message", message);
            intent.SetAction($"NOTIFICATION_{notificationId}"); // Unique action for each notification

            // Create PendingIntent
            var pendingIntent = PendingIntent.GetBroadcast(
                _context,
                notificationId,
                intent,
                PendingIntentFlags.UpdateCurrent | PendingIntentFlags.Immutable);

            // Calculate trigger time
            var triggerTime = new DateTimeOffset(notifyTime).ToUnixTimeMilliseconds();

            // Schedule alarm
            if (_alarmManager != null)
            {
                if (Build.VERSION.SdkInt >= BuildVersionCodes.S)
                {
                    // Android 12+ (API 31+) - Check if exact alarms are allowed
                    if (_alarmManager.CanScheduleExactAlarms())
                    {
                        _alarmManager.SetExactAndAllowWhileIdle(AlarmType.RtcWakeup, triggerTime, pendingIntent);
                        _logger?.LogInformation("Exact alarm scheduled for notification {Id}", notificationId);
                    }
                    else
                    {
                        _alarmManager.SetAndAllowWhileIdle(AlarmType.RtcWakeup, triggerTime, pendingIntent);
                        _logger?.LogWarning("Exact alarm permission not granted, using inexact alarm");
                    }
                }
                else
                {
                    _alarmManager.SetExactAndAllowWhileIdle(AlarmType.RtcWakeup, triggerTime, pendingIntent);
                    _logger?.LogInformation("Alarm scheduled for notification {Id}", notificationId);
                }
            }

            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error scheduling notification");
            throw;
        }
    }

    public Task CancelNotificationAsync(int notificationId)
    {
        try
        {
            _logger?.LogInformation("Cancelling notification: ID={Id}", notificationId);

            // Cancel the scheduled alarm
            var intent = new Intent(_context, typeof(NotificationReceiver));
            intent.SetAction($"NOTIFICATION_{notificationId}");
            
            var pendingIntent = PendingIntent.GetBroadcast(
                _context,
                notificationId,
                intent,
                PendingIntentFlags.UpdateCurrent | PendingIntentFlags.Immutable);

            _alarmManager?.Cancel(pendingIntent);

            // Cancel the notification if it's already showing
            _notificationManager?.Cancel(notificationId);

            _logger?.LogInformation("Notification cancelled: ID={Id}", notificationId);
            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error cancelling notification");
            return Task.CompletedTask;
        }
    }

    public Task CancelAllNotificationsAsync()
    {
        try
        {
            _logger?.LogInformation("Cancelling all notifications");
            _notificationManager?.CancelAll();
            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error cancelling all notifications");
            return Task.CompletedTask;
        }
    }

    internal static void ShowNotification(Context context, int notificationId, string title, string message)
    {
        try
        {
            var notificationManager = context.GetSystemService(Context.NotificationService) as NotificationManager;
            if (notificationManager == null) return;

            // Create intent to open app when notification is tapped
            var intent = context.PackageManager?.GetLaunchIntentForPackage(context.PackageName!);
            if (intent != null)
            {
                intent.SetFlags(ActivityFlags.NewTask | ActivityFlags.ClearTask);
                intent.PutExtra("notificationId", notificationId);
            }

            var pendingIntent = PendingIntent.GetActivity(
                context,
                notificationId,
                intent,
                PendingIntentFlags.UpdateCurrent | PendingIntentFlags.Immutable);

            var builder = new NotificationCompat.Builder(context, ChannelId)
                .SetSmallIcon(global::Android.Resource.Drawable.IcDialogInfo) // Use built-in Android icon
                .SetContentTitle(title)
                .SetContentText(message)
                .SetPriority(NotificationCompat.PriorityHigh)
                .SetCategory(NotificationCompat.CategoryReminder)
                .SetAutoCancel(true)
                .SetContentIntent(pendingIntent)
                .SetVibrate(new long[] { 0, 500, 200, 500 })
                .SetDefaults(NotificationCompat.DefaultAll);

            // Show notification
            notificationManager.Notify(notificationId, builder.Build());
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error showing notification: {ex.Message}");
        }
    }
}
