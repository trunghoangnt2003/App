using ContactsApp.Models;
using Realms;
using Contact = ContactsApp.Models.Contact;

namespace ContactsApp.Repositories;


public class RealmDatabase : IRealmDatabase
{
    private static RealmConfiguration? _config;
    private static readonly object _lockObject = new();
    

    private static RealmConfiguration GetConfiguration()
    {
        if (_config != null)
            return _config;

        lock (_lockObject)
        {
            if (_config != null)
                return _config;

            _config = new RealmConfiguration
            {
                SchemaVersion = 2,
            };

            return _config;
        }
    }
    
    public Realm GetRealm()
    {
        try
        {
            var config = GetConfiguration();
            return Realm.GetInstance(config);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error creating Realm: {ex.Message}");
            throw;
        }
    }
    
    public async Task ClearDatabaseAsync()
    {
        await Task.Run(() =>
        {
            using var realm = GetRealm();
            realm.Write(() =>
            {
                realm.RemoveAll<Contact>();
            });
        });
    }
}

