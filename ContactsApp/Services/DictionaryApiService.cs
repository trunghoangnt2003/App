using System.Text.Json;
using ContactsApp.Models;
using Microsoft.Extensions.Logging;

namespace ContactsApp.Services;

/// <summary>
/// Dictionary API Service - Fetches word definitions from external dictionary API
/// Currently uses Free Dictionary API but can be swapped to any provider
/// </summary>
public class DictionaryApiService : IDictionaryApiService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<DictionaryApiService>? _logger;
    private const string BaseUrl = "https://api.dictionaryapi.dev/api/v2/entries/en";

    public DictionaryApiService(ILogger<DictionaryApiService>? logger = null)
    {
        _httpClient = new HttpClient();
        _logger = logger;
    }

    public async Task<DictionaryApiResponse?> LookupWordAsync(string word)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(word))
                return null;

            var url = $"{BaseUrl}/{word.ToLowerInvariant()}";
            _logger?.LogInformation("Fetching definition for word: {Word}", word);

            var response = await _httpClient.GetAsync(url);
            
            if (!response.IsSuccessStatusCode)
            {
                _logger?.LogWarning("Word not found in dictionary: {Word}", word);
                return null;
            }

            var json = await response.Content.ReadAsStringAsync();
            var results = JsonSerializer.Deserialize<List<DictionaryApiResponse>>(json);

            if (results != null && results.Any())
            {
                _logger?.LogInformation("Successfully fetched definition for: {Word}", word);
                return results.First();
            }

            return null;
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error looking up word: {Word}", word);
            return null;
        }
    }

    public async Task<string?> GetAudioUrlAsync(string word)
    {
        try
        {
            var result = await LookupWordAsync(word);
            
            if (result?.phonetics != null)
            {
                var audioPhonetic = result.phonetics
                    .FirstOrDefault(p => !string.IsNullOrEmpty(p.audio));
                
                return audioPhonetic?.audio;
            }

            return null;
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error getting audio URL for: {Word}", word);
            return null;
        }
    }
}
