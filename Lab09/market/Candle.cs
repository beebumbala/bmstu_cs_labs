namespace MarketData;

public class Candle
{
    public DateOnly Date { get; set; }
    public decimal High { get; set; }
    public decimal Low { get; set; }
    public decimal Close { get; set; }

    public Candle(DateOnly date, decimal high, decimal low, decimal close)
    {
        Date = date;
        High = high;
        Low = low;
        Close = close;
    }
}
