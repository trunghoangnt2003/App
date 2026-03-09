using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ContactsApp.Models;
using ContactsApp.Services;
using Microsoft.Extensions.Logging;
namespace ContactsApp.ViewModels;


[QueryProperty(nameof(ContactId), "id")]
public partial class ContactDetailViewModel : BaseViewModel
{
    private readonly IContactService _contactService;
    private readonly ILogger<ContactDetailViewModel>? _logger;

    [ObservableProperty]
    private ContactModel? contact;

    [ObservableProperty]
    private string contactId = string.Empty;

    [ObservableProperty]
    private bool isEditing = false;


    public ContactDetailViewModel(IContactService contactService, ILogger<ContactDetailViewModel>? logger = null)
    {
        _contactService = contactService ?? throw new ArgumentNullException(nameof(contactService));
        _logger = logger;
    }


    partial void OnContactIdChanged(string value)
    {
        if (!string.IsNullOrEmpty(value))
        {
            _ = LoadContactAsync();
        }
    }
    
    private async Task LoadContactAsync()
    {
        try
        {
            IsLoading = true;
            ClearError();

            _logger?.LogInformation("Loading contact detail: {ContactId}", ContactId);
            var contact = _contactService.GetContactDetail(ContactId);

            if (contact != null)
            {
                Contact = contact;
                _logger?.LogInformation("Contact loaded: {ContactName}", contact.FullName);
            }
            else
            {
                ShowError("Contact not found");
                _logger?.LogWarning("Contact not found: {ContactId}", ContactId);
            }
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error loading contact detail");
            ShowError("Error loading contact details: " + ex.Message);
        }
        finally
        {
            IsLoading = false;
        }
    }
    
    [RelayCommand]
    public async Task EditContactAsync()
    {
        if (Contact == null)
            return;

        try
        {
            _logger?.LogInformation("Navigating to edit contact: {ContactId}", Contact.Id);
            await Shell.Current.GoToAsync($"contactedit?id={Contact.Id}");
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error navigating to edit contact");
            ShowError("Error navigating to edit page");
        }
    }


    [RelayCommand]
    public async Task DeleteContactAsync()
    {
        if (Contact == null)
            return;
        
        bool confirm = await Shell.Current.DisplayAlertAsync(
            "Confirm Delete", 
            $"Are you sure you want to delete '{Contact.FullName}'?", 
            "Delete", 
            "Cancel");

        if (!confirm)
            return;

        try
        {
            IsBusy = true;
            ClearError();

            _logger?.LogInformation("Deleting contact: {ContactId}", Contact.Id);
            var (success, message) = _contactService.DeleteContact(Contact.Id.ToString());

            if (success)
            {
                _logger?.LogInformation("Contact deleted successfully");
                await Shell.Current.GoToAsync("//home/contactlist?refresh=true");
            }
            else
            {
                await Shell.Current.DisplayAlertAsync("Error", message, "OK");
                ShowError(message);
            }
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error deleting contact");
            await Shell.Current.DisplayAlertAsync("Error", "Error deleting contact: " + ex.Message, "OK");
            ShowError("Error deleting contact: " + ex.Message);
        }
        finally
        {
            IsBusy = false;
        }
    }
    
    [RelayCommand]
    public async Task CallContactAsync()
    {
        if (Contact == null || string.IsNullOrEmpty(Contact.PhoneNumber))
        {
            ShowError("Invalid phone number");
            return;
        }

        try
        {
            _logger?.LogInformation("Calling contact: {PhoneNumber}", Contact.PhoneNumber);
            if (PhoneDialer.Default.IsSupported)
            {
                PhoneDialer.Default.Open(Contact.PhoneNumber);
            }
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error calling contact");
            ShowError("Error making phone call");
        }
    }


    [RelayCommand]
    public async Task SendSmsAsync()
    {
        if (Contact == null || string.IsNullOrEmpty(Contact.PhoneNumber))
        {
            ShowError("Invalid phone number");
            return;
        }

        try
        {
            _logger?.LogInformation("Sending SMS to: {PhoneNumber}", Contact.PhoneNumber);
            var message = new SmsMessage
            {
                Recipients = new List<string> { Contact.PhoneNumber }
            };

            await Sms.Default.ComposeAsync(message);
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error sending SMS");
            ShowError("Error sending SMS");
        }
    }
    
    [RelayCommand]
    public async Task GoBackAsync()
    {
        try
        {
            await Shell.Current.GoToAsync("//home/contactlist");
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error going back");
        }
    }

    [RelayCommand]
    public async Task SetReminderAsync()
    {
        if (Contact == null)
            return;

        try
        {
            _logger?.LogInformation("Navigating to set reminder for contact: {ContactId}", Contact.Id);

            var parameters = new Dictionary<string, object>
            {
                { "contactId", Contact.Id.ToString() },
                { "contactName", Contact.FullName },
                { "contactPhone", Contact.PhoneNumber }
            };
            await Shell.Current.GoToAsync("reminderedit", parameters);
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error navigating to reminder page");
            ShowError("Error opening reminder page");
        }
    }

    public override async Task InitializeAsync()
    {
        await Task.CompletedTask;
    }


    public override void Cleanup()
    {
        base.Cleanup();
        Contact = null;
        ContactId = string.Empty;
    }
}

