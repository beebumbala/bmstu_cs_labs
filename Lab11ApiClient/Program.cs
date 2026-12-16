namespace Lab11ApiClient;

class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        using HttpClient client = new HttpClient { BaseAddress = new Uri("http://127.0.0.1:5111/") };
        Application.Run(new CategoriesForm(client));
    }
}
