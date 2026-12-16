using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Text;
using Lab10.data;
using Lab10.stocks;
using Microsoft.EntityFrameworkCore;

namespace Lab11.server;

public class PriceServer
{
    private string path;

    public PriceServer(string path)
    {
        this.path = path;
    }

    public async Task Run()
    {
        TcpListener listener = new TcpListener(IPAddress.Loopback, 5001);
        listener.Start();
        Console.WriteLine("listening: 127.0.0.1:5001");

        while (true)
        {
            TcpClient client = await listener.AcceptTcpClientAsync();
            _ = Handle(client);
        }
    }

    private async Task Handle(TcpClient client)
    {
        using (client)
        {
            try
            {
                using NetworkStream stream = client.GetStream();
                using StreamReader reader = new StreamReader(stream, Encoding.UTF8);
                using StreamWriter writer = new StreamWriter(stream, new UTF8Encoding(false)) { AutoFlush = true };
                using StocksContext db = new StocksContext(path);

                while (true)
                {
                    string? line = await reader.ReadLineAsync();
                    if (string.IsNullOrWhiteSpace(line))
                        break;

                    string ticker = line.Trim().ToUpperInvariant();
                    Price? price = await db.Prices.Include(item => item.Ticker).AsNoTracking()
                        .Where(item => item.Ticker.Symbol == ticker)
                        .OrderByDescending(item => item.Date).FirstOrDefaultAsync();

                    string result = price == null ? "not found" :
                        $"{ticker}:{price.Close.ToString("F4", CultureInfo.InvariantCulture)} ({price.Date:yyyy-MM-dd})";
                    await writer.WriteLineAsync(result);
                    Console.WriteLine(result);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine($"client error: {e.Message}");
            }
        }
    }
}
