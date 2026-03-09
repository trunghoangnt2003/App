using System.Text.Json;
using ContactsApp.Models;
using ContactsApp.Repositories;
using Microsoft.Extensions.Logging;

namespace ContactsApp.Services;

public class WeatherService : IWeatherService
{
    private readonly string _apiKey;
    private readonly string _baseUrl;
    private readonly HttpClient _httpClient;
    private readonly ILogger<WeatherService>? _logger;
    private readonly IWeatherRepository _weatherRepository;
    private const int CacheExpirationMinutes = 30;

    public WeatherService(
        IConfigurationService configService, 
        IWeatherRepository weatherRepository,
        ILogger<WeatherService>? logger = null)
    {
        _apiKey = configService.GetWeatherApiKey();
        _baseUrl = configService.GetWeatherBaseUrl();
        _weatherRepository = weatherRepository;
        _httpClient = new HttpClient();
        _logger = logger;

        _logger?.LogInformation("WeatherService initialized with BaseUrl: {BaseUrl}", _baseUrl);
    }

    public async Task<WeatherData?> GetWeatherByLocationAsync(double latitude, double longitude)
    {
        try
        {
            var cacheKey = $"lat_{latitude:F2}_lon_{longitude:F2}";

            // Try to get from cache first
            var cachedWeather = _weatherRepository.GetCachedWeather(cacheKey);
            if (cachedWeather != null && _weatherRepository.IsCacheValid(cachedWeather, CacheExpirationMinutes))
            {
                _logger?.LogInformation("Returning cached weather for location: {Lat}, {Lon}", latitude, longitude);

                // Update in background
                _ = Task.Run(async () => await FetchAndCacheWeatherByLocationAsync(latitude, longitude, cacheKey));

                return ConvertToWeatherData(cachedWeather);
            }

            // No valid cache, fetch from API
            return await FetchAndCacheWeatherByLocationAsync(latitude, longitude, cacheKey);
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error fetching weather by location");
            return null;
        }
    }

    public async Task<WeatherData?> GetWeatherByCityAsync(string city)
    {
        try
        {
            var cacheKey = $"city_{city.ToLowerInvariant()}";

            // Try to get from cache first
            var cachedWeather = _weatherRepository.GetCachedWeather(cacheKey);
            if (cachedWeather != null && _weatherRepository.IsCacheValid(cachedWeather, CacheExpirationMinutes))
            {
                _logger?.LogInformation("Returning cached weather for city: {City}", city);

                // Update in background
                _ = Task.Run(async () => await FetchAndCacheWeatherByCityAsync(city, cacheKey));

                return ConvertToWeatherData(cachedWeather);
            }

            // No valid cache, fetch from API
            return await FetchAndCacheWeatherByCityAsync(city, cacheKey);
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error fetching weather by city");
            return null;
        }
    }

    private async Task<WeatherData?> FetchAndCacheWeatherByLocationAsync(double latitude, double longitude, string cacheKey)
    {
        try
        {
            var url = $"{_baseUrl}?lat={latitude}&lon={longitude}&appid={_apiKey}&units=metric";
            _logger?.LogInformation("Fetching fresh weather for location: {Lat}, {Lon}", latitude, longitude);

            var response = await _httpClient.GetAsync(url).ConfigureAwait(false);
            if (!response.IsSuccessStatusCode)
            {
                _logger?.LogError("Weather API error: {StatusCode}", response.StatusCode);
                return null;
            }

            var json = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            var weatherData = ParseWeatherResponse(json);

            if (weatherData != null)
            {
                _weatherRepository.SaveWeatherCache(cacheKey, weatherData);
            }

            return weatherData;
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error in FetchAndCacheWeatherByLocationAsync");
            return null;
        }
    }

    private async Task<WeatherData?> FetchAndCacheWeatherByCityAsync(string city, string cacheKey)
    {
        try
        {
            var url = $"{_baseUrl}?q={city}&appid={_apiKey}&units=metric";
            _logger?.LogInformation("Fetching fresh weather for city: {City}", city);

            var response = await _httpClient.GetAsync(url).ConfigureAwait(false);
            if (!response.IsSuccessStatusCode)
            {
                _logger?.LogError("Weather API error: {StatusCode}", response.StatusCode);
                return null;
            }

            var json = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            var weatherData = ParseWeatherResponse(json);

            if (weatherData != null)
            {
                _weatherRepository.SaveWeatherCache(cacheKey, weatherData);
            }

            return weatherData;
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error in FetchAndCacheWeatherByCityAsync");
            return null;
        }
    }

    private WeatherData ConvertToWeatherData(WeatherCacheDto cache)
    {
        return new WeatherData
        {
            City = cache.City,
            Country = cache.Country,
            Temperature = cache.Temperature,
            FeelsLike = cache.FeelsLike,
            Description = cache.Description,
            Icon = cache.Icon,
            Humidity = cache.Humidity,
            WindSpeed = cache.WindSpeed,
            DateTime = cache.LastUpdated.DateTime
        };
    }

    private WeatherData? ParseWeatherResponse(string json)
    {
        try
        {
            var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            var weatherData = new WeatherData
            {
                City = root.GetProperty("name").GetString() ?? "",
                Country = root.GetProperty("sys").GetProperty("country").GetString() ?? "",
                Temperature = root.GetProperty("main").GetProperty("temp").GetDouble(),
                FeelsLike = root.GetProperty("main").GetProperty("feels_like").GetDouble(),
                Humidity = root.GetProperty("main").GetProperty("humidity").GetInt32(),
                WindSpeed = root.GetProperty("wind").GetProperty("speed").GetDouble(),
                Description = root.GetProperty("weather")[0].GetProperty("description").GetString() ?? "",
                Icon = root.GetProperty("weather")[0].GetProperty("icon").GetString() ?? "",
                DateTime = DateTime.Now
            };

            return weatherData;
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error parsing weather response");
            return null;
        }
    }
}
