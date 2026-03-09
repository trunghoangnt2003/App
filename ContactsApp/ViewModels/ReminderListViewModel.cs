using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ContactsApp.Models;
using ContactsApp.Services;
using Microsoft.Extensions.Logging;
using System.Collections.ObjectModel;

namespace ContactsApp.ViewModels;

public partial class ReminderListViewModel : BaseViewModel
{
    private readonly IReminderService _reminderService;
    private readonly ILogger<ReminderListViewModel>? _logger;

    [ObservableProperty]
    private ObservableCollection<ReminderModel> reminders = new();

    [ObservableProperty]
    private ObservableCollection<DateItem> dates = new();

    [ObservableProperty]
    private DateItem? selectedDate;

    [ObservableProperty]
    private string selectedDateDisplay = string.Empty;

    [ObservableProperty]
    private DateTime pickerDate = DateTime.Today;

    private List<ReminderModel> _allReminders = new();

    public event EventHandler? ScrollToSelectedDateRequested;

    public ReminderListViewModel(IReminderService reminderService, ILogger<ReminderListViewModel>? logger = null)
    {
        _reminderService = reminderService ?? throw new ArgumentNullException(nameof(reminderService));
        _logger = logger;
    }

    public override async Task InitializeAsync()
    {
        // Không await để trang hiển thị ngay lập tức
        _ = LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        await LoadRemindersAsync();
        GenerateDateList();

        // Select today by default
        var today = Dates.FirstOrDefault(d => d.Date.Date == DateTime.Today);
        if (today != null)
        {
            SelectedDate = today;
            SelectDate(today);
        }
    }

    private async Task LoadRemindersAsync()
    {
        try
        {
            IsLoading = true;
            ClearError();

            _logger?.LogInformation("Loading all reminders");
            _allReminders = _reminderService.GetAllReminders()
                .OrderBy(r => r.ReminderDate)
                .ToList();

            _logger?.LogInformation("Loaded {Count} reminders", _allReminders.Count);
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error loading reminders");
            ShowError("Error loading reminders");
        }
        finally
        {
            IsLoading = false;
        }
    }

    private void GenerateDateList()
    {
        Dates.Clear();

        // Generate dates: 15 days before and 15 days after today
        var startDate = DateTime.Today.AddDays(-15);
        for (int i = 0; i < 31; i++)  // 15 + 1 (today) + 15 = 31 days
        {
            var date = startDate.AddDays(i);
            var count = _allReminders.Count(r => r.ReminderDate.LocalDateTime.Date == date.Date);

            Dates.Add(new DateItem
            {
                Date = date,
                DayOfWeek = date.ToString("ddd"),
                Day = date.Day.ToString(),
                IsToday = date.Date == DateTime.Today,
                ReminderCount = count
            });
        }
    }

    [RelayCommand]
    private void SelectDate(DateItem dateItem)
    {
        if (dateItem == null)
            return;
        foreach (var date in Dates)
        {
            date.IsSelected = false;
        }
        dateItem.IsSelected = true;
        SelectedDate = dateItem;
        SelectedDateDisplay = dateItem.Date.ToString("MMMM dd, yyyy");
        PickerDate = dateItem.Date;
        var filteredReminders = _allReminders
            .Where(r => r.ReminderDate.LocalDateTime.Date == dateItem.Date.Date)
            .OrderBy(r => r.ReminderDate.LocalDateTime.TimeOfDay)
            .ToList();

        Reminders.Clear();
        foreach (var reminder in filteredReminders)
        {
            Reminders.Add(reminder);
        }

        // Notify the view to scroll to selected date
        ScrollToSelectedDateRequested?.Invoke(this, EventArgs.Empty);

        _logger?.LogInformation("Selected date: {Date}, Found {Count} reminders", 
            dateItem.Date.ToShortDateString(), filteredReminders.Count);
    }

    [RelayCommand]
    private async Task RefreshAsync()
    {
        await LoadRemindersAsync();
        GenerateDateList();

        if (SelectedDate != null)
        {
            SelectDate(SelectedDate);
        }
    }

    [RelayCommand]
    private async Task DeleteReminderAsync(ReminderModel reminder)
    {
        if (reminder == null)
            return;

        bool confirm = await Shell.Current.DisplayAlertAsync(
            "Confirm Delete",
            $"Are you sure you want to delete reminder '{reminder.Title}'?",
            "Delete",
            "Cancel");

        if (!confirm)
            return;

        try
        {
            IsBusy = true;
            ClearError();

            _logger?.LogInformation("Deleting reminder: {ReminderId}", reminder.Id);
            var (success, message) = _reminderService.DeleteReminder(reminder.Id);

            if (success)
            {
                _logger?.LogInformation("Reminder deleted successfully");
                await RefreshAsync();
            }
            else
            {
                await Shell.Current.DisplayAlertAsync("Error", message, "OK");
                ShowError(message);
            }
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error deleting reminder");
            await Shell.Current.DisplayAlertAsync("Error", "Error deleting reminder", "OK");
            ShowError("Error deleting reminder");
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task ViewReminderDetailAsync(ReminderModel reminder)
    {
        if (reminder == null)
            return;

        try
        {
            // Navigate to contact detail if needed
            await Shell.Current.DisplayAlertAsync(
                reminder.Title,
                $"Contact: {reminder.ContactName}\nPhone: {reminder.ContactPhone}\n\n{reminder.Description}\n\nScheduled for: {reminder.ReminderDateFormatted}",
                "OK");
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error viewing reminder detail");
        }
    }

    [RelayCommand]
    private void JumpToDate()
    {
        try
        {
            // Check if the selected date exists in the current date list
            var dateItem = Dates.FirstOrDefault(d => d.Date.Date == PickerDate.Date);

            if (dateItem != null)
            {
                // Date exists in the current range, select it
                SelectDate(dateItem);
            }
            else
            {
                // Date is outside the current range, regenerate the date list around the selected date
                Dates.Clear();

                var startDate = PickerDate.AddDays(-15);
                for (int i = 0; i < 31; i++)
                {
                    var date = startDate.AddDays(i);
                    var count = _allReminders.Count(r => r.ReminderDate.LocalDateTime.Date == date.Date);

                    Dates.Add(new DateItem
                    {
                        Date = date,
                        DayOfWeek = date.ToString("ddd"),
                        Day = date.Day.ToString(),
                        IsToday = date.Date == DateTime.Today,
                        ReminderCount = count
                    });
                }

                // Select the picked date
                dateItem = Dates.FirstOrDefault(d => d.Date.Date == PickerDate.Date);
                if (dateItem != null)
                {
                    SelectDate(dateItem);
                }
            }

            _logger?.LogInformation("Jumped to date: {Date}", PickerDate.ToShortDateString());
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error jumping to date");
        }
    }

    public override void Cleanup()
    {
        base.Cleanup();

        // Reset date picker to today
        PickerDate = DateTime.Today;

        // Clear selections
        foreach (var date in Dates)
        {
            date.IsSelected = false;
        }

        _logger?.LogInformation("ReminderListViewModel cleaned up");
    }
}

public class DateItem : ObservableObject
{
    public DateTime Date { get; set; }
    public string DayOfWeek { get; set; } = string.Empty;
    public string Day { get; set; } = string.Empty;
    public bool IsToday { get; set; }
    public int ReminderCount { get; set; }

    private bool _isSelected;
    public bool IsSelected
    {
        get => _isSelected;
        set => SetProperty(ref _isSelected, value);
    }
}
