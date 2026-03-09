using Foundation;
using UIKit;
using UserNotifications;

namespace ContactsApp;

[Register("AppDelegate")]
public class AppDelegate : MauiUIApplicationDelegate
{
    protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();

    public override bool FinishedLaunching(UIApplication application, NSDictionary launchOptions)
    {
        // Set notification delegate
        UNUserNotificationCenter.Current.Delegate = new NotificationDelegate();

        return base.FinishedLaunching(application, launchOptions);
    }
}

// Notification Delegate to handle notification events
public class NotificationDelegate : UNUserNotificationCenterDelegate
{
    // Called when notification arrives while app is in foreground
    public override void WillPresentNotification(
        UNUserNotificationCenter center, 
        UNNotification notification, 
        Action<UNNotificationPresentationOptions> completionHandler)
    {
        // Show notification banner even when app is in foreground
        completionHandler(
            UNNotificationPresentationOptions.Banner | 
            UNNotificationPresentationOptions.Sound |
            UNNotificationPresentationOptions.Badge);
    }

    // Called when user taps on notification
    public override void DidReceiveNotificationResponse(
        UNUserNotificationCenter center, 
        UNNotificationResponse response, 
        Action completionHandler)
    {
        var userInfo = response.Notification.Request.Content.UserInfo;

        if (userInfo.ContainsKey(new NSString("notificationId")))
        {
            var notificationId = userInfo["notificationId"]?.ToString();
            System.Diagnostics.Debug.WriteLine($"Notification tapped: ID={notificationId}");

            // You can navigate to specific page here using Shell navigation
            // Example: Shell.Current.GoToAsync($"///contactdetail?id={contactId}");
        }

        completionHandler();
    }
}
