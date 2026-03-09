using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ContactsApp.DTO;
using ContactsApp.Models;
using ContactsApp.Services;
using Microsoft.Extensions.Logging;
namespace ContactsApp.ViewModels;


[QueryProperty(nameof(ContactId), "id")]
public partial class ContactEditViewModel : BaseViewModel
{
    private readonly IContactService _contactService;
    private readonly IImageService _imageService;
    private readonly ILogger<ContactEditViewModel>? _logger;
    private ContactModel? _originalContact;

    [ObservableProperty]
    private string contactId = string.Empty;

    [ObservableProperty]
    private string firstName = string.Empty;

    [ObservableProperty]
    private string lastName = string.Empty;
    
    [ObservableProperty]
    private string company = string.Empty;

    [ObservableProperty]
    private string phoneNumber = string.Empty;

    [ObservableProperty]
    private string email = string.Empty;

    [ObservableProperty]
    private string address = string.Empty;

    [ObservableProperty]
    private DateTime? birthday;

    [ObservableProperty]
    private string imageUrl = string.Empty;

    [ObservableProperty]
    private bool isEditMode = false;

    [ObservableProperty]
    private string submitButtonText = "Thêm";

    [ObservableProperty]
    private string pageTitle = "New Contact";

    [ObservableProperty]
    private List<string> validationErrors = new();

    [ObservableProperty]
    private bool hasValidationErrors = false;
    
    [ObservableProperty]
    private bool showEmailField = false;
    
    [ObservableProperty]
    private bool showBirthdayField = false;
    
    [ObservableProperty]
    private bool showAddressField = false;
    
    private CancellationTokenSource? _loadCts;
    public ContactEditViewModel(
        IContactService contactService, 
        IImageService imageService,
        ILogger<ContactEditViewModel>? logger = null)
    {
        _contactService = contactService ?? throw new ArgumentNullException(nameof(contactService));
        _imageService = imageService ?? throw new ArgumentNullException(nameof(imageService));
        _logger = logger;
    }
    partial void OnContactIdChanged(string value)
    {
        _loadCts?.Cancel();
        _loadCts = new CancellationTokenSource();

        if (!string.IsNullOrEmpty(value))
            _ = LoadContactForEditAsync(_loadCts.Token);
        else
            ResetForm();
    }
    
    private async Task LoadContactForEditAsync(CancellationToken ct)
    {
        try
        {
            IsLoading = true;
            ClearError();

            _logger?.LogInformation("Loading contact for edit: {ContactId}", ContactId);
            var contact = _contactService.GetContactDetail(ContactId);

            if (contact != null)
            {
                _originalContact = contact;
                FirstName = contact.FirstName;
                LastName = contact.LastName;
                PhoneNumber = contact.PhoneNumber;
                Email = contact.Email;
                Address = contact.Address;
                Birthday = contact.Birthday?.DateTime;
                ImageUrl = contact.ImageUrl;
                
                ShowEmailField = !string.IsNullOrWhiteSpace(contact.Email);
                ShowBirthdayField = contact.Birthday.HasValue;
                ShowAddressField = !string.IsNullOrWhiteSpace(contact.Address);

                IsEditMode = true;
                PageTitle = "Edit Contact";
                SubmitButtonText = "Update";

                _logger?.LogInformation("Contact loaded for edit: {ContactName}", contact.FullName);
            }
            else
            {
                ShowError("Contact not found");
                _logger?.LogWarning("Contact not found for edit: {ContactId}", ContactId);
            }
        }
        catch (OperationCanceledException) { }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error loading contact for edit");
            ShowError("Error loading contact: " + ex.Message);
        }
        finally
        {
            IsLoading = false;
        }
    }
    
    private void ResetForm()
    {
        FirstName = string.Empty;
        LastName = string.Empty;
        PhoneNumber = string.Empty;
        Email = string.Empty;
        Address = string.Empty;
        Birthday = null;
        ImageUrl = string.Empty;
        Company = string.Empty;
        IsEditMode = false;
        PageTitle = "Add New Contact";
        SubmitButtonText = "Add";
        ShowEmailField = false;
        ShowBirthdayField = false;
        ShowAddressField = false;
        ClearValidationErrors();
        ClearError();
    }

    private bool ValidateForm()
    {
        ClearValidationErrors();

        var request = new ContactRequest
        {
            FirstName = FirstName,
            LastName = LastName,
            PhoneNumber = PhoneNumber,
            Email = Email,
            Address = Address,
            Birthday = Birthday.HasValue ? new DateTimeOffset(Birthday.Value) : null,
            ImageUrl = ImageUrl
        };

        var errors = request.GetValidationErrors();
        if (!errors.Any())
            return true;

        ValidationErrors = errors;
        HasValidationErrors = true;

        // Scroll to top to show validation errors
        return false;
    }

    private void ClearValidationErrors()
    {
        ValidationErrors.Clear();
        HasValidationErrors = false;
    }

    [RelayCommand]
    public async Task SaveContactAsync()
    {
        if (!ValidateForm())
        {

            await Shell.Current.DisplayAlertAsync(
                "Validation Error",
                "Please check the information:\n" + string.Join("\n", ValidationErrors),
                "OK");
            
            return;
        }

        try
        {
            IsBusy = true;
            ClearError();

            var request = new ContactRequest
            {
                FirstName = FirstName.Trim(),
                LastName = LastName.Trim(),
                PhoneNumber = PhoneNumber.Trim(),
                Email = Email.Trim(),
                Address = Address.Trim(),
                Birthday = Birthday.HasValue ? new DateTimeOffset(Birthday.Value) : null,
                ImageUrl = ImageUrl.Trim()
            };

            if (IsEditMode && _originalContact != null)
            {
                // Update existing contact
                _logger?.LogInformation("Updating contact: {ContactId}", _originalContact.Id);
                var (success, data, errors) = _contactService.UpdateContact(_originalContact.Id.ToString(), request);

                if (success)
                {
                    _logger?.LogInformation("Contact updated successfully");
                    await Shell.Current.DisplayAlertAsync("Success", "Contact updated successfully", "OK");
                    await Shell.Current.GoToAsync($"///home/contactdetail?id={_originalContact.Id}");
                }
                else
                {
                    await Shell.Current.DisplayAlertAsync("Error", string.Join("\n", errors), "OK");
                    ShowError(string.Join("\n", errors));
                }
            }
            else
            {
                _logger?.LogInformation("Creating new contact");
                var (success, data, errors) = _contactService.AddContact(request);

                if (success)
                {
                    _logger?.LogInformation("Contact created successfully");
                    await Shell.Current.DisplayAlertAsync("Success", "Contact added successfully", "OK");
                    ResetForm();
                    await Shell.Current.GoToAsync($"///home/contactdetail?id={data.Id}");
                }
                else
                {
                    await Shell.Current.DisplayAlertAsync("Error", string.Join("\n", errors), "OK");
                    ShowError(string.Join("\n", errors));
                }
            }
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error saving contact");
            await Shell.Current.DisplayAlertAsync("Error", "Error saving contact: " + ex.Message, "OK");
            ShowError("Error saving contact: " + ex.Message);
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    public async Task CancelAsync()
    {
        try
        {
            _logger?.LogInformation("Canceling edit/add contact");
            
            // Set a flag to prevent UI updates during navigation
            IsLoading = true;
            
            // Navigate immediately
            if (IsEditMode && _originalContact != null)
            {
                await Shell.Current.GoToAsync($"///contactdetail?id={_originalContact.Id}");
            }
            else
            {
                await Shell.Current.GoToAsync("///contactlist");
            }
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error canceling edit");
            IsLoading = false;
        }
    }

    [RelayCommand]
    public void ToggleEmailField()
    {
        ShowEmailField = !ShowEmailField;
        if (ShowEmailField)
        {
            _logger?.LogInformation("Email field shown");
        }
    }
    

    [RelayCommand]
    public void ToggleBirthdayField()
    {
        ShowBirthdayField = !ShowBirthdayField;
        if (ShowBirthdayField && Birthday == null)
        {
            Birthday = DateTime.Today;
        }
        _logger?.LogInformation("Birthday field shown");
    }
    

    [RelayCommand]
    public void ToggleAddressField()
    {
        ShowAddressField = !ShowAddressField;
        _logger?.LogInformation("Address field shown");
    }
    

    [RelayCommand]
    public void AddPhone()
    {
        _logger?.LogInformation("Add phone tapped");
        // TODO: Implement multiple phone numbers
    }
    
 
    [RelayCommand]
    public async Task AddPictureAsync()
    {
        try
        {
            IsBusy = true;
            _logger?.LogInformation("Add picture tapped");
            var imagePath = await _imageService.PickAndSaveImageAsync();
            
            if (!string.IsNullOrEmpty(imagePath))
            {
                if (!string.IsNullOrEmpty(ImageUrl))
                {
                    await _imageService.DeleteImageAsync(ImageUrl);
                }
                ImageUrl = imagePath;
                
                _logger?.LogInformation("Image updated: {Path}", imagePath);
            }
            else
            {
                _logger?.LogInformation("No image selected or permission denied");
            }
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error adding picture");
            ShowError("Error adding picture: " + ex.Message);
        }
        finally
        {
            IsBusy = false;
        }
    }


    public override async Task InitializeAsync()
    {
        await Task.CompletedTask;
    }


    public override void Cleanup()
    {
        // Cancel any pending operations
        _loadCts?.Cancel();
        _loadCts?.Dispose();
        _loadCts = null;
        
        // Delayed cleanup to avoid UI flash
        _ = Task.Run(async () =>
        {
            await Task.Delay(200);
            await MainThread.InvokeOnMainThreadAsync(() =>
            {
                ResetForm();
                _originalContact = null;
                ContactId = string.Empty;
                base.Cleanup();
            });
        });
    }
}

