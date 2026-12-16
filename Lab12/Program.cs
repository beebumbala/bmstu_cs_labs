using Lab12.data;

class Program
{
    static void Main(string[] args)
    {
        WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
        builder.WebHost.UseUrls("http://127.0.0.1:5120");
        builder.Services.AddRazorPages();

        string folder = Path.Combine(AppContext.BaseDirectory, "data");
        Directory.CreateDirectory(folder);
        string path = Path.Combine(folder, "lab.db");
        builder.Services.AddScoped(provider => new AppDbContext(path));

        WebApplication app = builder.Build();
        using (IServiceScope scope = app.Services.CreateScope())
        {
            using AppDbContext db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.Database.EnsureCreated();
        }

        app.UseStaticFiles();
        app.MapRazorPages();
        app.Run();
    }
}
