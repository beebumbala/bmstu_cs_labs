using Lab11.server;

class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("-------TASK 1: SERVER-------");
        try
        {
            string path = args.Length > 0 ? args[0] : Path.Combine(AppContext.BaseDirectory, "stocks.db");
            if (!File.Exists(path))
                throw new Exception("stocks.db from Lab10 not found");

            Console.WriteLine($"database: {path}");
            PriceServer server = new PriceServer(path);
            await server.Run();
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
    }
}
