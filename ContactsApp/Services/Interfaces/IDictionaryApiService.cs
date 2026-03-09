using ContactsApp.Models;

namespace ContactsApp.Services;

public interface IDictionaryApiService
{
    Task<DictionaryApiResponse?> LookupWordAsync(string word);
    Task<string?> GetAudioUrlAsync(string word);
}
