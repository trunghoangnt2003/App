using CommunityToolkit.Mvvm.Input;
using ContactsApp.Views;
using ContactsApp.Services;
using ContactsApp.Helpers;
using Microsoft.Extensions.Logging;

namespace ContactsApp.ViewModels;

public partial class UtilitiesViewModel : BaseViewModel
{
    private readonly IAuthService _authService;
    private readonly ILogger<UtilitiesViewModel>? _logger;

    public UtilitiesViewModel(IAuthService authService, ILogger<UtilitiesViewModel>? logger = null)
    {
        _authService = authService ?? throw new ArgumentNullException(nameof(authService));
        _logger = logger;
    }

    [RelayCommand]
    private async Task NavigateToRemindersAsync()
    {
        await Shell.Current.GoToAsync("reminderspage");
    }

    [RelayCommand]
    private async Task NavigateToWeatherAsync()
    {
        await Shell.Current.GoToAsync("weatherpage");
    }

    [RelayCommand]
    private async Task NavigateToNewsAsync()
    {
        await Shell.Current.GoToAsync("newspage");
    }

    [RelayCommand]
    private async Task NavigateToFlashCardAsync()
    {
        await Shell.Current.GoToAsync("flashcardpage");
    }

    [RelayCommand]
    private async Task NavigateToCryptoAsync()
    {
        await Shell.Current.GoToAsync("cryptopage");
    }

    [RelayCommand]
    private async Task NavigateToSudokuAsync()
    {
        await Shell.Current.GoToAsync("sudoku");
    }

    [RelayCommand]
    private async Task OpenChatAsync()
    {
        try
        {
            await NavigationHelper.NavigateToChatWithAuthCheckAsync(_authService);
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error opening chat");
            await Shell.Current.DisplayAlertAsync("Error", "Failed to open chat", "OK");
        }
    }
}
