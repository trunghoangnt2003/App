using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ContactsApp.Models;
using ContactsApp.Services;
using Microsoft.Extensions.Logging;

namespace ContactsApp.ViewModels;

[QueryProperty(nameof(ContactId), "contactId")]
[QueryProperty(nameof(ContactName), "contactName")]
[QueryProperty(nameof(ContactPhone), "contactPhone")]
public partial class ReminderEditViewModel : BaseViewModel
{
    private readonly IReminderService _reminderService;
    private readonly ILogger<ReminderEditViewModel>? _logger;

    [ObservableProperty]
    private string contactId = string.Empty;

    [ObservableProperty]
    private string contactName = string.Empty;

    [ObservableProperty]
    private string contactPhone = string.Empty;

    [ObservableProperty]
    private string title = string.Empty;

    [ObservableProperty]
    private string description = string.Empty;

    [ObservableProperty]
    private DateTime selectedDate = DateTime.Today.AddDays(1);

    [ObservableProperty]
    private TimeSpan selectedTime = new TimeSpan(9, 0, 0);

    [ObservableProperty]
    private string pageTitle = "Set Reminder";

    public DateTime MinimumDate => DateTime.Today;
    public DateTime MaximumDate => DateTime.Today.AddYears(5);

    public ReminderEditViewModel(IReminderService reminderService, ILogger<ReminderEditViewModel>? logger = null)
    {
        _reminderService = reminderService ?? throw new ArgumentNullException(nameof(reminderService));
        _logger = logger;
    }

    [RelayCommand]
    private async Task SaveReminderAsync()
    {
        if (IsBusy)
            return;

        try
        {
            IsBusy = true;
            ClearError();

            // Validate
            if (string.IsNullOrWhiteSpace(Title))
            {
                await Shell.Current.DisplayAlertAsync("Error", "Please enter a title", "OK");
                return;
            }

            // Combine date and time
            var reminderDateTime = SelectedDate.Add(SelectedTime);

            if (reminderDateTime <= DateTime.Now)
            {
                await Shell.Current.DisplayAlertAsync("Error", "Reminder time must be in the future", "OK");
                return;
            }

            // Create reminder model
            var reminderModel = new ReminderModel
            {
                ContactId = ContactId,
                ContactName = ContactName,
                ContactPhone = ContactPhone,
                Title = Title,
                Description = Description,
                ReminderDate = new DateTimeOffset(reminderDateTime)
            };

            // Save reminder
            var (success, message, reminder) = _reminderService.CreateReminder(reminderModel);

            if (success)
            {
                _logger?.LogInformation("Reminder created successfully");
                await Shell.Current.DisplayAlertAsync("Success", "Reminder scheduled successfully", "OK");
                await Shell.Current.GoToAsync("..");
            }
            else
            {
                await Shell.Current.DisplayAlertAsync("Error", message, "OK");
                ShowError(message);
            }
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error saving reminder");
            await Shell.Current.DisplayAlertAsync("Error", "An error occurred while scheduling the reminder", "OK");
            ShowError("Error saving reminder");
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task CancelAsync()
    {
        try
        {
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error cancelling");
        }
    }
}

