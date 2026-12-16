namespace Lab10.stocks;

public class TodaysCondition
{
    public int Id { get; set; }
    public int TickerId { get; set; }
    public Ticker Ticker { get; set; } = null!;
    public DateOnly Date { get; set; }
    public DateOnly PreviousDate { get; set; }
    public decimal LastPrice { get; set; }
    public decimal PreviousPrice { get; set; }
    public string State { get; set; } = "";
}
