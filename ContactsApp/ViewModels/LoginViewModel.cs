using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ContactsApp.Services;
using Microsoft.Extensions.Logging;

namespace ContactsApp.ViewModels;

public partial class LoginViewModel : BaseViewModel
{
    private readonly IAuthService _authService;
    private readonly ILogger<LoginViewModel>? _logger;

    [ObservableProperty]
    private string email = string.Empty;

    [ObservableProperty]
    private string password = string.Empty;

    [ObservableProperty]
    private bool isSigningIn = false;

    public LoginViewModel(IAuthService authService, ILogger<LoginViewModel>? logger = null)
    {
        _authService = authService ?? throw new ArgumentNullException(nameof(authService));
        _logger = logger;
    }

    [RelayCommand]
    private async Task SignInAsync()
    {
        if (string.IsNullOrWhiteSpace(Email))
        {
            await Shell.Current.DisplayAlertAsync("Validation Error", "Please enter your email", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(Password))
        {
            await Shell.Current.DisplayAlertAsync("Validation Error", "Please enter your password", "OK");
            return;
        }

        if (!IsValidEmail(Email))
        {
            await Shell.Current.DisplayAlertAsync("Validation Error", "Please enter a valid email address", "OK");
            return;
        }

        if (Password.Length < 6)
        {
            await Shell.Current.DisplayAlertAsync("Validation Error", "Password must be at least 6 characters", "OK");
            return;
        }

        try
        {
            IsSigningIn = true;
            ClearError();

            _logger?.LogInformation("Attempting sign in for: {Email}", Email);

            var success = await _authService.SignInWithEmailPasswordAsync(Email.Trim(), Password);

            if (success)
            {
                _logger?.LogInformation("Sign in successful");
                // Navigate back
                await Shell.Current.GoToAsync("///profilepage");
            }
            else
            {
                await Shell.Current.DisplayAlertAsync(
                    "Sign In Failed", 
                    "Invalid email or password. Please check your credentials and try again.", 
                    "OK");
            }
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error during sign in");

            // Parse Firebase error and show friendly message
            var errorMessage = ParseFirebaseError(ex.Message);
            await Shell.Current.DisplayAlertAsync("Error", errorMessage, "OK");
        }
        finally
        {
            IsSigningIn = false;
        }
    }

    [RelayCommand]
    private async Task CancelAsync()
    {
        await Shell.Current.GoToAsync("..");
    }

    [RelayCommand]
    private async Task GoToRegisterAsync()
    {
        await Shell.Current.GoToAsync("registerpage");
    }

    private bool IsValidEmail(string email)
    {
        try
        {
            var addr = new System.Net.Mail.MailAddress(email);
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }

    private string ParseFirebaseError(string errorMessage)
    {
        // Handle common Firebase Authentication errors
        if (errorMessage.Contains("INVALID_LOGIN_CREDENTIALS") || 
            errorMessage.Contains("INVALID_PASSWORD") ||
            errorMessage.Contains("EMAIL_NOT_FOUND"))
        {
            return "? Invalid email or password. Please try again.";
        }

        if (errorMessage.Contains("USER_DISABLED"))
        {
            return "? This account has been disabled.";
        }

        if (errorMessage.Contains("TOO_MANY_ATTEMPTS_TRY_LATER"))
        {
            return "? Too many failed login attempts. Please try again later.";
        }

        if (errorMessage.Contains("NETWORK_REQUEST_FAILED"))
        {
            return "? Network error. Please check your internet connection.";
        }

        // Unknown error
        return $"? Sign in failed: {errorMessage}";
    }
}
