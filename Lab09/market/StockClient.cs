using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;

namespace MarketData;

public class StockClient
{
    private HttpClient client;

    public StockClient(HttpClient client, string token)
    {
        this.client = client;
        if (!string.IsNullOrWhiteSpace(token))
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }

    public async Task<List<Candle>> Load(string ticker, DateOnly from, DateOnly to)
    {
        string url = string.Format(CultureInfo.InvariantCulture,
            "https://api.marketdata.app/v1/stocks/candles/D/{0}/?from={1:yyyy-MM-dd}&to={2:yyyy-MM-dd}",
            Uri.EscapeDataString(ticker), from, to);
        using HttpResponseMessage response = await client.GetAsync(url);
        if (response.StatusCode == HttpStatusCode.Unauthorized)
            throw new HttpRequestException("invalid MARKETDATA_TOKEN", null, response.StatusCode);
        if (response.StatusCode == HttpStatusCode.TooManyRequests)
            throw new HttpRequestException("MarketData request limit reached", null, response.StatusCode);
        if (!response.IsSuccessStatusCode)
            throw new Exception($"MarketData HTTP {(int)response.StatusCode}");

        using JsonDocument document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        JsonElement root = document.RootElement;
        string status = root.GetProperty("s").GetString() ?? "";
        if (status == "no_data")
            return new List<Candle>();
        if (status != "ok")
            throw new Exception("MarketData returned an error");

        JsonElement high = root.GetProperty("h");
        JsonElement low = root.GetProperty("l");
        JsonElement close = root.GetProperty("c");
        JsonElement time = root.GetProperty("t");
        int count = time.GetArrayLength();
        if (high.GetArrayLength() != count || low.GetArrayLength() != count || close.GetArrayLength() != count)
            throw new Exception("invalid candles count");

        List<Candle> items = new List<Candle>();
        for (int i = 0; i < count; i++)
        {
            DateOnly date = DateOnly.FromDateTime(DateTimeOffset.FromUnixTimeSeconds(time[i].GetInt64()).UtcDateTime);
            items.Add(new Candle(date, high[i].GetDecimal(), low[i].GetDecimal(), close[i].GetDecimal()));
        }

        return items.OrderBy(item => item.Date).ToList();
    }
}
