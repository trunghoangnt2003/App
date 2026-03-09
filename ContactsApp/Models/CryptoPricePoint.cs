namespace ContactsApp.Models;

public class CryptoPricePoint
{
    public DateTime Timestamp { get; set; }
    public double Open { get; set; }
    public double High { get; set; }
    public double Low { get; set; }
    public double Close { get; set; }
    public double Volume { get; set; }
    public double MarketCap { get; set; }

    // For simple line chart compatibility
    public double Price => Close;
}
