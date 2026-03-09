using ContactsApp.Services;
using ContactsApp.Views;

namespace ContactsApp.Helpers;

public static class NavigationHelper
{
    public static async Task NavigateToChatWithAuthCheckAsync(IAuthService authService)
    {
        var isAuthenticated = await authService.IsAuthenticatedAsync();

        if (!isAuthenticated)
        {
            var result = await Shell.Current.DisplayAlertAsync(
                "Login Required",
                "You need to login to use AI Assistant. Would you like to login now?",
                "Login",
                "Cancel");

            if (result)
            {
                // Navigate to login page
                await Shell.Current.GoToAsync("loginpage");
            }
        }
        else
        {
            // Navigate to chat page
            await Shell.Current.GoToAsync("chatpage");
        }
    }
}
