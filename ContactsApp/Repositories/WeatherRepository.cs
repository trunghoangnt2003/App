using ContactsApp.Models;
using ContactsApp.Services;
using Microsoft.Extensions.Logging;

namespace ContactsApp.Repositories;

public class WeatherRepository : IWeatherRepository
{
    private readonly IRealmDatabase _realmDatabase;
    private readonly ILogger<WeatherRepository>? _logger;

    public WeatherRepository(IRealmDatabase realmDatabase, ILogger<WeatherRepository>? logger = null)
    {
        _realmDatabase = realmDatabase;
        _logger = logger;
    }

    public WeatherCacheDto? GetCachedWeather(string cacheKey)
    {
        try
        {
            using var realm = _realmDatabase.GetRealm();
            var cached = realm.All<WeatherCache>()
                .FirstOrDefault(w => w.CacheKey == cacheKey);

            if (cached != null)
            {
                _logger?.LogInformation("Found cached weather for key: {CacheKey}", cacheKey);
                return new WeatherCacheDto
                {
                    CacheKey = cached.CacheKey,
                    City = cached.City,
                    Country = cached.Country,
                    Temperature = cached.Temperature,
                    FeelsLike = cached.FeelsLike,
                    Description = cached.Description,
                    Icon = cached.Icon,
                    Humidity = cached.Humidity,
                    WindSpeed = cached.WindSpeed,
                    LastUpdated = cached.LastUpdated
                };
            }

            return null;
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error getting cached weather for key: {CacheKey}", cacheKey);
            return null;
        }
    }

    public void SaveWeatherCache(string cacheKey, WeatherData weatherData)
    {
        try
        {
            using var realm = _realmDatabase.GetRealm();

            realm.Write(() =>
            {
                // Delete old cache for this key
                var oldCache = realm.All<WeatherCache>()
                    .FirstOrDefault(w => w.CacheKey == cacheKey);
                if (oldCache != null)
                {
                    realm.Remove(oldCache);
                }

                // Add new cache
                var cache = new WeatherCache
                {
                    CacheKey = cacheKey,
                    City = weatherData.City,
                    Country = weatherData.Country,
                    Temperature = weatherData.Temperature,
                    FeelsLike = weatherData.FeelsLike,
                    Description = weatherData.Description,
                    Icon = weatherData.Icon,
                    Humidity = weatherData.Humidity,
                    WindSpeed = weatherData.WindSpeed,
                    CachedAt = DateTimeOffset.Now,
                    LastUpdated = DateTimeOffset.Now
                };

                realm.Add(cache);
            });

            _logger?.LogInformation("Weather cached successfully for key: {CacheKey}", cacheKey);
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error saving weather cache for key: {CacheKey}", cacheKey);
        }
    }

    public void ClearExpiredCache(int expirationMinutes)
    {
        try
        {
            using var realm = _realmDatabase.GetRealm();

            var expirationDate = DateTimeOffset.Now.AddMinutes(-expirationMinutes);
            var expiredCaches = realm.All<WeatherCache>()
                .Where(w => w.LastUpdated < expirationDate)
                .ToList();

            if (expiredCaches.Any())
            {
                realm.Write(() =>
                {
                    foreach (var cache in expiredCaches)
                    {
                        realm.Remove(cache);
                    }
                });

                _logger?.LogInformation("Cleared {Count} expired weather caches", expiredCaches.Count);
            }
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error clearing expired weather caches");
        }
    }

    public bool IsCacheValid(WeatherCacheDto cache, int expirationMinutes)
    {
        var age = DateTimeOffset.Now - cache.LastUpdated;
        var isValid = age.TotalMinutes < expirationMinutes;

        _logger?.LogInformation(
            "Cache for {CacheKey} is {Status} (Age: {Minutes:F1} minutes)",
            cache.CacheKey,
            isValid ? "VALID" : "EXPIRED",
            age.TotalMinutes);

        return isValid;
    }
}
