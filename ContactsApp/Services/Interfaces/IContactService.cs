using ContactsApp.DTO;
using ContactsApp.Models;

namespace ContactsApp.Services;

/// <summary>
/// IContactService - Interface định nghĩa business logic cho Contact
/// Service layer xử lý validation, transformation, và business rules
/// </summary>
public interface IContactService
{
    List<ContactModel> GetAllContacts();
    
    ContactModel? GetContactDetail(string id);
    List<ContactModel> GetPagedContacts(int skip, int take);
    List<ContactModel> SearchPagedContacts(string query, int skip, int take);


    List<ContactModel> SearchContacts(string query);
    
    (bool Success, ContactModel? Data, List<string> Errors) AddContact(ContactRequest request);
    
    (bool Success, ContactModel? Data, List<string> Errors) UpdateContact(string id, ContactRequest request);
    
    (bool Success, string Message) DeleteContact(string id);
    
    int GetTotalContacts();
    bool PhoneNumberExists(string phoneNumber);
}

