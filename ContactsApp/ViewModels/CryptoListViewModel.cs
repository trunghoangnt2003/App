using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ContactsApp.Models;
using ContactsApp.Services;
using Microsoft.Extensions.Logging;

namespace ContactsApp.ViewModels;

public partial class CryptoListViewModel : BaseViewModel
{
    private readonly ICryptoService _binanceService;
    private readonly ILogger<CryptoListViewModel>? _logger;

    [ObservableProperty]
    private ObservableCollection<CryptoCurrencyDto> _cryptocurrencies = new();

    [ObservableProperty]
    private ObservableCollection<CryptoCurrencyDto> _filteredCryptocurrencies = new();

    [ObservableProperty]
    private string searchText = string.Empty;

    [ObservableProperty]
    private string _sortBy = "volume";

    [ObservableProperty]
    private bool _isRefreshing;

    [ObservableProperty]
    private DateTimeOffset _lastUpdated;

    public CryptoListViewModel(ICryptoService binanceService, ILogger<CryptoListViewModel>? logger = null)
    {
        _binanceService = binanceService;
        _logger = logger;
    }

    public override async Task InitializeAsync()
    {
        await LoadCryptocurrenciesAsync();
    }

    [RelayCommand]
    private async Task LoadCryptocurrenciesAsync()
    {
        if (IsBusy) return;

        try
        {
            IsBusy = true;
            IsLoading = true;
            Error = string.Empty;

            _logger?.LogInformation("Loading cryptocurrencies from Binance");

            var cryptos = await _binanceService.GetTop24hrTickersAsync(100);

            Cryptocurrencies.Clear();
            foreach (var crypto in cryptos)
            {
                Cryptocurrencies.Add(crypto);
            }

            ApplyFilter();
            ApplySorting();
            LastUpdated = DateTimeOffset.Now;

            _logger?.LogInformation("Loaded {Count} cryptocurrencies", cryptos.Count);
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error loading cryptocurrencies");
            Error = "Failed to load cryptocurrencies. Please try again.";
        }
        finally
        {
            IsBusy = false;
            IsLoading = false;
            IsRefreshing = false;
        }
    }

    [RelayCommand]
    private async Task RefreshAsync()
    {
        IsRefreshing = true;
        await LoadCryptocurrenciesAsync();
    }

    [RelayCommand]
    private async Task SearchAsync()
    {
        ApplyFilter();
    }

    [RelayCommand]
    private async Task ChangeSortAsync(string sortOption)
    {
        if (SortBy == sortOption) return;

        SortBy = sortOption;
        ApplySorting();
    }

    [RelayCommand]
    private async Task SelectCryptoAsync(CryptoCurrencyDto crypto)
    {
        if (crypto == null) return;

        try
        {
            var symbol = $"{crypto.Symbol}USDT";
            var navigationParameter = new Dictionary<string, object>
            {
                { "Symbol", symbol }
            };

            await Shell.Current.GoToAsync("cryptodetail", navigationParameter);
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error navigating to crypto detail");
            await Shell.Current.DisplayAlert("Error", "Failed to open crypto details", "OK");
        }
    }

    private void ApplyFilter()
    {
        FilteredCryptocurrencies.Clear();

        var filtered = string.IsNullOrWhiteSpace(SearchText)
            ? Cryptocurrencies
            : Cryptocurrencies.Where(c =>
                c.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                c.Symbol.Contains(SearchText, StringComparison.OrdinalIgnoreCase));

        foreach (var crypto in filtered)
        {
            FilteredCryptocurrencies.Add(crypto);
        }

        ApplySorting();
    }

    private void ApplySorting()
    {
        var sorted = SortBy.ToLower() switch
        {
            "volume" => FilteredCryptocurrencies.OrderByDescending(c => c.Volume24h).ToList(),
            "percent_change" => FilteredCryptocurrencies.OrderByDescending(c => c.PercentChange24h).ToList(),
            "market_cap" => FilteredCryptocurrencies.OrderByDescending(c => c.MarketCap).ToList(),
            "price" => FilteredCryptocurrencies.OrderByDescending(c => c.Price).ToList(),
            _ => FilteredCryptocurrencies.OrderByDescending(c => c.Volume24h).ToList()
        };

        FilteredCryptocurrencies.Clear();
        foreach (var crypto in sorted)
        {
            FilteredCryptocurrencies.Add(crypto);
        }
    }

    partial void OnSearchTextChanged(string value)
    {
        if (!string.IsNullOrWhiteSpace(value))
        {
            ApplyFilter();
        }
    }
}
