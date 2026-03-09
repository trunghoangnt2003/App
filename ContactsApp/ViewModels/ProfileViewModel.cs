using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using ContactsApp.Services;
using Microsoft.Extensions.Logging;

namespace ContactsApp.ViewModels;

public sealed class ShakeMessage
{
}
public partial class ProfileViewModel : BaseViewModel
{
    private readonly IAuthService _authService;
    private readonly ICloudSyncService _cloudSyncService;
    private readonly IContactService _contactService;
    private readonly ILogger<ProfileViewModel>? _logger;

    [ObservableProperty]
    private bool isAuthenticated = false;

    [ObservableProperty]
    private string userEmail = string.Empty;

    [ObservableProperty]
    private string userName = "Guest";

    [ObservableProperty]
    private string userPhoto = string.Empty;

    [ObservableProperty]
    private DateTime? lastBackupTime;

    [ObservableProperty]
    private string lastBackupText = "No backup yet";

    [ObservableProperty]
    private int backupCount = 0;

    [ObservableProperty]
    private bool isSyncing = false;

    [ObservableProperty]
    private int totalContacts = 0;

    public ProfileViewModel(
        IAuthService authService,
        ICloudSyncService cloudSyncService,
        IContactService contactService,
        ILogger<ProfileViewModel>? logger = null)
    {
        _authService = authService ?? throw new ArgumentNullException(nameof(authService));
        _cloudSyncService = cloudSyncService ?? throw new ArgumentNullException(nameof(cloudSyncService));
        _contactService = contactService ?? throw new ArgumentNullException(nameof(contactService));
        _logger = logger;
    }

    public override async Task InitializeAsync()
    {
        _ = LoadProfileDataAsync();
    }

    private async Task LoadProfileDataAsync()
    {
        await LoadUserProfileAsync();
        await LoadBackupInfoAsync();
        TotalContacts = _contactService.GetTotalContacts();
    }

    private async Task LoadUserProfileAsync()
    {
        try
        {
            IsAuthenticated = await _authService.IsAuthenticatedAsync();

            if (IsAuthenticated)
            {
                UserEmail = await _authService.GetUserEmailAsync() ?? string.Empty;
                UserName = await _authService.GetUserNameAsync() ?? "User";
                UserPhoto = await _authService.GetUserPhotoAsync() ?? string.Empty;
                
                _logger?.LogInformation("User profile loaded: {Email}", UserEmail);
            }
            else
            {
                UserEmail = string.Empty;
                UserName = "Guest";
                UserPhoto = string.Empty;
            }
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error loading user profile");
        }
    }

    private async Task LoadBackupInfoAsync()
    {
        try
        {
            LastBackupTime = await _cloudSyncService.GetLastBackupTimeAsync();
            BackupCount = await _cloudSyncService.GetBackupCountAsync();

            if (LastBackupTime.HasValue)
            {
                var timeAgo = DateTime.Now - LastBackupTime.Value;
                if (timeAgo.TotalMinutes < 1)
                    LastBackupText = "Just now";
                else if (timeAgo.TotalMinutes < 60)
                    LastBackupText = $"{(int)timeAgo.TotalMinutes} minutes ago";
                else if (timeAgo.TotalHours < 24)
                    LastBackupText = $"{(int)timeAgo.TotalHours} hours ago";
                else
                    LastBackupText = LastBackupTime.Value.ToString("MMM dd, yyyy HH:mm");
            }
            else
            {
                LastBackupText = "No backup yet";
            }
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error loading backup info");
        }
    }
    [RelayCommand]
    private async Task TestCustomButtonAsyn()
    {
        WeakReferenceMessenger.Default.Send(new ShakeMessage());
        await Task.Delay(1000);
        await Shell.Current.DisplayAlertAsync("Test", "Custom button works!", "OK");
    }
    [RelayCommand]
    private async Task SignInAsync()
    {
        await Shell.Current.GoToAsync("loginpage");
    }
    [RelayCommand]
    private async Task OpenChatAsync()
    {
        if (!IsAuthenticated)
        {
            await Shell.Current.DisplayAlertAsync("Error", "Please sign in first to use AI Chat", "OK");
            return;
        }

        await Shell.Current.GoToAsync("chatpage");
    }

    [RelayCommand]
    private async Task SignOutAsync()
    {
        try
        {
            var confirm = await Shell.Current.DisplayAlertAsync(
                "Sign Out",
                "Are you sure you want to sign out?",
                "Yes",
                "No");

            if (!confirm)
                return;

            IsLoading = true;

            await _authService.SignOutAsync();
            await LoadUserProfileAsync();
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error during sign out");
            ShowError("Sign out error: " + ex.Message);
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task BackupContactsAsync()
    {
        try
        {
            if (!IsAuthenticated)
            {
                await Shell.Current.DisplayAlertAsync("Error", "Please sign in first", "OK");
                return;
            }

            IsSyncing = true;
            ClearError();

            _logger?.LogInformation("Starting backup");

            // Get all contacts
            var allContacts = _contactService.GetAllContacts();

            // Backup to cloud
            var success = await _cloudSyncService.BackupContactsAsync(allContacts);

            if (success)
            {
                await LoadBackupInfoAsync();
                await Shell.Current.DisplayAlertAsync(
                    "Success",
                    $"Backed up {allContacts.Count} contacts successfully",
                    "OK");
            }
            else
            {
                ShowError("Backup failed");
            }
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error during backup");
            ShowError("Backup error: " + ex.Message);
        }
        finally
        {
            IsSyncing = false;
        }
    }

    [RelayCommand]
    private async Task RestoreContactsAsync()
    {
        try
        {
            if (!IsAuthenticated)
            {
                await Shell.Current.DisplayAlertAsync("Error", "Please sign in first", "OK");
                return;
            }

            var confirm = await Shell.Current.DisplayAlertAsync(
                "Restore Contacts",
                "This will merge contacts from cloud with your local contacts. Continue?",
                "Yes",
                "No");

            if (!confirm)
                return;

            IsSyncing = true;
            ClearError();

            _logger?.LogInformation("Starting restore");

            var cloudContacts = await _cloudSyncService.RestoreContactsAsync();

            if (cloudContacts != null && cloudContacts.Any())
            {
                var (added, updated, skipped) = await Task.Run(() =>
                {
                    var localContacts = _contactService.GetAllContacts();
                    var localContactsDict = localContacts.ToDictionary(c => c.Id.ToString(), c => c);

                    int addedCount = 0;
                    int updatedCount = 0;
                    int skippedCount = 0;

                    foreach (var cloudContact in cloudContacts)
                    {
                        var cloudId = cloudContact.Id.ToString();

                        if (localContactsDict.TryGetValue(cloudId, out var localContact))
                        {
                            if (cloudContact.UpdatedDate > localContact.UpdatedDate)
                            {
                                _contactService.UpdateContact(cloudId, new DTO.ContactRequest
                                {
                                    FirstName = cloudContact.FirstName,
                                    LastName = cloudContact.LastName,
                                    PhoneNumber = cloudContact.PhoneNumber,
                                    Email = cloudContact.Email,
                                    Address = cloudContact.Address,
                                    Birthday = cloudContact.Birthday,
                                    ImageUrl = cloudContact.ImageUrl
                                });
                                updatedCount++;
                                _logger?.LogInformation("Updated contact: {Name} (cloud newer)", cloudContact.FirstName);
                            }
                            else
                            {
                                skippedCount++;
                                _logger?.LogInformation("Skipped contact: {Name} (local newer or same)", cloudContact.FirstName);
                            }
                        }
                        else
                        {
                            _contactService.AddContact(new DTO.ContactRequest
                            {
                                FirstName = cloudContact.FirstName,
                                LastName = cloudContact.LastName,
                                PhoneNumber = cloudContact.PhoneNumber,
                                Email = cloudContact.Email,
                                Address = cloudContact.Address,
                                Birthday = cloudContact.Birthday,
                                ImageUrl = cloudContact.ImageUrl
                            });
                            addedCount++;
                            _logger?.LogInformation("Added new contact from cloud: {Name}", cloudContact.FirstName);
                        }
                    }

                    return (addedCount, updatedCount, skippedCount);
                });
                TotalContacts = _contactService.GetTotalContacts();

                await Shell.Current.DisplayAlertAsync(
                    "Sync Complete",
                    $"Added: {added}\nUpdated: {updated}\nSkipped: {skipped}\n",
                    "OK");

                _logger?.LogInformation("Merge completed: Added={Added}, Updated={Updated}, Skipped={Skipped}", added, updated, skipped);
            }
            else
            {
                ShowError("No backup found");
            }
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error during restore");
            ShowError("Restore error: " + ex.Message);
        }
        finally
        {
            IsSyncing = false;
        }
    }
}
