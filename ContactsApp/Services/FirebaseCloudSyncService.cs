using System.Text.Json;
using ContactsApp.Models;
using Microsoft.Extensions.Logging;
using Firebase.Database;
using Firebase.Database.Query;

namespace ContactsApp.Services;

public class FirebaseCloudSyncService : ICloudSyncService
{
    private readonly IAuthService _authService;
    private readonly ILogger<FirebaseCloudSyncService>? _logger;
    private readonly string FirebaseDatabaseUrl;

    public FirebaseCloudSyncService(IConfigurationService configurationService,IAuthService authService, ILogger<FirebaseCloudSyncService>? logger = null)
    {
        _authService = authService;
        _logger = logger;

        FirebaseDatabaseUrl = configurationService.GetFirebaseDatabaseUrl();
    }

    private async Task<FirebaseClient> GetAuthenticatedClientAsync()
    {
        var token = await _authService.GetAuthTokenAsync();

        if (!string.IsNullOrEmpty(token))
        {
            _logger?.LogInformation("Creating authenticated Firebase client");
            var options = new FirebaseOptions
            {
                AuthTokenAsyncFactory = () => Task.FromResult(token)
            };
            return new FirebaseClient(FirebaseDatabaseUrl, options);
        }

        _logger?.LogWarning("No auth token available, creating unauthenticated client");
        return new FirebaseClient(FirebaseDatabaseUrl);
    }

    public async Task<bool> BackupContactsAsync(List<ContactModel> contacts)
    {
        try
        {
            _logger?.LogInformation("Starting Firebase backup of {Count} contacts", contacts.Count);

            var userId = await _authService.GetUserIdAsync().ConfigureAwait(false);
            if (string.IsNullOrEmpty(userId))
            {
                _logger?.LogError("User not authenticated");
                return false;
            }

            // Run heavy processing on background thread
            return await Task.Run(async () =>
            {
                // Remove ImageUrl (not backing up avatars)
                var contactsToBackup = contacts.Select(c => new
                {
                    Id = c.Id.ToString(),
                    c.FirstName,
                    c.LastName,
                    c.PhoneNumber,
                    c.Email,
                    c.Address,
                    Birthday = c.Birthday?.ToString("o"),
                    CreatedDate = c.CreatedDate.ToString("o"),
                    UpdatedDate = c.UpdatedDate.ToString("o")
                }).ToList();

                var backupData = new
                {
                    userId = userId,
                    backupTime = DateTime.UtcNow.ToString("o"),
                    contactCount = contacts.Count,
                    deviceName = DeviceInfo.Name,
                    contacts = contactsToBackup
                };

                var firebaseClient = await GetAuthenticatedClientAsync().ConfigureAwait(false);
                await firebaseClient
                    .Child("contactBackups")
                    .Child(userId)
                    .PutAsync(backupData)
                    .ConfigureAwait(false);

                _logger?.LogInformation("Backup completed successfully");
                return true;
            }).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error during backup");
            return false;
        }
    }

    public async Task<List<ContactModel>?> RestoreContactsAsync()
    {
        try
        {
            var userId = await _authService.GetUserIdAsync().ConfigureAwait(false);
            if (string.IsNullOrEmpty(userId)) return null;
            return await Task.Run(async () =>
            {
                var firebaseClient = await GetAuthenticatedClientAsync().ConfigureAwait(false);
                var backup = await firebaseClient
                    .Child("contactBackups")
                    .Child(userId)
                    .OnceSingleAsync<BackupData>()
                    .ConfigureAwait(false);

                if (backup?.contacts == null) return null;

                return backup.contacts.Select(c => new ContactModel
                {
                    Id = MongoDB.Bson.ObjectId.Parse(c.Id),
                    FirstName = c.FirstName,
                    LastName = c.LastName,
                    PhoneNumber = c.PhoneNumber,
                    Email = c.Email ?? "",
                    Address = c.Address ?? "",
                    Birthday = !string.IsNullOrEmpty(c.Birthday) 
                        ? DateTimeOffset.Parse(c.Birthday) : null,
                    ImageUrl = "",
                    CreatedDate = DateTimeOffset.Parse(c.CreatedDate),
                    UpdatedDate = DateTimeOffset.Parse(c.UpdatedDate)
                }).ToList();
            }).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error during restore");
            return null;
        }
    }

    public async Task<DateTime?> GetLastBackupTimeAsync()
    {
        try
        {
            var userId = await _authService.GetUserIdAsync().ConfigureAwait(false);
            if (string.IsNullOrEmpty(userId)) return null;

            var firebaseClient = await GetAuthenticatedClientAsync().ConfigureAwait(false);
            var backup = await firebaseClient
                .Child("contactBackups")
                .Child(userId)
                .OnceSingleAsync<BackupData>()
                .ConfigureAwait(false);

            if (!string.IsNullOrEmpty(backup?.backupTime))
            {
                return DateTime.Parse(backup.backupTime).ToLocalTime();
            }
            return null;
        }
        catch { return null; }
    }

    public async Task<int> GetBackupCountAsync()
    {
        try
        {
            var userId = await _authService.GetUserIdAsync().ConfigureAwait(false);
            if (string.IsNullOrEmpty(userId)) return 0;

            var firebaseClient = await GetAuthenticatedClientAsync().ConfigureAwait(false);
            var backup = await firebaseClient
                .Child("contactBackups")
                .Child(userId)
                .OnceSingleAsync<BackupData>()
                .ConfigureAwait(false);

            return backup?.contactCount ?? 0;
        }
        catch { return 0; }
    }

    // Helper class for deserialization
    private class BackupData
    {
        public string? userId { get; set; }
        public string? backupTime { get; set; }
        public int contactCount { get; set; }
        public string? deviceName { get; set; }
        public List<BackupContact>? contacts { get; set; }
    }

    private class BackupContact
    {
        public string Id { get; set; } = "";
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string PhoneNumber { get; set; } = "";
        public string? Email { get; set; }
        public string? Address { get; set; }
        public string? Birthday { get; set; }
        public string CreatedDate { get; set; } = "";
        public string UpdatedDate { get; set; } = "";
    }
}
