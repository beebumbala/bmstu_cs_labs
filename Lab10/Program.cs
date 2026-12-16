using Lab10.data;
using System.Net;
using Lab10.stocks;
using MarketData;
using Microsoft.EntityFrameworkCore;

class Program
{
    static async Task Main()
    {
        Console.WriteLine("-------TASK 1-------");
        try
        {
            string path = Path.Combine(AppContext.BaseDirectory, "stocks.db");
            using StocksContext db = new StocksContext(path);
            await db.Database.EnsureCreatedAsync();
            StockStore store = new StockStore(db);
            Console.WriteLine($"database: {path}");
            Console.Write("load prices (y/n): ");
            if (Console.ReadLine()?.ToLower() == "y")
                await LoadPrices(store);

            while (true)
            {
                Console.Write("\nticker (empty to exit): ");
                string symbol = (Console.ReadLine() ?? "").Trim().ToUpperInvariant();
                if (symbol.Length == 0)
                    break;

                TodaysCondition? condition = await store.Find(symbol);
                if (condition == null)
                    Console.WriteLine("not found or less than two trading days");
                else
                {
                    Console.WriteLine($"{symbol}: {condition.State}");
                    Console.WriteLine($"{condition.PreviousDate:yyyy-MM-dd}: {condition.PreviousPrice:F4}");
                    Console.WriteLine($"{condition.Date:yyyy-MM-dd}: {condition.LastPrice:F4}");
                }
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
    }

    static async Task LoadPrices(StockStore store)
    {
        string token = ApiKey.Load("MARKETDATA_TOKEN");
        if (string.IsNullOrWhiteSpace(token))
        {
            Console.WriteLine("set MARKETDATA_TOKEN in Lab09/.env");
            return;
        }

        string file = Path.Combine(AppContext.BaseDirectory, "ticker.txt");
        string[] tickers = File.ReadAllLines(file).Select(line => line.Trim())
            .Where(line => line.Length > 0).Distinct().ToArray();
        DateOnly to = DateOnly.FromDateTime(DateTime.Today);
        using HttpClient client = new HttpClient();
        StockClient stocks = new StockClient(client, token);
        foreach (string ticker in tickers)
        {
            try
            {
                List<Candle> candles = await stocks.Load(ticker, to.AddYears(-1), to);
                await store.Save(ticker, candles);
                Console.WriteLine($"{ticker}: {candles.Count} prices");
            }
            catch (Exception e)
            {
                Console.WriteLine($"{ticker}: {e.Message}");
                if (e is HttpRequestException error &&
                    (error.StatusCode == HttpStatusCode.Unauthorized || error.StatusCode == HttpStatusCode.TooManyRequests))
                    break;
            }
        }
    }
}
