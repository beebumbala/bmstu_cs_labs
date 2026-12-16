using System.Globalization;
using System.Net;
using MarketData;

namespace Lab09.stocks;

public class StockProcessor
{
    private StockClient client;
    private object sync = new object();
    private SemaphoreSlim limit = new SemaphoreSlim(5);
    private volatile bool stopped;

    public StockProcessor(StockClient client)
    {
        this.client = client;
    }

    public async Task<int> Run(string[] tickers, DateOnly from, DateOnly to, string path)
    {
        File.WriteAllText(path, "");
        stopped = false;
        List<Task<bool>> tasks = new List<Task<bool>>();
        foreach (string ticker in tickers)
            tasks.Add(Process(ticker, from, to, path));

        bool[] results = await Task.WhenAll(tasks);
        return results.Count(result => result);
    }

    private async Task<bool> Process(string ticker, DateOnly from, DateOnly to, string path)
    {
        await limit.WaitAsync();
        try
        {
            if (stopped)
                return false;
            List<Candle> items = await client.Load(ticker, from, to);
            if (items.Count == 0)
                throw new Exception("no candles for this period");

            decimal average = await Task.Run(() => items.Average(item => (item.High + item.Low) / 2));
            string line = $"{ticker}:{average.ToString("F4", CultureInfo.InvariantCulture)}";
            lock (sync)
                File.AppendAllText(path, line + Environment.NewLine);
            Console.WriteLine(line);
            return true;
        }
        catch (Exception e)
        {
            if (e is HttpRequestException error &&
                (error.StatusCode == HttpStatusCode.Unauthorized || error.StatusCode == HttpStatusCode.TooManyRequests))
                stopped = true;
            Console.WriteLine($"{ticker}: {e.Message}");
            return false;
        }
        finally
        {
            limit.Release();
        }
    }
}
