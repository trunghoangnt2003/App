namespace ContactsApp.Services;

public interface INotificationService
{
    Task<bool> RequestPermissionAsync();
    Task ScheduleNotificationAsync(int notificationId, string title, string message, DateTime notifyTime);
    Task CancelNotificationAsync(int notificationId);
    Task CancelAllNotificationsAsync();
}
