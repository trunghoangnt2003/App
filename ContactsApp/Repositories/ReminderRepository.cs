using ContactsApp.Models;
using Microsoft.Extensions.Logging;
using MongoDB.Bson;
using Realms;

namespace ContactsApp.Repositories;

public class ReminderRepository : IReminderRepository
{
    private readonly IRealmDatabase _realmDatabase;
    private readonly ILogger<ReminderRepository>? _logger;

    public ReminderRepository(IRealmDatabase realmDatabase, ILogger<ReminderRepository>? logger = null)
    {
        _realmDatabase = realmDatabase ?? throw new ArgumentNullException(nameof(realmDatabase));
        _logger = logger;
    }

    public List<ReminderModel> GetAllReminders()
    {
        try
        {
            var realm = _realmDatabase.GetRealm();
            var reminders = realm.All<ContactReminder>()
                .OrderByDescending(r => r.ReminderDate)
                .ToList();

            return reminders.Select(MapToModel).ToList();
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
            if (!ObjectId.TryParse(contactId, out var objectId))
            {
                _logger?.LogWarning("Invalid contact ID format: {ContactId}", contactId);
                return new List<ReminderModel>();
            }

            var realm = _realmDatabase.GetRealm();
            var reminders = realm.All<ContactReminder>()
                .Where(r => r.ContactId == objectId)
                .OrderByDescending(r => r.ReminderDate)
                .ToList();

            return reminders.Select(MapToModel).ToList();
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error getting reminders for contact: {ContactId}", contactId);
            return new List<ReminderModel>();
        }
    }

    public ReminderModel? GetById(string id)
    {
        try
        {
            if (!ObjectId.TryParse(id, out var objectId))
            {
                _logger?.LogWarning("Invalid reminder ID format: {Id}", id);
                return null;
            }

            var realm = _realmDatabase.GetRealm();
            var reminder = realm.Find<ContactReminder>(objectId);
            
            return reminder != null ? MapToModel(reminder) : null;
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error getting reminder by id: {Id}", id);
            return null;
        }
    }

    public ReminderModel Create(ReminderModel model)
    {
        try
        {
            var realm = _realmDatabase.GetRealm();
            var reminder = new ContactReminder
            {
                Id = ObjectId.GenerateNewId(),
                ContactId = ObjectId.Parse(model.ContactId),
                ContactName = model.ContactName,
                ContactPhone = model.ContactPhone,
                Title = model.Title,
                Description = model.Description,
                ReminderDate = model.ReminderDate,
                IsNotified = false,
                CreatedDate = DateTimeOffset.Now,
                UpdatedDate = DateTimeOffset.Now
            };

            realm.Write(() =>
            {
                realm.Add(reminder);
            });

            _logger?.LogInformation("Reminder created: {Id}", reminder.Id);
            return MapToModel(reminder);
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error creating reminder");
            throw;
        }
    }

    public ReminderModel Update(string id, ReminderModel model)
    {
        try
        {
            if (!ObjectId.TryParse(id, out var objectId))
            {
                throw new ArgumentException("Invalid reminder ID format", nameof(id));
            }

            var realm = _realmDatabase.GetRealm();
            var reminder = realm.Find<ContactReminder>(objectId);

            if (reminder == null)
            {
                throw new InvalidOperationException($"Reminder not found: {id}");
            }

            realm.Write(() =>
            {
                reminder.Title = model.Title;
                reminder.Description = model.Description;
                reminder.ReminderDate = model.ReminderDate;
                reminder.UpdatedDate = DateTimeOffset.Now;
            });

            _logger?.LogInformation("Reminder updated: {Id}", id);
            return MapToModel(reminder);
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error updating reminder: {Id}", id);
            throw;
        }
    }

    public bool Delete(string id)
    {
        try
        {
            if (!ObjectId.TryParse(id, out var objectId))
            {
                _logger?.LogWarning("Invalid reminder ID format: {Id}", id);
                return false;
            }

            var realm = _realmDatabase.GetRealm();
            var reminder = realm.Find<ContactReminder>(objectId);

            if (reminder == null)
            {
                _logger?.LogWarning("Reminder not found: {Id}", id);
                return false;
            }

            realm.Write(() =>
            {
                realm.Remove(reminder);
            });

            _logger?.LogInformation("Reminder deleted: {Id}", id);
            return true;
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error deleting reminder: {Id}", id);
            return false;
        }
    }

    public List<ReminderModel> GetPendingReminders()
    {
        try
        {
            var realm = _realmDatabase.GetRealm();
            var now = DateTimeOffset.Now;
            
            var reminders = realm.All<ContactReminder>()
                .Where(r => !r.IsNotified && r.ReminderDate <= now)
                .ToList();

            return reminders.Select(MapToModel).ToList();
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error getting pending reminders");
            return new List<ReminderModel>();
        }
    }

    private static ReminderModel MapToModel(ContactReminder reminder)
    {
        return new ReminderModel
        {
            Id = reminder.Id.ToString(),
            ContactId = reminder.ContactId.ToString(),
            ContactName = reminder.ContactName,
            ContactPhone = reminder.ContactPhone,
            Title = reminder.Title,
            Description = reminder.Description,
            ReminderDate = reminder.ReminderDate,
            IsNotified = reminder.IsNotified,
            CreatedDate = reminder.CreatedDate,
            UpdatedDate = reminder.UpdatedDate
        };
    }
}
