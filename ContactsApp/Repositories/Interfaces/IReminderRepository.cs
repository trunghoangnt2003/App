using ContactsApp.Models;

namespace ContactsApp.Repositories;

public interface IReminderRepository
{
    List<ReminderModel> GetAllReminders();
    List<ReminderModel> GetRemindersByContactId(string contactId);
    ReminderModel? GetById(string id);
    ReminderModel Create(ReminderModel model);
    ReminderModel Update(string id, ReminderModel model);
    bool Delete(string id);
    List<ReminderModel> GetPendingReminders();
}
