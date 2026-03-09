using ContactsApp.Models;

namespace ContactsApp.Services;

public interface ICloudSyncService
{
    Task<bool> BackupContactsAsync(List<ContactModel> contacts);
    Task<List<ContactModel>?> RestoreContactsAsync();
    Task<DateTime?> GetLastBackupTimeAsync();
    Task<int> GetBackupCountAsync();
}

public class BackupInfo
{
    public DateTime BackupTime { get; set; }
    public int ContactCount { get; set; }
    public string DeviceName { get; set; } = string.Empty;
}
