using ContactsApp.DTO;
using ContactsApp.Models;

namespace ContactsApp.Repositories;


public interface IContactRepository
{

    List<ContactModel> GetAll();


    ContactModel? GetById(string id);
    List<ContactModel> GetPaged(int skip, int take);


    List<ContactModel> Search(string query);
    List<ContactModel> SearchPaged(string query, int skip, int take);


    ContactModel Create(ContactRequest request);


    ContactModel Update(string id, ContactRequest request);


    bool Delete(string id);


    bool DeleteAll();


    int Count();
    
    bool PhoneNumberExists(string phoneNumber, string? excludeId = null);
}

