using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ContactsApp.Models;
using ContactsApp.Services;
using Microsoft.Extensions.Logging;

namespace ContactsApp.ViewModels;

[QueryProperty(nameof(Symbol), "Symbol")]
public partial class CryptoDetailViewModel : BaseViewModel
{
    private readonly ICryptoService _binanceService;
    private readonly ILogger<CryptoDetailViewModel>? _logger;

    [ObservableProperty]
    private CryptoCurrencyDto? _cryptocurrency;

    [ObservableProperty]
    private string _symbol = "BTCUSDT";

    [ObservableProperty]
    private bool _isRefreshing;

    [ObservableProperty]
    private ObservableCollection<CryptoPricePoint> _priceHistory = new();

    [ObservableProperty]
    private string _selectedTimeframe = "1h";

    [ObservableProperty]
    private bool _isRealtimeEnabled = true;

    private CancellationTokenSource? _webSocketCts;

    public CryptoDetailViewModel(ICryptoService binanceService, ILogger<CryptoDetailViewModel>? logger = null)
    {
        _binanceService = binanceService;
        _logger = logger;
    }

    public override async Task InitializeAsync()
    {
        await LoadCryptoDetailsAsync();
        await LoadPriceHistoryAsync();

        if (IsRealtimeEnabled)
        {
            StartRealtimeUpdates();
        }
    }

    [RelayCommand]
    private async Task LoadCryptoDetailsAsync()
    {
        if (string.IsNullOrEmpty(Symbol)) return;

        try
        {
            IsBusy = true;
            IsLoading = true;
            Error = string.Empty;

            _logger?.LogInformation("Loading cryptocurrency details for Symbol: {Symbol}", Symbol);

            var crypto = await _binanceService.Get24hrTickerAsync(Symbol);

            if (crypto != null)
            {
                Cryptocurrency = crypto;
                _logger?.LogInformation("Loaded cryptocurrency: {Name}", crypto.Name);
            }
            else
            {
                Error = "Cryptocurrency not found";
            }
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error loading cryptocurrency details");
            Error = "Failed to load cryptocurrency details. Please try again.";
        }
        finally
        {
            IsBusy = false;
            IsLoading = false;
            IsRefreshing = false;
        }
    }

    [RelayCommand]
    private async Task LoadPriceHistoryAsync()
    {
        if (string.IsNullOrEmpty(Symbol)) return;

        try
        {
            var interval = SelectedTimeframe;
            var limit = interval switch
            {
                "1m" => 60,
                "5m" => 288,
                "15m" => 96,
                "1h" => 24,
                "4h" => 42,
                "1d" => 30,
                _ => 24
            };

            var klines = await _binanceService.GetKlinesAsync(Symbol, interval, limit);

            PriceHistory.Clear();
            foreach (var kline in klines)
            {
                PriceHistory.Add(kline);
            }

            _logger?.LogInformation("Loaded {Count} price history points for {Symbol}", PriceHistory.Count, Symbol);
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error loading price history");
        }
    }

    [RelayCommand]
    private async Task ChangeTimeframeAsync(string timeframe)
    {
        if (SelectedTimeframe == timeframe) return;

        SelectedTimeframe = timeframe;
        await LoadPriceHistoryAsync();

        // Restart realtime with new timeframe
        if (IsRealtimeEnabled)
        {
            StopRealtimeUpdates();
            StartRealtimeUpdates();
        }
    }

    [RelayCommand]
    private void ToggleRealtime()
    {
        IsRealtimeEnabled = !IsRealtimeEnabled;

        if (IsRealtimeEnabled)
        {
            StartRealtimeUpdates();
        }
        else
        {
            StopRealtimeUpdates();
        }
    }

    [RelayCommand]
    private async Task RefreshAsync()
    {
        IsRefreshing = true;
        await LoadCryptoDetailsAsync();
        await LoadPriceHistoryAsync();
    }

    [RelayCommand]
    private async Task OpenBinanceAsync()
    {
        if (Cryptocurrency == null) return;

        try
        {
            var baseSymbol = Symbol.Replace("USDT", "").Replace("BUSD", "");
            var url = $"https://www.binance.com/en/trade/{baseSymbol}_USDT";
            await Browser.OpenAsync(url, BrowserLaunchMode.SystemPreferred);
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error opening Binance");
            await Shell.Current.DisplayAlert("Error", "Failed to open browser", "OK");
        }
    }

    private void StartRealtimeUpdates()
    {
        if (string.IsNullOrEmpty(Symbol)) return;

        StopRealtimeUpdates();
        _webSocketCts = new CancellationTokenSource();

        // Start price stream for realtime price updates
        _ = Task.Run(async () =>
        {
            try
            {
                await _binanceService.StartPriceStreamAsync(Symbol, price =>
                {
                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        if (Cryptocurrency != null)
                        {
                            Cryptocurrency.Price = price;
                            OnPropertyChanged(nameof(Cryptocurrency));
                        }
                    });
                }, _webSocketCts.Token);
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error in price stream");
            }
        });

        _ = Task.Run(async () =>
        {
            try
            {
                await _binanceService.StartKlineStreamAsync(Symbol, SelectedTimeframe, kline =>
                {
                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        try
                        {
                            // Find existing kline with same timestamp
                            var existingIndex = -1;
                            for (int i = PriceHistory.Count - 1; i >= 0; i--)
                            {
                                if (PriceHistory[i].Timestamp == kline.Timestamp)
                                {
                                    existingIndex = i;
                                    break;
                                }
                            }

                            if (existingIndex >= 0)
                            {
                                // Remove old and insert updated kline
                                PriceHistory.RemoveAt(existingIndex);
                                PriceHistory.Insert(existingIndex, kline);
                            }
                            else
                            {
                                // Add new kline
                                PriceHistory.Add(kline);

                                // Keep only recent data (limit to 100 candles)
                                while (PriceHistory.Count > 100)
                                {
                                    PriceHistory.RemoveAt(0);
                                }
                            }

                            _logger?.LogDebug("Updated kline: {Timestamp} O:{Open} H:{High} L:{Low} C:{Close}", 
                                kline.Timestamp, kline.Open, kline.High, kline.Low, kline.Close);
                        }
                        catch (Exception ex)
                        {
                            _logger?.LogError(ex, "Error updating price history");
                        }
                    });
                }, _webSocketCts.Token);
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error in kline stream");
            }
        });

        _logger?.LogInformation("Started realtime updates for {Symbol} with {Timeframe} timeframe", Symbol, SelectedTimeframe);
    }

    private void StopRealtimeUpdates()
    {
        _webSocketCts?.Cancel();
        _webSocketCts?.Dispose();
        _webSocketCts = null;
        _logger?.LogInformation("Stopped realtime updates");
    }

    public override void Cleanup()
    {
        base.Cleanup();
        StopRealtimeUpdates();
    }

    partial void OnSymbolChanged(string value)
    {
        if (!string.IsNullOrEmpty(value))
        {
            _ = LoadCryptoDetailsAsync();
        }
    }
}
