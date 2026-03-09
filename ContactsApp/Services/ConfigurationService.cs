using System.Reflection;
using System.Text.Json;

namespace ContactsApp.Services;

public interface IConfigurationService
{
    string GetWeatherApiKey();
    string GetWeatherBaseUrl();
    string GetFirebaseApiKey();
    string GetFirebaseAuthDomain();
    string GetGeminiApiKey();
    string GetFirebaseDatabaseUrl();
    string GetNewsApiKey();
    string GetNewsBaseUrl();
    string GetCoinMarketCapApiKey();
}

public class ConfigurationService : IConfigurationService
{
    private readonly Dictionary<string, JsonElement> _config;

    public ConfigurationService()
    {
        _config = new Dictionary<string, JsonElement>();
        LoadConfiguration();
    }

    private void LoadConfiguration()
    {
        try
        {
            var assembly = Assembly.GetExecutingAssembly();
            var resourceName = "ContactsApp.appsettings.json";

            using var stream = assembly.GetManifestResourceStream(resourceName);
            if (stream == null)
            {
                throw new FileNotFoundException($"Embedded resource '{resourceName}' not found");
            }

            using var reader = new StreamReader(stream);
            var json = reader.ReadToEnd();
            
            var doc = JsonDocument.Parse(json);
            
            // Parse nested structure
            foreach (var property in doc.RootElement.EnumerateObject())
            {
                _config[property.Name] = property.Value.Clone();
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error loading configuration: {ex.Message}");
        }
    }

    public string GetWeatherApiKey()
    {
        try
        {
            if (_config.TryGetValue("Weather", out var weatherSection))
            {
                if (weatherSection.TryGetProperty("ApiKey", out var apiKey))
                {
                    return apiKey.GetString() ?? string.Empty;
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error getting API key: {ex.Message}");
        }
        
        return string.Empty;
    }
    public string GetFirebaseApiKey()
    {
        try
        {
            if (_config.TryGetValue("Firebase", out var weatherSection))
            {
                if (weatherSection.TryGetProperty("ApiKey", out var apiKey))
                {
                    return apiKey.GetString() ?? string.Empty;
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error getting API key: {ex.Message}");
        }

        return string.Empty;
    }
    public string GetFirebaseAuthDomain()
    {
        try
        {
            if (_config.TryGetValue("Firebase", out var weatherSection))
            {
                if (weatherSection.TryGetProperty("AuthDomain", out var apiKey))
                {
                    return apiKey.GetString() ?? string.Empty;
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error getting API key: {ex.Message}");
        }

        return string.Empty;
    }
    public string GetFirebaseDatabaseUrl()
    {
        try
        {
            if (_config.TryGetValue("Firebase", out var weatherSection))
            {
                if (weatherSection.TryGetProperty("FirebaseDatabaseUrl", out var apiKey))
                {
                    return apiKey.GetString() ?? string.Empty;
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error getting API key: {ex.Message}");
        }

        return string.Empty;
    }

    public string GetWeatherBaseUrl()
    {
        try
        {
            if (_config.TryGetValue("Weather", out var weatherSection))
            {
                if (weatherSection.TryGetProperty("BaseUrl", out var baseUrl))
                {
                    return baseUrl.GetString() ?? "https://api.openweathermap.org/data/2.5/weather";
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error getting base URL: {ex.Message}");
        }

        return "https://api.openweathermap.org/data/2.5/weather";
    }

    public string GetGeminiApiKey()
    {
        try
        {
            if (_config.TryGetValue("Gemini", out var geminiSection))
            {
                if (geminiSection.TryGetProperty("ApiKey", out var apiKey))
                {
                    return apiKey.GetString() ?? string.Empty;
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error getting Gemini API key: {ex.Message}");
        }

        return string.Empty;
    }

    public string GetNewsApiKey()
    {
        try
        {
            if (_config.TryGetValue("News", out var weatherSection))
            {
                if (weatherSection.TryGetProperty("ApiKey", out var apiKey))
                {
                    return apiKey.GetString() ?? string.Empty;
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error getting API key: {ex.Message}");
        }

        return string.Empty;
    }

    public string GetNewsBaseUrl()
    {
        try
        {
            if (_config.TryGetValue("News", out var weatherSection))
            {
                if (weatherSection.TryGetProperty("BaseUrl", out var apiKey))
                {
                    return apiKey.GetString() ?? string.Empty;
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error getting API key: {ex.Message}");
        }

        return string.Empty;
    }
    public string GetCoinMarketCapApiKey()
    {
        try
        {
            if (_config.TryGetValue("CoinMarketCap", out var weatherSection))
            {
                if (weatherSection.TryGetProperty("ApiKey", out var apiKey))
                {
                    return apiKey.GetString() ?? string.Empty;
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error getting API key: {ex.Message}");
        }

        return string.Empty;
    }
}
