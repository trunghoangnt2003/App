using ContactsApp.DTO;
using ContactsApp.Models;
using ContactsApp.Repositories;
using Microsoft.Extensions.Logging;

namespace ContactsApp.Services;

public class ContactService : IContactService
{
    private readonly IContactRepository _repository;
    private readonly ILogger<ContactService>? _logger;

    public ContactService(IContactRepository repository, ILogger<ContactService>? logger = null)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _logger = logger;
    }

    public List<ContactModel> GetAllContacts()
    {
        try
        {
            _logger?.LogInformation("Fetching all contacts");
            return _repository.GetAll();
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error fetching all contacts");
            return new List<ContactModel>();
        }
    }

    public List<ContactModel> GetPagedContacts(int skip, int take)
    {
        try
        {
            _logger?.LogInformation("Fetching paged contacts: skip={Skip}, take={Take}", skip, take);
            return _repository.GetPaged(skip, take);
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error fetching paged contacts");
            return new List<ContactModel>();
        }
    }

    public ContactModel? GetContactDetail(string id)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                _logger?.LogWarning("GetContactDetail called with empty ID");
                return null;
            }

            _logger?.LogInformation("Fetching contact detail for ID: {ContactId}", id);
            return _repository.GetById(id);
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error fetching contact detail for ID: {ContactId}", id);
            return null;
        }
    }

    public List<ContactModel> SearchContacts(string query)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                _logger?.LogInformation("Search query is empty, returning all contacts");
                return GetAllContacts();
            }

            _logger?.LogInformation("Searching contacts with query: {Query}", query);
            return _repository.Search(query);
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error searching contacts with query: {Query}", query);
            return new List<ContactModel>();
        }
    }

    public List<ContactModel> SearchPagedContacts(string query, int skip, int take)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                _logger?.LogInformation("Search query is empty, returning paged contacts");
                return GetPagedContacts(skip, take);
            }

            _logger?.LogInformation("Searching paged contacts with query: {Query}, skip={Skip}, take={Take}", query, skip, take);
            return _repository.SearchPaged(query, skip, take);
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error searching paged contacts with query: {Query}", query);
            return new List<ContactModel>();
        }
    }

    public bool PhoneNumberExists(string phoneNumber)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(phoneNumber))
            {
                _logger?.LogWarning("Phone number is empty when checking existence");
                return false;
            }
            _logger?.LogInformation("Checking if phone number exists: {PhoneNumber}", phoneNumber);
            return _repository.PhoneNumberExists(phoneNumber);
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error checking if phone number exists: {PhoneNumber}", phoneNumber);
            return false;
        }
    }

    public (bool Success, ContactModel? Data, List<string> Errors) AddContact(ContactRequest request)
    {
        var errors = new List<string>();

        try
        {
            if (request == null)
            {
                errors.Add("Request cannot be null");
                return (false, null, errors);
            }

            // Validate request data
            errors.AddRange(request.GetValidationErrors());
            if (errors.Any())
            {
                return (false, null, errors);
            }

            // Check phone number duplication
            var phoneExists = _repository.PhoneNumberExists(request.PhoneNumber);
            if (phoneExists)
            {
                errors.Add($"Phone number '{request.PhoneNumber}' already exists");
                return (false, null, errors);
            }

            _logger?.LogInformation("Creating new contact: {FirstName} {LastName}",
                request.FirstName, request.LastName);
            var contact = _repository.Create(request);

            return (true, contact, new List<string>());
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error adding contact");
            errors.Add("Error adding contact: " + ex.Message);
            return (false, null, errors);
        }
    }

    public (bool Success, ContactModel? Data, List<string> Errors) UpdateContact(string id, ContactRequest request)
    {
        var errors = new List<string>();

        try
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                errors.Add("ID cannot be null or empty");
                return (false, null, errors);
            }

            if (request == null)
            {
                errors.Add("Request cannot be null");
                return (false, null, errors);
            }

            // Validate request data
            errors.AddRange(request.GetValidationErrors());
            if (errors.Any())
            {
                return (false, null, errors);
            }

            // Check if contact exists
            var existingContact = _repository.GetById(id);
            if (existingContact == null)
            {
                errors.Add("Contact not found");
                return (false, null, errors);
            }

            // Check phone number duplication (exclude current contact)
            if (existingContact.PhoneNumber != request.PhoneNumber)
            {
                var phoneExists = _repository.PhoneNumberExists(request.PhoneNumber, id);
                if (phoneExists)
                {
                    errors.Add($"Phone number '{request.PhoneNumber}' already exists");
                    return (false, null, errors);
                }
            }

            // Update contact
            _logger?.LogInformation("Updating contact with ID: {ContactId}", id);
            var contact = _repository.Update(id, request);

            return (true, contact, new List<string>());
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error updating contact with ID: {ContactId}", id);
            errors.Add("Error updating contact: " + ex.Message);
            return (false, null, errors);
        }
    }

    public (bool Success, string Message) DeleteContact(string id)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return (false, "ID cannot be null or empty");
            }

            var success = _repository.Delete(id);
            if (success)
            {
                _logger?.LogInformation("Contact deleted successfully with ID: {ContactId}", id);
                return (true, "Contact deleted successfully");
            }

            return (false, "Unable to delete contact");
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error deleting contact with ID: {ContactId}", id);
            return (false, "Error deleting contact: " + ex.Message);
        }
    }

    public int GetTotalContacts()
    {
        try
        {
            return _repository.Count();
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error counting contacts");
            return 0;
        }
    }
}