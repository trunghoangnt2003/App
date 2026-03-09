using ContactsApp.Models;

namespace ContactsApp.Services;

public interface ICryptoService
{
    Task<List<CryptoCurrencyDto>> GetTop24hrTickersAsync(int limit = 100);
    Task<CryptoCurrencyDto?> Get24hrTickerAsync(string symbol);
    Task<List<CryptoPricePoint>> GetKlinesAsync(string symbol, string interval = "1h", int limit = 24);
    Task StartPriceStreamAsync(string symbol, Action<double> onPriceUpdate, CancellationToken cancellationToken);
    Task StartKlineStreamAsync(string symbol, string interval, Action<CryptoPricePoint> onKlineUpdate, CancellationToken cancellationToken);
    void StopAllStreams();
}
