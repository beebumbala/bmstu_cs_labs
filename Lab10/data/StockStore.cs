using Lab10.stocks;
using MarketData;
using Microsoft.EntityFrameworkCore;

namespace Lab10.data;

public class StockStore
{
    private StocksContext db;

    public StockStore(StocksContext db)
    {
        this.db = db;
    }

    public async Task Save(string symbol, List<Candle> candles)
    {
        if (candles.Count == 0)
            return;

        Ticker? ticker = await db.Tickers.Include(item => item.Prices)
            .Include(item => item.Condition).SingleOrDefaultAsync(item => item.Symbol == symbol);
        if (ticker == null)
        {
            ticker = new Ticker { Symbol = symbol };
            db.Tickers.Add(ticker);
        }

        foreach (Candle candle in candles)
        {
            Price? price = ticker.Prices.FirstOrDefault(item => item.Date == candle.Date);
            if (price == null)
                ticker.Prices.Add(new Price { Date = candle.Date, Close = candle.Close });
            else
                price.Close = candle.Close;
        }

        List<Price> latest = ticker.Prices.OrderByDescending(item => item.Date).Take(2).ToList();
        if (latest.Count == 2)
        {
            TodaysCondition condition = ticker.Condition ?? new TodaysCondition();
            condition.Date = latest[0].Date;
            condition.PreviousDate = latest[1].Date;
            condition.LastPrice = latest[0].Close;
            condition.PreviousPrice = latest[1].Close;
            condition.State = latest[0].Close > latest[1].Close ? "выросла" :
                latest[0].Close < latest[1].Close ? "упала" : "не изменилась";
            ticker.Condition = condition;
        }

        await db.SaveChangesAsync();
    }

    public Task<TodaysCondition?> Find(string symbol) =>
        db.TodaysCondition.Include(item => item.Ticker).AsNoTracking()
            .SingleOrDefaultAsync(item => item.Ticker.Symbol == symbol);
}
