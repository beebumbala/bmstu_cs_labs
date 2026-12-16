namespace Lab10.stocks;

public class Price
{
    public int Id { get; set; }
    public int TickerId { get; set; }
    public Ticker Ticker { get; set; } = null!;
    public DateOnly Date { get; set; }
    public decimal Close { get; set; }
}
