using System.Net.Sockets;
using System.Text;

class Program
{
    static async Task Main()
    {
        Console.WriteLine("-------TASK 1: CLIENT-------");
        try
        {
            using TcpClient client = new TcpClient();
            await client.ConnectAsync("127.0.0.1", 5001);
            using NetworkStream stream = client.GetStream();
            using StreamReader reader = new StreamReader(stream, Encoding.UTF8);
            using StreamWriter writer = new StreamWriter(stream, new UTF8Encoding(false)) { AutoFlush = true };

            while (true)
            {
                Console.Write("ticker (empty to exit): ");
                string ticker = Console.ReadLine() ?? "";
                if (string.IsNullOrWhiteSpace(ticker))
                    break;

                await writer.WriteLineAsync(ticker);
                string? result = await reader.ReadLineAsync();
                if (result == null)
                {
                    Console.WriteLine("server closed connection");
                    break;
                }
                Console.WriteLine(result);
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
    }
}
