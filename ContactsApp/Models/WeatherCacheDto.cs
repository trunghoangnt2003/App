namespace ContactsApp.Models;

/// <summary>
/// Plain C# class (not a Realm object) for transferring weather cache data
/// between layers. This avoids Realm lifecycle issues.
/// </summary>
public class WeatherCacheDto
{
    public string CacheKey { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public double Temperature { get; set; }
    public double FeelsLike { get; set; }
    public string Description { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
    public int Humidity { get; set; }
    public double WindSpeed { get; set; }
    public DateTimeOffset LastUpdated { get; set; }
}
