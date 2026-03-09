using ContactsApp.Models;

namespace ContactsApp.Services;

public interface IReminderService
{
    List<ReminderModel> GetAllReminders();
    List<ReminderModel> GetRemindersByContactId(string contactId);
    ReminderModel? GetReminderById(string id);
    (bool Success, string Message, ReminderModel? Reminder) CreateReminder(ReminderModel model);
    (bool Success, string Message) UpdateReminder(string id, ReminderModel model);
    (bool Success, string Message) DeleteReminder(string id);
    Task CheckAndSendPendingNotificationsAsync();
}
