using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using ContactsApp.Models;
using Microsoft.Extensions.Logging;

namespace ContactsApp.Services;


public class CryptoService : ICryptoService
{
    private readonly ILogger<CryptoService>? _logger;
    private readonly HttpClient _httpClient;
    private const string BaseUrl = "https://api.binance.com/api/v3";
    private const string WsBaseUrl = "wss://stream.binance.com:9443/ws";
    
    private readonly List<ClientWebSocket> _activeWebSockets = new();
    private readonly SemaphoreSlim _webSocketLock = new(1, 1);

    public CryptoService(ILogger<CryptoService>? logger = null)
    {
        _logger = logger;
        _httpClient = new HttpClient();
        _httpClient.DefaultRequestHeaders.Add("User-Agent", "ContactsApp/1.0");
    }

    public async Task<List<CryptoCurrencyDto>> GetTop24hrTickersAsync(int limit = 100)
    {
        try
        {
            var url = $"{BaseUrl}/ticker/24hr";
            _logger?.LogInformation("Fetching 24hr tickers from: {Url}", url);

            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            var tickers = JsonSerializer.Deserialize<List<Ticker24hr>>(content, new JsonSerializerOptions 
            { 
                PropertyNameCaseInsensitive = true 
            });

            if (tickers == null) return new List<CryptoCurrencyDto>();

            var cryptos = tickers
                .Where(t => t.Symbol.EndsWith("USDT") && !t.Symbol.Contains("UP") && !t.Symbol.Contains("DOWN"))
                .Select((t, index) => ConvertToCryptoDto(t, index + 1))
                .OrderByDescending(c => c.Volume24h)
                .Take(limit)
                .ToList();

            _logger?.LogInformation("Fetched {Count} cryptocurrencies from Binance", cryptos.Count);
            return cryptos;
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error fetching 24hr tickers from Binance");
            throw;
        }
    }

    public async Task<CryptoCurrencyDto?> Get24hrTickerAsync(string symbol)
    {
        try
        {
            var url = $"{BaseUrl}/ticker/24hr?symbol={symbol.ToUpper()}";
            _logger?.LogInformation("Fetching 24hr ticker for {Symbol}", symbol);

            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            var ticker = JsonSerializer.Deserialize<Ticker24hr>(content, new JsonSerializerOptions 
            { 
                PropertyNameCaseInsensitive = true 
            });

            if (ticker == null) return null;

            return ConvertToCryptoDto(ticker, 0);
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error fetching 24hr ticker for {Symbol}", symbol);
            return null;
        }
    }

    public async Task<List<CryptoPricePoint>> GetKlinesAsync(string symbol, string interval = "1h", int limit = 24)
    {
        try
        {
            var url = $"{BaseUrl}/klines?symbol={symbol.ToUpper()}&interval={interval}&limit={limit}";
            _logger?.LogInformation("Fetching klines for {Symbol}", symbol);

            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            var klines = JsonSerializer.Deserialize<List<List<JsonElement>>>(content);

            if (klines == null) return new List<CryptoPricePoint>();

            var pricePoints = klines.Select(k => new CryptoPricePoint
            {
                Timestamp = DateTimeOffset.FromUnixTimeMilliseconds(k[0].GetInt64()).DateTime,
                Open = double.Parse(k[1].GetString() ?? "0"),
                High = double.Parse(k[2].GetString() ?? "0"),
                Low = double.Parse(k[3].GetString() ?? "0"),
                Close = double.Parse(k[4].GetString() ?? "0"),
                Volume = double.Parse(k[5].GetString() ?? "0")
            }).ToList();

            _logger?.LogInformation("Fetched {Count} klines for {Symbol}", pricePoints.Count, symbol);
            return pricePoints;
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error fetching klines for {Symbol}", symbol);
            return new List<CryptoPricePoint>();
        }
    }

    public async Task StartPriceStreamAsync(string symbol, Action<double> onPriceUpdate, CancellationToken cancellationToken)
    {
        var ws = new ClientWebSocket();
        
        try
        {
            await _webSocketLock.WaitAsync(cancellationToken);
            _activeWebSockets.Add(ws);
            _webSocketLock.Release();

            var streamName = $"{symbol.ToLower()}@trade";
            var uri = new Uri($"{WsBaseUrl}/{streamName}");

            _logger?.LogInformation("Connecting to WebSocket: {Uri}", uri);
            await ws.ConnectAsync(uri, cancellationToken);
            _logger?.LogInformation("WebSocket connected for {Symbol}", symbol);

            var buffer = new byte[4096];

            while (ws.State == WebSocketState.Open && !cancellationToken.IsCancellationRequested)
            {
                var result = await ws.ReceiveAsync(new ArraySegment<byte>(buffer), cancellationToken);
                
                if (result.MessageType == WebSocketMessageType.Close)
                {
                    await ws.CloseAsync(WebSocketCloseStatus.NormalClosure, "Closing", cancellationToken);
                    break;
                }

                var message = Encoding.UTF8.GetString(buffer, 0, result.Count);
                
                try
                {
                    using var doc = JsonDocument.Parse(message);
                    var root = doc.RootElement;
                    
                    if (root.TryGetProperty("p", out var priceElement))
                    {
                        var price = double.Parse(priceElement.GetString() ?? "0");
                        await MainThread.InvokeOnMainThreadAsync(() => onPriceUpdate(price));
                    }
                }
                catch (Exception ex)
                {
                    _logger?.LogError(ex, "Error parsing WebSocket message");
                }
            }
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "WebSocket error for {Symbol}", symbol);
        }
        finally
        {
            await _webSocketLock.WaitAsync();
            _activeWebSockets.Remove(ws);
            _webSocketLock.Release();
            
            ws.Dispose();
        }
    }

    public async Task StartKlineStreamAsync(string symbol, string interval, Action<CryptoPricePoint> onKlineUpdate, CancellationToken cancellationToken)
    {
        var ws = new ClientWebSocket();
        
        try
        {
            await _webSocketLock.WaitAsync(cancellationToken);
            _activeWebSockets.Add(ws);
            _webSocketLock.Release();

            var streamName = $"{symbol.ToLower()}@kline_{interval}";
            var uri = new Uri($"{WsBaseUrl}/{streamName}");

            _logger?.LogInformation("Connecting to Kline WebSocket: {Uri}", uri);
            await ws.ConnectAsync(uri, cancellationToken);
            _logger?.LogInformation("Kline WebSocket connected for {Symbol}", symbol);

            var buffer = new byte[8192];

            while (ws.State == WebSocketState.Open && !cancellationToken.IsCancellationRequested)
            {
                var result = await ws.ReceiveAsync(new ArraySegment<byte>(buffer), cancellationToken);
                
                if (result.MessageType == WebSocketMessageType.Close)
                {
                    await ws.CloseAsync(WebSocketCloseStatus.NormalClosure, "Closing", cancellationToken);
                    break;
                }

                var message = Encoding.UTF8.GetString(buffer, 0, result.Count);
                
                try
                {
                    using var doc = JsonDocument.Parse(message);
                    var root = doc.RootElement;
                    
                    if (root.TryGetProperty("k", out var klineElement))
                    {
                        var pricePoint = new CryptoPricePoint
                        {
                            Timestamp = DateTimeOffset.FromUnixTimeMilliseconds(klineElement.GetProperty("t").GetInt64()).DateTime,
                            Open = double.Parse(klineElement.GetProperty("o").GetString() ?? "0"),
                            High = double.Parse(klineElement.GetProperty("h").GetString() ?? "0"),
                            Low = double.Parse(klineElement.GetProperty("l").GetString() ?? "0"),
                            Close = double.Parse(klineElement.GetProperty("c").GetString() ?? "0"),
                            Volume = double.Parse(klineElement.GetProperty("v").GetString() ?? "0")
                        };

                        await MainThread.InvokeOnMainThreadAsync(() => onKlineUpdate(pricePoint));
                    }
                }
                catch (Exception ex)
                {
                    _logger?.LogError(ex, "Error parsing Kline WebSocket message");
                }
            }
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Kline WebSocket error for {Symbol}", symbol);
        }
        finally
        {
            await _webSocketLock.WaitAsync();
            _activeWebSockets.Remove(ws);
            _webSocketLock.Release();
            
            ws.Dispose();
        }
    }

    public void StopAllStreams()
    {
        _webSocketLock.Wait();
        
        foreach (var ws in _activeWebSockets.ToList())
        {
            try
            {
                if (ws.State == WebSocketState.Open)
                {
                    ws.CloseAsync(WebSocketCloseStatus.NormalClosure, "Stopping", CancellationToken.None).Wait();
                }
                ws.Dispose();
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error closing WebSocket");
            }
        }
        
        _activeWebSockets.Clear();
        _webSocketLock.Release();
    }

    private CryptoCurrencyDto ConvertToCryptoDto(Ticker24hr ticker, int rank)
    {
        var symbol = ticker.Symbol.Replace("USDT", "");
        var price = double.Parse(ticker.LastPrice);
        var volume = double.Parse(ticker.QuoteVolume);
        var priceChange = double.Parse(ticker.PriceChangePercent);

        return new CryptoCurrencyDto
        {
            CoinId = ticker.Symbol.GetHashCode(),
            Name = symbol,
            Symbol = symbol,
            Slug = symbol.ToLower(),
            Price = price,
            Volume24h = volume,
            MarketCap = volume * 10, // Approximate since Binance doesn't provide market cap
            PercentChange24h = priceChange,
            HighPrice24h = double.Parse(ticker.HighPrice),
            LowPrice24h = double.Parse(ticker.LowPrice),
            CmcRank = rank,
            LastUpdated = DateTimeOffset.FromUnixTimeMilliseconds(ticker.CloseTime)
        };
    }
}
public class Ticker24hr
{
    public string Symbol { get; set; } = string.Empty;
    public string PriceChange { get; set; } = string.Empty;
    public string PriceChangePercent { get; set; } = string.Empty;
    public string WeightedAvgPrice { get; set; } = string.Empty;
    public string LastPrice { get; set; } = string.Empty;
    public string LastQty { get; set; } = string.Empty;
    public string BidPrice { get; set; } = string.Empty;
    public string AskPrice { get; set; } = string.Empty;
    public string OpenPrice { get; set; } = string.Empty;
    public string HighPrice { get; set; } = string.Empty;
    public string LowPrice { get; set; } = string.Empty;
    public string Volume { get; set; } = string.Empty;
    public string QuoteVolume { get; set; } = string.Empty;
    public long OpenTime { get; set; }
    public long CloseTime { get; set; }
    public int Count { get; set; } // Number of trades
}
