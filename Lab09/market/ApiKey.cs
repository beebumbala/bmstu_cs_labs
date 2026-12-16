namespace MarketData;

public class ApiKey
{
    public static string Load(string name)
    {
        string path = Path.Combine(AppContext.BaseDirectory, ".env");
        string line = File.ReadAllLines(path).First(line => line.StartsWith(name + "="));
        return line.Split('=', 2)[1].Trim();
    }
}
