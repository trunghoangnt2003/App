using ContactsApp.DTO;
using ContactsApp.Extensions;
using ContactsApp.Models;
using Realms;

namespace ContactsApp.Repositories;


public class ContactRepository : IContactRepository
{
    private readonly IRealmDatabase _realmDatabase;
    
    public ContactRepository(IRealmDatabase realmDatabase)
    {
        _realmDatabase = realmDatabase ?? throw new ArgumentNullException(nameof(realmDatabase));
    }

    public List<ContactModel> GetAll()
    {
            using var realm = _realmDatabase.GetRealm();
            
            var list = realm.All<Models.Contact>()
                .OrderBy(c => c.FirstName)
                .ThenBy(c => c.LastName)
                .ToList();
            return list.Select(c=>c.ToResponse()).ToList();
    }
    
    public ContactModel? GetById(string id)
    {
            if (!MongoDB.Bson.ObjectId.TryParse(id, out var objectId))
                return null;

            using var realm = _realmDatabase.GetRealm();
            var item = realm.Find<Models.Contact>(objectId);
            return item?.ToResponse();
    }
    
    public List<ContactModel> Search(string query)
    {

            if (string.IsNullOrWhiteSpace(query))
                return new List<ContactModel>();

            using var realm = _realmDatabase.GetRealm();
            
            var lowerQuery = query.ToLower();
        var list = realm.All<Models.Contact>()
                    .Where(c =>
                        c.FirstName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                        c.LastName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                        c.PhoneNumber.Contains(query))
                    .OrderBy(c => c.FirstName)
                    .ThenBy(c => c.LastName)
                    .ToList();
        return list.Select(c=>c.ToResponse()).ToList();
    }

    public ContactModel Create(ContactRequest request)
    {
        try
        {
            using var realm = _realmDatabase.GetRealm();
            var contact = new Models.Contact
                        {
                            FirstName = request.FirstName,
                            LastName = request.LastName,
                            PhoneNumber = request.PhoneNumber,
                            Email = request.Email,
                            Address = request.Address,
                            Birthday = request.Birthday,
                            ImageUrl = request.ImageUrl,
                            CreatedDate = DateTimeOffset.Now,
                            UpdatedDate = DateTimeOffset.Now
                        };
                        realm.Write(() => realm.Add(contact));
                        return contact.ToResponse();
        }
        catch (Exception ex)
        {
            throw new Exception("Failed to create contact", ex);
        }
    }

    public ContactModel Update(string id, ContactRequest request)
    {
            if (!MongoDB.Bson.ObjectId.TryParse(id, out var objectId))
                throw new ArgumentException($"Invalid ID format: {id}");

            using var realm = _realmDatabase.GetRealm();
            
            var contact = realm.Find<Models.Contact>(objectId);
            if (contact == null)
                throw new KeyNotFoundException($"Contact not found with ID: {id}");

            realm.Write(() =>
            {
                contact.FirstName = request.FirstName;
                contact.LastName = request.LastName;
                contact.PhoneNumber = request.PhoneNumber;
                contact.Email = request.Email;
                contact.Address = request.Address;
                contact.Birthday = request.Birthday;
                contact.ImageUrl = request.ImageUrl;
                contact.UpdatedDate = DateTimeOffset.Now;
            });
            
            return contact.ToResponse();
    }

    public bool Delete(string id)
    {

            if (!MongoDB.Bson.ObjectId.TryParse(id, out var objectId))
                return false;

            using var realm = _realmDatabase.GetRealm();
            var contact = realm.Find<Models.Contact>(objectId);
            if (contact == null)
                return false;

            realm.Write(() => realm.Remove(contact));
            return true;
    }

    public bool DeleteAll()
    {

            try
            {
                using var realm = _realmDatabase.GetRealm();
                realm.Write(() => realm.RemoveAll<Models.Contact>());
                return true;
            }
            catch
            {
                return false;
            }
    }

    public int Count()
    {

            using var realm = _realmDatabase.GetRealm();
            return realm.All<Models.Contact>().Count();
    }

    public bool PhoneNumberExists(string phoneNumber, string? excludeId = null)
    {

            using var realm = _realmDatabase.GetRealm();
            
            var query = realm.All<Models.Contact>()
                .Where(c => c.PhoneNumber == phoneNumber);

            if (!string.IsNullOrEmpty(excludeId) && 
                MongoDB.Bson.ObjectId.TryParse(excludeId, out var objectId))
            {
                query = query.Where(c => c.Id != objectId);
            }

            return query.Any();
    }

    public List<ContactModel> GetPaged(int skip, int take)
    {
        using var realm = _realmDatabase.GetRealm();

        var results = realm.All<Models.Contact>()
            .OrderBy(c => c.FirstName)
            .ThenBy(c => c.LastName)
            .AsRealmCollection();
        var page = new List<ContactModel>(Math.Max(0, take));
        int total = results.Count();
        var end = Math.Min(total, skip + take);
        for (int i = Math.Max(0, skip); i < end; i++)
            page.Add(results[i].ToResponse());

        return page;
    }

    public List<ContactModel> SearchPaged(string query, int skip, int take)
    {
        if (string.IsNullOrWhiteSpace(query))
            return GetPaged(skip, take);

        using var realm = _realmDatabase.GetRealm();

        var results = realm.All<Models.Contact>()
            .Where(c =>
                c.FirstName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                c.LastName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                c.PhoneNumber.Contains(query))
            .OrderBy(c => c.FirstName)
            .ThenBy(c => c.LastName)
            .AsRealmCollection();
        var page = new List<ContactModel>(Math.Max(0, take));
        int total = results.Count();
        var end = Math.Min(total, skip + take);
        for (int i = Math.Max(0, skip); i < end; i++)
            page.Add(results[i].ToResponse());

        return page;
    }
}
