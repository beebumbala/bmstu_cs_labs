using System.ComponentModel.DataAnnotations;
using Lab12.data;
using Lab12.models;
using Microsoft.EntityFrameworkCore;

namespace Lab13.pages;

public class ExperimentsPage : ContentPage
{
    private string path;
    private int selected;
    private CollectionView list = new CollectionView { SelectionMode = SelectionMode.Single };
    private Entry title = new Entry { Placeholder = "Название", MaxLength = 150 };
    private Entry result = new Entry { Placeholder = "Результат", MaxLength = 1000 };
    private DatePicker date = new DatePicker();
    private Picker researchers = new Picker { Title = "Сотрудник" };
    private Picker projects = new Picker { Title = "Проект" };
    private Button create = new Button { Text = "Новая запись" };
    private Button save = new Button { Text = "Сохранить" };
    private Button delete = new Button { Text = "Удалить" };
    private Button refresh = new Button { Text = "Обновить" };

    public ExperimentsPage(string path)
    {
        this.path = path;
        Title = "Эксперименты";
        list.AutomationId = "ExperimentsList";
        list.ItemTemplate = new DataTemplate(() =>
        {
            Label label = new Label { Padding = 10, FontSize = 16 };
            label.SetBinding(Label.TextProperty, ".");
            return label;
        });
        list.SelectionChanged += Select;

        researchers.ItemDisplayBinding = new Binding(nameof(Researcher.Name));
        projects.ItemDisplayBinding = new Binding(nameof(Project.Title));
        VerticalStackLayout fields = new VerticalStackLayout { Spacing = 8 };
        fields.Add(new Label { Text = "Эксперименты", FontSize = 24 });
        fields.Add(new Label { Text = "Название" });
        fields.Add(title);
        fields.Add(new Label { Text = "Результат" });
        fields.Add(result);
        fields.Add(new Label { Text = "Дата" });
        fields.Add(date);
        fields.Add(researchers);
        fields.Add(projects);
        foreach (Button button in new[] { create, save, delete, refresh })
        {
            button.Clicked += Execute;
            fields.Add(button);
        }
        Grid grid = new Grid { Padding = 16, RowSpacing = 12 };
        grid.RowDefinitions.Add(new RowDefinition(new GridLength(1, GridUnitType.Star)));
        grid.RowDefinitions.Add(new RowDefinition(new GridLength(2, GridUnitType.Star)));
        grid.Add(list, 0, 0);
        grid.Add(new ScrollView { Content = fields }, 0, 1);
        Content = grid;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        try
        {
            await Load();
            Clear();
        }
        catch (Exception error)
        {
            await DisplayAlertAsync("Ошибка", error.Message, "OK");
        }
    }

    private void Select(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not Experiment item)
            return;
        selected = item.Id;
        title.Text = item.Title;
        result.Text = item.Result;
        date.Date = item.Date;
        researchers.SelectedItem = ((List<Researcher>)researchers.ItemsSource).FirstOrDefault(value => value.Id == item.ResearcherId);
        projects.SelectedItem = ((List<Project>)projects.ItemsSource).FirstOrDefault(value => value.Id == item.ProjectId);
    }

    private void Clear()
    {
        selected = 0;
        list.SelectedItem = null;
        title.Text = "";
        result.Text = "";
        date.Date = DateTime.Today;
        researchers.SelectedIndex = -1;
        projects.SelectedIndex = -1;
    }

    private async void Execute(object? sender, EventArgs e)
    {
        Content.IsEnabled = false;
        try
        {
            using AppDbContext db = new AppDbContext(path);
            if (sender == create)
            {
                Clear();
                return;
            }
            if (sender == save)
            {
                Experiment item = new Experiment
                {
                    Title = title.Text?.Trim() ?? "",
                    Result = result.Text?.Trim() ?? "",
                    Date = date.Date ?? DateTime.Today,
                    ResearcherId = (researchers.SelectedItem as Researcher)?.Id ?? 0,
                    ProjectId = (projects.SelectedItem as Project)?.Id ?? 0
                };
                Validator.ValidateObject(item, new ValidationContext(item), true);
                if (selected == 0)
                    db.Experiments.Add(item);
                else
                {
                    Experiment current = await db.Experiments.FindAsync(selected) ?? throw new Exception("Запись не найдена.");
                    current.Title = item.Title;
                    current.Result = item.Result;
                    current.Date = item.Date;
                    current.ResearcherId = item.ResearcherId;
                    current.ProjectId = item.ProjectId;
                }
                await db.SaveChangesAsync();
            }
            else if (sender == delete)
            {
                if (selected == 0)
                    throw new Exception("Выберите запись.");
                Experiment current = await db.Experiments.FindAsync(selected) ?? throw new Exception("Запись не найдена.");
                db.Experiments.Remove(current);
                await db.SaveChangesAsync();
            }
            await Load();
            Clear();
        }
        catch (Exception error)
        {
            await DisplayAlertAsync("Ошибка", error.Message, "OK");
        }
        finally
        {
            Content.IsEnabled = true;
        }
    }

    private async Task Load()
    {
        using AppDbContext db = new AppDbContext(path);
        researchers.ItemsSource = await db.Researchers.AsNoTracking().OrderBy(item => item.Name).ToListAsync();
        projects.ItemsSource = await db.Projects.AsNoTracking().OrderBy(item => item.Title).ToListAsync();
        list.ItemsSource = await db.Experiments.Include(item => item.Researcher).Include(item => item.Project)
            .AsNoTracking().OrderBy(item => item.Date).ThenBy(item => item.Id).ToListAsync();
    }
}
