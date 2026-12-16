namespace Lab10.stocks;

public class Ticker
{
    public int Id { get; set; }
    public string Symbol { get; set; } = "";
    public List<Price> Prices { get; set; } = new List<Price>();
    public TodaysCondition? Condition { get; set; }
}
