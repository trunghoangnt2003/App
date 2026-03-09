namespace ContactsApp.Models;

public class CryptoCurrencyDto
{
    public int CoinId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Symbol { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;

    // Quote data (USD)
    public double Price { get; set; }
    public double Volume24h { get; set; }
    public double MarketCap { get; set; }
    public double PercentChange1h { get; set; }
    public double PercentChange24h { get; set; }
    public double PercentChange7d { get; set; }
    public double PercentChange30d { get; set; }
    public double CirculatingSupply { get; set; }
    public double TotalSupply { get; set; }
    public double? MaxSupply { get; set; }

    // 24h high/low
    public double HighPrice24h { get; set; }
    public double LowPrice24h { get; set; }

    public int CmcRank { get; set; }
    public DateTimeOffset LastUpdated { get; set; }

    // Display properties
    public string DisplayPrice => $"${Price:N2}";
    public string DisplayVolume24h => FormatLargeNumber(Volume24h);
    public string DisplayMarketCap => FormatLargeNumber(MarketCap);
    public string DisplayPercentChange24h => $"{(PercentChange24h >= 0 ? "+" : "")}{PercentChange24h:F2}%";
    public string DisplayPercentChange1h => $"{(PercentChange1h >= 0 ? "+" : "")}{PercentChange1h:F2}%";
    public string DisplayPercentChange7d => $"{(PercentChange7d >= 0 ? "+" : "")}{PercentChange7d:F2}%";
    public string DisplayPercentChange30d => $"{(PercentChange30d >= 0 ? "+" : "")}{PercentChange30d:F2}%";

    public string DisplayHighPrice24h => $"${HighPrice24h:N2}";
    public string DisplayLowPrice24h => $"${LowPrice24h:N2}";

    public bool IsPositiveChange24h => PercentChange24h >= 0;
    public bool IsPositiveChange1h => PercentChange1h >= 0;
    public bool IsPositiveChange7d => PercentChange7d >= 0;
    public bool IsPositiveChange30d => PercentChange30d >= 0;

    private string FormatLargeNumber(double number)
    {
        if (number >= 1_000_000_000_000)
            return $"${number / 1_000_000_000_000:F2}T";
        if (number >= 1_000_000_000)
            return $"${number / 1_000_000_000:F2}B";
        if (number >= 1_000_000)
            return $"${number / 1_000_000:F2}M";
        return $"${number:N0}";
    }
}
