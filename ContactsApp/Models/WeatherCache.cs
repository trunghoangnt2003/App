using MongoDB.Bson;
using Realms;

namespace ContactsApp.Models;

public class WeatherCache : RealmObject
{
    [PrimaryKey]
    public ObjectId Id { get; set; } = ObjectId.GenerateNewId();
    
    public string CacheKey { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public double Temperature { get; set; }
    public double FeelsLike { get; set; }
    public string Description { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
    public int Humidity { get; set; }
    public double WindSpeed { get; set; }
    public DateTimeOffset CachedAt { get; set; } = DateTimeOffset.Now;
    public DateTimeOffset LastUpdated { get; set; } = DateTimeOffset.Now;
}
