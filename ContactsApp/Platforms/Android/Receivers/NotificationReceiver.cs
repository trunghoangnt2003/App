using Android.App;
using Android.Content;
using ContactsApp.Platforms.Android.Services;

namespace ContactsApp.Platforms.Android.Receivers;

[BroadcastReceiver(Enabled = true, Exported = true)]
public class NotificationReceiver : BroadcastReceiver
{
    public override void OnReceive(Context? context, Intent? intent)
    {
        if (context == null || intent == null) return;

        try
        {
            var notificationId = intent.GetIntExtra("notificationId", 0);
            var title = intent.GetStringExtra("title") ?? "Reminder";
            var message = intent.GetStringExtra("message") ?? "";

            System.Diagnostics.Debug.WriteLine($"NotificationReceiver triggered: ID={notificationId}, Title={title}");

            // Show the notification
            AndroidNotificationService.ShowNotification(context, notificationId, title, message);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error in NotificationReceiver: {ex.Message}");
        }
    }
}
