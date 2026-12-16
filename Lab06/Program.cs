using Lab06.weather;
using System.Text.Json;

class Program
{
    static async Task Main()
    {
        Console.WriteLine("-------TASK 1-------");
        try
        {
            string key = ApiKey.Load();
            using HttpClient client = new HttpClient();
            client.Timeout = TimeSpan.FromSeconds(30);
            WeatherService service = new WeatherService(client);
            List<Weather> items = await service.Load(key, 50);
            TestWeather(items);

            string path = Path.Combine(AppContext.BaseDirectory, "weather.json");
            File.WriteAllText(path, JsonSerializer.Serialize(items, new JsonSerializerOptions { WriteIndented = true }));
            Console.WriteLine($"\nweather saved: {path}");
        }
        catch (HttpRequestException)
        {
            Console.WriteLine("network error, check connection.");
        }
        catch (TaskCanceledException)
        {
            Console.WriteLine("request timed out, try again.");
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
    }

    static void TestWeather(List<Weather> items)
    {
        Weather max = items.OrderByDescending(item => item.Temp).First();
        Weather min = items.OrderBy(item => item.Temp).First();
        Console.WriteLine($"\nmax temperature: {max.Country}; {max.Name}; {max.Temp:F2} C");
        Console.WriteLine($"min temperature: {min.Country}; {min.Name}; {min.Temp:F2} C");
        Console.WriteLine($"average temperature: {items.Average(item => item.Temp):F2} C");
        Console.WriteLine($"countries count: {items.Select(item => item.Country).Distinct().Count()}");

        string[] descriptions = { "clear sky", "rain", "few clouds" };
        foreach (string description in descriptions)
        {
            Weather first = items.FirstOrDefault(item => item.Description == description);
            if (string.IsNullOrEmpty(first.Country))
                Console.WriteLine($"{description}: not found");
            else
                Console.WriteLine($"{description}: {first.Country}; {first.Name}");
        }
    }
}
