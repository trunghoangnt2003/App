using MongoDB.Bson;
using Realms;

namespace ContactsApp.Models;

/// <summary>
/// Realm model for caching cryptocurrency data
/// </summary>
public class CryptoCurrency : RealmObject
{
    [PrimaryKey]
    public ObjectId Id { get; set; } = ObjectId.GenerateNewId();
    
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
    
    public int CmcRank { get; set; }
    public DateTimeOffset LastUpdated { get; set; }
    public DateTimeOffset CachedAt { get; set; } = DateTimeOffset.Now;
}
