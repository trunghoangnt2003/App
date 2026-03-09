using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ContactsApp.Services;
using Microsoft.Extensions.Logging;

namespace ContactsApp.ViewModels;

public partial class RegisterViewModel : BaseViewModel
{
    private readonly IAuthService _authService;
    private readonly ILogger<RegisterViewModel>? _logger;

    [ObservableProperty]
    private string email = string.Empty;

    [ObservableProperty]
    private string password = string.Empty;

    [ObservableProperty]
    private string confirmPassword = string.Empty;

    [ObservableProperty]
    private bool isRegistering = false;

    public RegisterViewModel(IAuthService authService, ILogger<RegisterViewModel>? logger = null)
    {
        _authService = authService ?? throw new ArgumentNullException(nameof(authService));
        _logger = logger;
    }

    [RelayCommand]
    private async Task RegisterAsync()
    {
        if (string.IsNullOrWhiteSpace(Email))
        {
            await Shell.Current.DisplayAlertAsync("Validation Error", "Please enter your email", "OK");
            return;
        }

        if (!IsValidEmail(Email))
        {
            await Shell.Current.DisplayAlertAsync("Validation Error", "Please enter a valid email address", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(Password))
        {
            await Shell.Current.DisplayAlertAsync("Validation Error", "Please enter a password", "OK");
            return;
        }

        if (Password.Length < 6)
        {
            await Shell.Current.DisplayAlertAsync("Validation Error", "Password must be at least 6 characters", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(ConfirmPassword))
        {
            await Shell.Current.DisplayAlertAsync("Validation Error", "Please confirm your password", "OK");
            return;
        }

        if (Password != ConfirmPassword)
        {
            await Shell.Current.DisplayAlertAsync("Validation Error", "Passwords do not match", "OK");
            return;
        }

        try
        {
            IsRegistering = true;
            ClearError();

            _logger?.LogInformation("Attempting registration for: {Email}", Email);

            var success = await _authService.RegisterAsync(Email.Trim(), Password);

            if (success)
            {
                _logger?.LogInformation("Registration successful");

                // Show success message
                await Shell.Current.DisplayAlertAsync(
                    "Success!", 
                    $"Account {Email} has been created successfully!\nYou are now signed in.", 
                    "OK");

                // Navigate back to main page
                await Shell.Current.GoToAsync("../..");
            }
            else
            {
                await Shell.Current.DisplayAlertAsync(
                    "Registration Failed", 
                    "Unable to create account. Please try again.", 
                    "OK");
            }
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error during registration");

            // Parse Firebase error and show friendly message
            var errorMessage = ParseFirebaseError(ex.Message);
            await Shell.Current.DisplayAlertAsync("Error", errorMessage, "OK");
        }
        finally
        {
            IsRegistering = false;
        }
    }

    [RelayCommand]
    private async Task GoToLoginAsync()
    {
        await Shell.Current.GoToAsync("..");
    }

    [RelayCommand]
    private async Task CancelAsync()
    {
        await Shell.Current.GoToAsync("../..");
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
        if (errorMessage.Contains("EMAIL_EXISTS") || 
            errorMessage.Contains("EMAIL_ALREADY_IN_USE"))
        {
            return "❌ This email is already in use. Please use a different email or sign in.";
        }

        if (errorMessage.Contains("INVALID_EMAIL"))
        {
            return "❌ Invalid email address.";
        }

        if (errorMessage.Contains("WEAK_PASSWORD"))
        {
            return "❌ Password is too weak. Please use a stronger password.";
        }

        if (errorMessage.Contains("OPERATION_NOT_ALLOWED"))
        {
            return "❌ Email/password sign-up is not enabled in Firebase.";
        }

        if (errorMessage.Contains("NETWORK_REQUEST_FAILED"))
        {
            return "❌ Network error. Please check your internet connection.";
        }

        // Unknown error
        return $"❌ Registration failed: {errorMessage}";
    }
}
