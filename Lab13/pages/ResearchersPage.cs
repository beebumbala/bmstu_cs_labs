using System.ComponentModel.DataAnnotations;
using Lab12.data;
using Lab12.models;
using Microsoft.EntityFrameworkCore;

namespace Lab13.pages;

public class ResearchersPage : ContentPage
{
    private string path;
    private int selected;
    private CollectionView list = new CollectionView { SelectionMode = SelectionMode.Single };
    private Entry name = new Entry { Placeholder = "ФИО", MaxLength = 100 };
    private Entry specialty = new Entry { Placeholder = "Специализация", MaxLength = 100 };
    private Button create = new Button { Text = "Новая запись" };
    private Button save = new Button { Text = "Сохранить" };
    private Button delete = new Button { Text = "Удалить" };
    private Button refresh = new Button { Text = "Обновить" };

    public ResearchersPage(string path)
    {
        this.path = path;
        Title = "Сотрудники";
        list.AutomationId = "ResearchersList";
        list.ItemTemplate = new DataTemplate(() =>
        {
            Label label = new Label { Padding = 10, FontSize = 16 };
            label.SetBinding(Label.TextProperty, ".");
            return label;
        });
        list.SelectionChanged += Select;

        VerticalStackLayout fields = new VerticalStackLayout { Spacing = 8 };
        fields.Add(new Label { Text = "Сотрудники", FontSize = 24 });
        fields.Add(new Label { Text = "ФИО" });
        fields.Add(name);
        fields.Add(new Label { Text = "Специализация" });
        fields.Add(specialty);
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
        if (e.CurrentSelection.FirstOrDefault() is not Researcher item)
            return;
        selected = item.Id;
        name.Text = item.Name;
        specialty.Text = item.Specialty;
    }

    private void Clear()
    {
        selected = 0;
        list.SelectedItem = null;
        name.Text = "";
        specialty.Text = "";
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
                Researcher item = new Researcher
                {
                    Name = name.Text?.Trim() ?? "",
                    Specialty = specialty.Text?.Trim() ?? ""
                };
                Validator.ValidateObject(item, new ValidationContext(item), true);
                if (selected == 0)
                    db.Researchers.Add(item);
                else
                {
                    Researcher current = await db.Researchers.FindAsync(selected) ?? throw new Exception("Запись не найдена.");
                    current.Name = item.Name;
                    current.Specialty = item.Specialty;
                }
                await db.SaveChangesAsync();
            }
            else if (sender == delete)
            {
                if (selected == 0)
                    throw new Exception("Выберите запись.");
                if (await db.Experiments.AnyAsync(item => item.ResearcherId == selected))
                    throw new Exception("Сначала удалите связанные эксперименты.");
                Researcher current = await db.Researchers.FindAsync(selected) ?? throw new Exception("Запись не найдена.");
                db.Researchers.Remove(current);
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
        list.ItemsSource = await db.Researchers.AsNoTracking().OrderBy(item => item.Id).ToListAsync();
    }
}
