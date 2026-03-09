using ContactsApp.Models;
using ContactsApp.Services;

namespace ContactsApp.Repositories;

public interface IWeatherRepository
{
    WeatherCacheDto? GetCachedWeather(string cacheKey);
    void SaveWeatherCache(string cacheKey, WeatherData weatherData);
    void ClearExpiredCache(int expirationMinutes);
    bool IsCacheValid(WeatherCacheDto cache, int expirationMinutes);
}
