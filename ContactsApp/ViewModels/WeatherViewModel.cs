using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ContactsApp.Services;
using Microsoft.Extensions.Logging;

namespace ContactsApp.ViewModels;

public partial class WeatherViewModel : BaseViewModel
{
    private readonly IWeatherService _weatherService;
    private readonly ILogger<WeatherViewModel>? _logger;

    [ObservableProperty]
    private WeatherData? currentWeather;

    [ObservableProperty]
    private string locationText = "Getting location...";

    [ObservableProperty]
    private bool isLoadingWeather = false;

    [ObservableProperty]
    private DateTime? lastUpdated;

    [ObservableProperty]
    private string lastUpdatedText = string.Empty;

    private bool _hasLoadedOnce = false;

    public WeatherViewModel(IWeatherService weatherService, ILogger<WeatherViewModel>? logger = null)
    {
        _weatherService = weatherService ?? throw new ArgumentNullException(nameof(weatherService));
        _logger = logger;
    }

    public override async Task InitializeAsync()
    {
        // Try to load cached weather immediately
        if (!_hasLoadedOnce)
        {
            await TryLoadCachedWeatherAsync();

            // Then load fresh weather in background
            _ = Task.Run(async () => await LoadWeatherAsync());
        }
    }

    private async Task TryLoadCachedWeatherAsync()
    {
        try
        {
            // Check if we have saved location from previous session
            var lastLat = Preferences.Get("LastWeatherLat", double.NaN);
            var lastLon = Preferences.Get("LastWeatherLon", double.NaN);
            var lastCity = Preferences.Get("LastWeatherCity", string.Empty);

            if (!double.IsNaN(lastLat) && !double.IsNaN(lastLon))
            {
                _logger?.LogInformation("Loading cached weather for last location: {Lat}, {Lon}", lastLat, lastLon);

                // This will return cache instantly if available
                var weather = await _weatherService.GetWeatherByLocationAsync(lastLat, lastLon);

                if (weather != null)
                {
                    CurrentWeather = weather;
                    LocationText = $"{weather.City}, {weather.Country}";
                    LastUpdated = DateTime.Now;
                    UpdateLastUpdatedText();

                    _logger?.LogInformation("Cached weather displayed instantly for {City}", weather.City);
                }
            }
            else if (!string.IsNullOrEmpty(lastCity))
            {
                _logger?.LogInformation("Loading cached weather for last city: {City}", lastCity);

                var weather = await _weatherService.GetWeatherByCityAsync(lastCity);

                if (weather != null)
                {
                    CurrentWeather = weather;
                    LocationText = $"{weather.City}, {weather.Country}";
                    LastUpdated = DateTime.Now;
                    UpdateLastUpdatedText();

                    _logger?.LogInformation("Cached weather displayed instantly for {City}", weather.City);
                }
            }
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error loading cached weather");
        }
    }

    [RelayCommand]
    private async Task LoadWeatherAsync()
    {
        try
        {
            IsLoadingWeather = true;
            ClearError();
            LocationText = "Getting location...";

            _logger?.LogInformation("Getting current location");

            // Request location permission
            var status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();

            if (status != PermissionStatus.Granted)
            {
                ShowError("Location permission denied");
                LocationText = "Location permission denied";
                return;
            }

            // Get current location
            var location = await Geolocation.GetLocationAsync(new GeolocationRequest
            {
                DesiredAccuracy = GeolocationAccuracy.Medium,
                Timeout = TimeSpan.FromSeconds(10)
            });

            if (location == null)
            {
                ShowError("Unable to get location");
                LocationText = "Unable to get location";
                return;
            }

            _logger?.LogInformation("Location obtained: {Lat}, {Lon}", location.Latitude, location.Longitude);

            // Get city name from coordinates using reverse geocoding
            try
            {
                var placemarks = await Geocoding.Default.GetPlacemarksAsync(location.Latitude, location.Longitude);
                var placemark = placemarks?.FirstOrDefault();
                if (placemark != null)
                {
                    LocationText = $"{placemark.Locality ?? placemark.SubAdminArea ?? "Unknown"}, {placemark.CountryCode}";
                }
                else
                {
                    LocationText = "Loading weather...";
                }
            }
            catch
            {
                LocationText = "Loading weather...";
            }

            // Get weather data (service will return cache instantly if available)
            var weather = await _weatherService.GetWeatherByLocationAsync(location.Latitude, location.Longitude);

            if (weather != null)
            {
                CurrentWeather = weather;
                LocationText = $"{weather.City}, {weather.Country}";
                LastUpdated = DateTime.Now;
                UpdateLastUpdatedText();
                _hasLoadedOnce = true;

                // Save location for next time
                Preferences.Set("LastWeatherLat", location.Latitude);
                Preferences.Set("LastWeatherLon", location.Longitude);
                Preferences.Set("LastWeatherCity", weather.City);

                _logger?.LogInformation("Weather loaded for {City}", weather.City);

                // Stop loading immediately after cache is displayed
                IsLoadingWeather = false;
            }
            else
            {
                ShowError("Unable to load weather data");
            }
        }
        catch (PermissionException pex)
        {
            _logger?.LogError(pex, "Permission error");
            ShowError("Location permission is required");
            LocationText = "Permission denied";
        }
        catch (FeatureNotSupportedException fnsEx)
        {
            _logger?.LogError(fnsEx, "Feature not supported");
            ShowError("Location not supported on this device");
            LocationText = "Not supported";
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error loading weather");
            ShowError("Error loading weather: " + ex.Message);
            LocationText = "Error getting weather";
        }
        finally
        {
            IsLoadingWeather = false;
        }
    }

    [RelayCommand]
    private async Task SearchCityAsync(string city)
    {
        if (string.IsNullOrWhiteSpace(city))
            return;

        try
        {
            IsLoadingWeather = true;
            ClearError();

            _logger?.LogInformation("Searching weather for city: {City}", city);

            var weather = await _weatherService.GetWeatherByCityAsync(city);

            if (weather != null)
            {
                CurrentWeather = weather;
                LocationText = $"{weather.City}, {weather.Country}";
                LastUpdated = DateTime.Now;
                UpdateLastUpdatedText();
                _hasLoadedOnce = true;

                // Save city for next time
                Preferences.Set("LastWeatherCity", weather.City);
                Preferences.Set("LastWeatherLat", double.NaN); // Clear location
                Preferences.Set("LastWeatherLon", double.NaN);

                _logger?.LogInformation("Weather loaded for {City}", weather.City);
            }
            else
            {
                ShowError($"City '{city}' not found");
            }
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error searching city weather");
            ShowError("Error loading weather: " + ex.Message);
        }
        finally
        {
            IsLoadingWeather = false;
        }
    }

    private void UpdateLastUpdatedText()
    {
        if (LastUpdated.HasValue)
        {
            var timeAgo = DateTime.Now - LastUpdated.Value;
            if (timeAgo.TotalMinutes < 1)
                LastUpdatedText = "Just now";
            else if (timeAgo.TotalMinutes < 60)
                LastUpdatedText = $"{(int)timeAgo.TotalMinutes} minutes ago";
            else if (timeAgo.TotalHours < 24)
                LastUpdatedText = $"{(int)timeAgo.TotalHours} hours ago";
            else
                LastUpdatedText = LastUpdated.Value.ToString("MMM dd, HH:mm");
        }
        else
        {
            LastUpdatedText = string.Empty;
        }
    }
}
