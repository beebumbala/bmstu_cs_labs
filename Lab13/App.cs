using Lab12.data;
using Lab13.pages;
using Microsoft.Maui.Controls;

namespace Lab13;

public class App : Application
{
    private string path;

    public App()
    {
        UserAppTheme = AppTheme.Light;
        path = Path.Combine(FileSystem.AppDataDirectory, "lab.db");
        using AppDbContext db = new AppDbContext(path);
        db.Database.EnsureCreated();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        TabbedPage pages = new TabbedPage();
        pages.Children.Add(new ResearchersPage(path));
        pages.Children.Add(new ProjectsPage(path));
        pages.Children.Add(new ExperimentsPage(path));
        return new Window(pages) { Title = "Научная лаборатория", Width = 1000, Height = 760 };
    }
}
