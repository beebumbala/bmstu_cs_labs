using Lab11Api.data;
using Microsoft.EntityFrameworkCore;
using Npgsql;

class Program
{
    static void Main(string[] args)
    {
        string path = Path.Combine(AppContext.BaseDirectory, ".env");
        string password = File.ReadAllLines(path).First(line => line.StartsWith("POSTGRES_PASSWORD="))
            .Split('=', 2)[1].Trim();
        NpgsqlConnectionStringBuilder connection = new NpgsqlConnectionStringBuilder
        {
            Host = "127.0.0.1",
            Port = 15432,
            Database = "northwind",
            Username = "northwind",
            Password = password
        };

        WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
        builder.WebHost.UseUrls("http://127.0.0.1:5111");
        builder.Services.AddControllers();
        builder.Services.AddSwaggerGen();
        builder.Services.AddDbContext<NorthwindContext>(options => options.UseNpgsql(connection.ConnectionString));

        WebApplication app = builder.Build();
        app.UseSwagger();
        app.UseSwaggerUI();
        app.MapControllers();
        app.Run();
    }
}
