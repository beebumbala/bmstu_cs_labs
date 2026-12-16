using System.Globalization;
using System.Text.Json;
using Lab06.weather;

namespace Lab09Weather.weather;

public class WeatherClient
{
    private HttpClient client;

    public WeatherClient(HttpClient client)
    {
        this.client = client;
    }

    public async Task<Weather> Load(City city, string key)
    {
        string url = string.Format(CultureInfo.InvariantCulture,
            "https://api.openweathermap.org/data/2.5/weather?lat={0}&lon={1}&appid={2}&units=metric&lang=ru",
            city.Lat, city.Lon, Uri.EscapeDataString(key));
        using HttpResponseMessage response = await client.GetAsync(url);
        if (!response.IsSuccessStatusCode)
            throw new Exception($"OpenWeather HTTP {(int)response.StatusCode}");

        using JsonDocument document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        JsonElement root = document.RootElement;
        string country = root.GetProperty("sys").GetProperty("country").GetString() ?? "";
        double temp = root.GetProperty("main").GetProperty("temp").GetDouble();
        string description = root.GetProperty("weather")[0].GetProperty("description").GetString() ?? "";
        return new Weather(country, city.Name, temp, description);
    }
}
