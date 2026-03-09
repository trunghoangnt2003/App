using Realms;

namespace ContactsApp.Repositories;

public interface IRealmDatabase
{

    Realm GetRealm();
    
    Task ClearDatabaseAsync();
}

