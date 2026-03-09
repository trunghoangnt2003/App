namespace ContactsApp.Services;

public interface IWeatherService
{
    Task<WeatherData?> GetWeatherByLocationAsync(double latitude, double longitude);
    Task<WeatherData?> GetWeatherByCityAsync(string city);
}

public class WeatherData
{
    public string City { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public double Temperature { get; set; }
    public double FeelsLike { get; set; }
    public string Description { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
    public int Humidity { get; set; }
    public double WindSpeed { get; set; }
    public DateTime DateTime { get; set; }
    
    public string TemperatureDisplay => $"{Temperature:F1}°C";
    public string FeelsLikeDisplay => $"Feels like {FeelsLike:F1}°C";
    public string HumidityDisplay => $"{Humidity}%";
    public string WindSpeedDisplay => $"{WindSpeed:F1} m/s";
}
