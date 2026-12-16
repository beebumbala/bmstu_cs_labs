namespace Lab06.weather;

public class ApiKey
{
    public static string Load()
    {
        string path = Path.Combine(AppContext.BaseDirectory, ".env");
        string line = File.ReadAllLines(path).First(line => line.StartsWith("OPENWEATHER_API_KEY="));
        return line.Split('=', 2)[1].Trim();
    }
}
