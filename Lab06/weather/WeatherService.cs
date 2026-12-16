using System.Globalization;
using System.Net;
using System.Text.Json;

namespace Lab06.weather;

public class WeatherService
{
    private HttpClient client;
    private Random random = new Random();

    public WeatherService(HttpClient client)
    {
        this.client = client;
    }

    public async Task<List<Weather>> Load(string key, int count)
    {
        List<Weather> items = new List<Weather>();
        int attempts = 0;

        while (items.Count < count)
        {
            if (attempts >= 2000)
                throw new Exception("try again");

            if (attempts > 0)
                await Task.Delay(100);
            attempts++;

            double lat = random.NextDouble() * 180 - 90;
            double lon = random.NextDouble() * 360 - 180;
            string url = string.Format(CultureInfo.InvariantCulture,
                "https://api.openweathermap.org/data/2.5/weather?lat={0}&lon={1}&appid={2}&units=metric&lang=en",
                lat, lon, Uri.EscapeDataString(key));

            using HttpResponseMessage response = await client.GetAsync(url);
            if (response.StatusCode == HttpStatusCode.Unauthorized)
                throw new Exception("invalid API key");
            if (response.StatusCode == HttpStatusCode.TooManyRequests)
                throw new Exception("API request limit, try later");
            if (!response.IsSuccessStatusCode)
                throw new Exception($"weather API error: {(int)response.StatusCode}");

            using JsonDocument document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            JsonElement root = document.RootElement;
            if (!root.TryGetProperty("sys", out JsonElement sys) ||
                !sys.TryGetProperty("country", out JsonElement country) ||
                !root.TryGetProperty("name", out JsonElement name))
                continue;

            string countryName = country.GetString() ?? "";
            string placeName = name.GetString() ?? "";
            if (string.IsNullOrWhiteSpace(countryName) || string.IsNullOrWhiteSpace(placeName))
                continue;
            if (items.Any(item => item.Country == countryName && item.Name == placeName))
                continue;

            double temp = root.GetProperty("main").GetProperty("temp").GetDouble();
            string description = root.GetProperty("weather")[0].GetProperty("description").GetString() ?? "";
            items.Add(new Weather(countryName, placeName, temp, description));
            Console.WriteLine($"{items.Count}/{count}: {items[items.Count - 1]}");
        }

        return items;
    }
}
