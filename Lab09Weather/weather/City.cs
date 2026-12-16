using System.Globalization;

namespace Lab09Weather.weather;

public class City
{
    public string Name { get; set; }
    public double Lat { get; set; }
    public double Lon { get; set; }

    public City(string name, double lat, double lon)
    {
        Name = name;
        Lat = lat;
        Lon = lon;
    }

    public static List<City> Load(string path)
    {
        List<City> cities = new List<City>();
        foreach (string line in File.ReadAllLines(path))
        {
            if (string.IsNullOrWhiteSpace(line))
                continue;
            string[] parts = line.Split('\t');
            string[] coords = parts[1].Split(',');
            double lat = double.Parse(coords[0], CultureInfo.InvariantCulture);
            double lon = double.Parse(coords[1], CultureInfo.InvariantCulture);
            cities.Add(new City(parts[0], lat, lon));
        }
        return cities;
    }

    public override string ToString() => Name;
}
