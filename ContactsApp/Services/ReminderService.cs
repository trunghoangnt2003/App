using ContactsApp.Models;
using ContactsApp.Repositories;
using Microsoft.Extensions.Logging;

namespace ContactsApp.Services;

public class ReminderService : IReminderService
{
    private readonly IReminderRepository _reminderRepository;
    private readonly INotificationService _notificationService;
    private readonly ILogger<ReminderService>? _logger;

    public ReminderService(
        IReminderRepository reminderRepository,
        INotificationService notificationService,
        ILogger<ReminderService>? logger = null)
    {
        _reminderRepository = reminderRepository ?? throw new ArgumentNullException(nameof(reminderRepository));
        _notificationService = notificationService ?? throw new ArgumentNullException(nameof(notificationService));
        _logger = logger;
    }

    public List<ReminderModel> GetAllReminders()
    {
        try
        {
            return _reminderRepository.GetAllReminders();
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error getting all reminders");
            return new List<ReminderModel>();
        }
    }

    public List<ReminderModel> GetRemindersByContactId(string contactId)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(contactId))
            {
                _logger?.LogWarning("Contact ID is null or empty");
                return new List<ReminderModel>();
            }

            return _reminderRepository.GetRemindersByContactId(contactId);
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error getting reminders for contact: {ContactId}", contactId);
            return new List<ReminderModel>();
        }
    }

    public ReminderModel? GetReminderById(string id)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                _logger?.LogWarning("Reminder ID is null or empty");
                return null;
            }

            return _reminderRepository.GetById(id);
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error getting reminder by ID: {Id}", id);
            return null;
        }
    }

    public (bool Success, string Message, ReminderModel? Reminder) CreateReminder(ReminderModel model)
    {
        try
        {
            // Validate
            if (string.IsNullOrWhiteSpace(model.ContactId))
                return (false, "Contact ID is required", null);

            if (string.IsNullOrWhiteSpace(model.Title))
                return (false, "Title is required", null);

            if (model.ReminderDate <= DateTimeOffset.Now)
                return (false, "Reminder date must be in the future", null);

            // Create reminder
            var reminder = _reminderRepository.Create(model);

            // Schedule notification
            _ = Task.Run(async () =>
            {
                try
                {
                    var notificationId = Math.Abs(reminder.Id.GetHashCode());
                    var message = string.IsNullOrWhiteSpace(reminder.Description)
                        ? $"Reminder for {reminder.ContactName}"
                        : reminder.Description;

                    await _notificationService.ScheduleNotificationAsync(
                        notificationId,
                        reminder.Title,
                        message,
                        reminder.ReminderDate.DateTime);

                    _logger?.LogInformation("Notification scheduled for reminder: {Id}", reminder.Id);
                }
                catch (Exception ex)
                {
                    _logger?.LogError(ex, "Error scheduling notification for reminder: {Id}", reminder.Id);
                }
            });

            return (true, "Reminder created successfully", reminder);
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error creating reminder");
            return (false, $"Error creating reminder: {ex.Message}", null);
        }
    }

    public (bool Success, string Message) UpdateReminder(string id, ReminderModel model)
    {
        try
        {
            // Validate
            if (string.IsNullOrWhiteSpace(id))
                return (false, "Reminder ID is required");

            if (string.IsNullOrWhiteSpace(model.Title))
                return (false, "Title is required");

            if (model.ReminderDate <= DateTimeOffset.Now)
                return (false, "Reminder date must be in the future");

            // Update reminder
            var reminder = _reminderRepository.Update(id, model);

            // Reschedule notification
            _ = Task.Run(async () =>
            {
                try
                {
                    var notificationId = Math.Abs(id.GetHashCode());
                    
                    // Cancel old notification
                    await _notificationService.CancelNotificationAsync(notificationId);

                    // Schedule new notification
                    var message = string.IsNullOrWhiteSpace(reminder.Description)
                        ? $"Reminder for {reminder.ContactName}"
                        : reminder.Description;

                    await _notificationService.ScheduleNotificationAsync(
                        notificationId,
                        reminder.Title,
                        message,
                        reminder.ReminderDate.DateTime);

                    _logger?.LogInformation("Notification rescheduled for reminder: {Id}", id);
                }
                catch (Exception ex)
                {
                    _logger?.LogError(ex, "Error rescheduling notification for reminder: {Id}", id);
                }
            });

            return (true, "Reminder updated successfully");
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error updating reminder: {Id}", id);
            return (false, $"Error updating reminder: {ex.Message}");
        }
    }

    public (bool Success, string Message) DeleteReminder(string id)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(id))
                return (false, "Reminder ID is required");

            // Cancel notification
            _ = Task.Run(async () =>
            {
                try
                {
                    var notificationId = Math.Abs(id.GetHashCode());
                    await _notificationService.CancelNotificationAsync(notificationId);
                    _logger?.LogInformation("Notification cancelled for reminder: {Id}", id);
                }
                catch (Exception ex)
                {
                    _logger?.LogError(ex, "Error cancelling notification for reminder: {Id}", id);
                }
            });

            // Delete reminder
            var success = _reminderRepository.Delete(id);

            if (success)
                return (true, "Reminder deleted successfully");
            else
                return (false, "Reminder not found");
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error deleting reminder: {Id}", id);
            return (false, $"Error deleting reminder: {ex.Message}");
        }
    }

    public async Task CheckAndSendPendingNotificationsAsync()
    {
        try
        {
            var pendingReminders = _reminderRepository.GetPendingReminders();

            foreach (var reminder in pendingReminders)
            {
                var notificationId = Math.Abs(reminder.Id.GetHashCode());
                var message = string.IsNullOrWhiteSpace(reminder.Description)
                    ? $"Reminder for {reminder.ContactName}"
                    : reminder.Description;

                await _notificationService.ScheduleNotificationAsync(
                    notificationId,
                    reminder.Title,
                    message,
                    DateTime.Now.AddSeconds(5)); // Show in 5 seconds

                _logger?.LogInformation("Pending notification scheduled for reminder: {Id}", reminder.Id);
            }
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error checking pending notifications");
        }
    }
}
