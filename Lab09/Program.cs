using Lab09.stocks;
using MarketData;

class Program
{
    static async Task Main()
    {
        Console.WriteLine("-------TASK 1-------");
        try
        {
            string token = ApiKey.Load("MARKETDATA_TOKEN");
            if (string.IsNullOrWhiteSpace(token))
                throw new Exception("set MARKETDATA_TOKEN");

            string file = Path.Combine(AppContext.BaseDirectory, "ticker.txt");
            string[] tickers = File.ReadAllLines(file).Select(line => line.Trim())
                .Where(line => line.Length > 0).Distinct().ToArray();
            DateOnly to = DateOnly.FromDateTime(DateTime.Today);
            DateOnly from = to.AddYears(-1);
            string path = Path.Combine(AppContext.BaseDirectory, "averages.txt");

            using HttpClient client = new HttpClient();
            StockProcessor processor = new StockProcessor(new StockClient(client, token));
            Console.WriteLine($"period: {from:yyyy-MM-dd} - {to:yyyy-MM-dd}");
            int count = await processor.Run(tickers, from, to, path);
            Console.WriteLine($"\nsaved: {count}/{tickers.Length}");
            Console.WriteLine($"file: {path}");
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
    }
}
