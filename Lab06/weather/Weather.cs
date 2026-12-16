namespace Lab06.weather;

public struct Weather
{
    public string Country { get; set; }
    public string Name { get; set; }
    public double Temp { get; set; }
    public string Description { get; set; }

    public Weather(string country, string name, double temp, string description)
    {
        Country = country;
        Name = name;
        Temp = temp;
        Description = description;
    }

    public override string ToString() => $"{Country}; {Name}; {Temp:F2} C; {Description}";
}
