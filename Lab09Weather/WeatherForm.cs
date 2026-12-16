using Lab06.weather;
using Lab09Weather.weather;

namespace Lab09Weather;

public class WeatherForm : Form
{
    private ComboBox cities = new ComboBox();
    private Button load = new Button();
    private Label result = new Label();
    private WeatherClient client;

    public WeatherForm(HttpClient client)
    {
        this.client = new WeatherClient(client);
        Text = "Lab09 - Weather";
        ClientSize = new Size(560, 230);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 11);

        cities.SetBounds(20, 20, 320, 35);
        cities.DropDownStyle = ComboBoxStyle.DropDownList;
        string path = Path.Combine(AppContext.BaseDirectory, "city.txt");
        cities.DataSource = City.Load(path);

        load.Text = "Загрузить";
        load.SetBounds(360, 15, 180, 50);
        load.Click += LoadWeather;

        result.Text = "Выбери город и нажми «Загрузить».";
        result.SetBounds(20, 80, 520, 130);
        Controls.AddRange(new Control[] { cities, load, result });
    }

    private async void LoadWeather(object? sender, EventArgs e)
    {
        if (cities.SelectedItem is not City city)
            return;

        load.Enabled = false;
        cities.Enabled = false;
        result.Text = "Загрузка...";
        try
        {
            Weather weather = await client.Load(city, ApiKey.Load());
            if (!IsDisposed)
                result.Text = $"{weather.Name}, {weather.Country}\n{weather.Temp:F2} °C\n{weather.Description}";
        }
        catch (Exception)
        {
            if (!IsDisposed)
                result.Text = "Не удалось загрузить погоду. Проверь соединение и API key.";
        }
        finally
        {
            if (!IsDisposed)
            {
                load.Enabled = true;
                cities.Enabled = true;
            }
        }
    }
}
