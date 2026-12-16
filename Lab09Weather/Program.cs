namespace Lab09Weather;

class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        using HttpClient client = new HttpClient();
        Application.Run(new WeatherForm(client));
    }
}
