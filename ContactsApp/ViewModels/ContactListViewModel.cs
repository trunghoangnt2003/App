using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ContactsApp.Models;
using ContactsApp.Services;
using System.Collections.ObjectModel;
using Microsoft.Extensions.Logging;

namespace ContactsApp.ViewModels;

[QueryProperty(nameof(SearchQuery), "search")]
public partial class ContactListViewModel : BaseViewModel
{
    private readonly IContactService _contactService;
    private readonly DataSeederService _dataSeederService;
    private readonly ILogger<ContactListViewModel>? _logger;

    private const int PageSize = 30;

    [ObservableProperty]
    private ObservableCollection<ContactModel> contacts = new();

    [ObservableProperty]
    private ObservableCollection<ContactGroup> groupedContacts = new();

    [ObservableProperty]
    private string searchQuery = string.Empty;

    [ObservableProperty]
    private bool isRefreshing = false;

    [ObservableProperty]
    private ContactModel? selectedContact;

    [ObservableProperty]
    private bool hasContacts = false;

    [ObservableProperty]
    private bool isLoadingMore = false;

    [ObservableProperty]
    private bool hasMoreItems = true;

    [ObservableProperty]
    private bool needsRefresh = false;

    private int _currentPage = 0;
    private int _totalContacts = 0;
    private CancellationTokenSource? _searchCts;
    private List<ContactModel> _allLoadedContacts = new();

    public ContactListViewModel(IContactService contactService, DataSeederService dataSeederService, ILogger<ContactListViewModel>? logger = null)
    {
        _contactService = contactService ?? throw new ArgumentNullException(nameof(contactService));
        _dataSeederService = dataSeederService ?? throw new ArgumentNullException(nameof(dataSeederService));
        _logger = logger;
    }

    public override void Cleanup()
    {
        SearchQuery = string.Empty;
        _currentPage = 0;
        _allLoadedContacts.Clear();
        HasMoreItems = true;
    }

    [RelayCommand]
    public async Task RefreshIfNeededAsync()
    {
        if (NeedsRefresh)
        {
            await LoadContactsAsync();
            NeedsRefresh = false;
        }
    }
    [RelayCommand]
    public async Task LoadContactsAsync()
    {
        try
        {
            IsLoading = true;
            ClearError();

            _logger?.LogInformation("Loading contacts - Initial load");

            // Reset pagination
            _currentPage = 0;
            _allLoadedContacts.Clear();
            _totalContacts = _contactService.GetTotalContacts();

            // Load first page
            var contacts = _contactService.GetPagedContacts(0, PageSize);


            Contacts.Clear();
            _allLoadedContacts.Clear();

            foreach (var contact in contacts)
            {
                Contacts.Add(contact);
                _allLoadedContacts.Add(contact);
            }

            // Create grouped collection for CollectionView
            GroupContacts(_allLoadedContacts);

            HasContacts = Contacts.Count > 0;
            HasMoreItems = _allLoadedContacts.Count < _totalContacts;

            _logger?.LogInformation("Loaded {Count} contacts (Total: {Total})", Contacts.Count, _totalContacts);

        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error loading contacts");
            ShowError("Lỗi khi tải danh bạ: " + ex.Message);
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    public async Task LoadMoreContactsAsync()
    {
        // Prevent multiple simultaneous loads
        if (IsLoadingMore || !HasMoreItems || IsLoading)
            return;

        try
        {
            IsLoadingMore = true;
            _logger?.LogInformation("Loading more contacts - Page {Page}", _currentPage + 1);

            // Load next page
            _currentPage++;
            var skip = _currentPage * PageSize;

            List<ContactModel> newContacts;

            if (string.IsNullOrWhiteSpace(SearchQuery))
            {
                newContacts = _contactService.GetPagedContacts(skip, PageSize);
            }
            else
            {
                newContacts = _contactService.SearchPagedContacts(SearchQuery, skip, PageSize);
            }

            await MainThread.InvokeOnMainThreadAsync(() =>
            {
                foreach (var contact in newContacts)
                {
                    Contacts.Add(contact);
                    _allLoadedContacts.Add(contact);
                }

                // Refresh grouped collection
                GroupContacts(_allLoadedContacts);

                HasMoreItems = newContacts.Count == PageSize;

                _logger?.LogInformation("Loaded {Count} more contacts (Total loaded: {Total})",
                    newContacts.Count, _allLoadedContacts.Count);
            });
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error loading more contacts");
            ShowError("Lỗi khi tải thêm danh bạ: " + ex.Message);
        }
        finally
        {
            IsLoadingMore = false;
        }
    }

    private void GroupContacts(List<ContactModel> contacts)
    {
        GroupedContacts.Clear();

        var grouped = contacts
            .OrderBy(c => c.FirstName)
            .GroupBy(c => c.GroupKey)
            .OrderBy(g => g.Key);

        foreach (var group in grouped)
        {
            var contactGroup = new ContactGroup(group.Key, group.ToList());
            GroupedContacts.Add(contactGroup);
        }

        _logger?.LogInformation("Created {Count} groups", GroupedContacts.Count);
    }

    [RelayCommand]
    public async Task RefreshAsync()
    {
        IsRefreshing = true;
        await LoadContactsAsync();
        IsRefreshing = false;
    }

    partial void OnSearchQueryChanged(string value)
    {
        _searchCts?.Cancel();
        _searchCts?.Dispose();
        _searchCts = new CancellationTokenSource();

        _ = SearchAsync(_searchCts.Token);
    }

    private async Task SearchAsync(CancellationToken token)
    {
        try
        {
            await Task.Delay(400, token);
            IsLoading = true;
            ClearError();

            // Reset pagination for search
            _currentPage = 0;
            _allLoadedContacts.Clear();

            if (string.IsNullOrWhiteSpace(SearchQuery))
            {
                await LoadContactsAsync();
                return;
            }

            _logger?.LogInformation("Searching contacts with query: {Query}", SearchQuery);
            var results = _contactService.SearchPagedContacts(SearchQuery, 0, PageSize);

            // Update UI on Main Thread
            await MainThread.InvokeOnMainThreadAsync(() =>
            {
                Contacts.Clear();
                _allLoadedContacts.Clear();

                foreach (var contact in results)
                {
                    Contacts.Add(contact);
                    _allLoadedContacts.Add(contact);
                }

                GroupContacts(_allLoadedContacts);
                HasContacts = Contacts.Count > 0;
                HasMoreItems = results.Count == PageSize;

                _logger?.LogInformation("Search completed: {Count} contacts found in {GroupCount} groups",
                    Contacts.Count, GroupedContacts.Count);
            });
        }
        catch (OperationCanceledException) { }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error searching contacts");
            ShowError("Lỗi khi tìm kiếm: " + ex.Message);
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    public async Task DeleteContactAsync(ContactModel? contact)
    {
        if (contact == null)
            return;

        try
        {
            IsBusy = true;
            ClearError();

            _logger?.LogInformation("Deleting contact: {ContactId}", contact.Id);
            var (success, message) = _contactService.DeleteContact(contact.Id.ToString());

            if (success)
            {
                Contacts.Remove(contact);
                _allLoadedContacts.Remove(contact);

                // Refresh groups
                GroupContacts(_allLoadedContacts);

                HasContacts = Contacts.Count > 0;
                _totalContacts--;

                _logger?.LogInformation("Contact deleted successfully");
            }
            else
            {
                ShowError(message);
            }
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error deleting contact");
            ShowError("Lỗi khi xóa: " + ex.Message);
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    public async Task SelectContactAsync(ContactModel? contact)
    {
        if (contact == null)
            return;

        try
        {
            _logger?.LogInformation("Navigating to contact detail: {ContactId}", contact.Id);
            await Shell.Current.GoToAsync($"contactdetail?id={contact.Id}");
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error navigating to contact detail");
            ShowError("Lỗi khi chuyển trang");
        }
    }

    [RelayCommand]
    public async Task AddContactAsync()
    {
        try
        {
            _logger?.LogInformation("Navigating to add contact page");
            await Shell.Current.GoToAsync("contactedit");
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error navigating to add contact");
            ShowError("Lỗi khi chuyển trang");
        }
    }

    public override async Task InitializeAsync()
    {
        //await _dataSeederService.SeedContactsAsync(false);
        _searchCts?.Cancel();
        _searchCts?.Dispose();
        _searchCts = new CancellationTokenSource();
        if (SearchQuery != string.Empty)
            await SearchAsync(_searchCts.Token);
        else
            await LoadContactsAsync();
    }
}