using Lab11Api.models;
using Lab11ApiClient.api;

namespace Lab11ApiClient;

public class CategoriesForm : Form
{
    private DataGridView table = new DataGridView();
    private TextBox name = new TextBox();
    private TextBox description = new TextBox();
    private Button list = new Button();
    private Button create = new Button();
    private Button read = new Button();
    private Button update = new Button();
    private Button delete = new Button();
    private CategoryClient client;

    public CategoriesForm(HttpClient client)
    {
        this.client = new CategoryClient(client);
        Text = "Lab11 - Northwind Categories";
        ClientSize = new Size(940, 560);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 11);

        table.SetBounds(20, 20, 900, 280);
        table.ReadOnly = true;
        table.AllowUserToAddRows = false;
        table.MultiSelect = false;
        table.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        table.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        table.SelectionChanged += SelectCategory;

        Label nameLabel = new Label { Text = "Название" };
        nameLabel.SetBounds(20, 320, 180, 35);
        name.SetBounds(210, 315, 710, 35);
        name.MaxLength = 15;
        Label descriptionLabel = new Label { Text = "Описание" };
        descriptionLabel.SetBounds(20, 370, 180, 35);
        description.SetBounds(210, 365, 710, 90);
        description.Multiline = true;

        Button[] buttons = { list, create, read, update, delete };
        string[] titles = { "Список", "Добавить", "Прочитать", "Изменить", "Удалить" };
        for (int i = 0; i < buttons.Length; i++)
        {
            buttons[i].Text = titles[i];
            buttons[i].Font = new Font("Segoe UI", 10);
            buttons[i].SetBounds(20 + i * 180, 490, 170, 50);
            buttons[i].Click += Execute;
        }

        Controls.AddRange(new Control[] { table, nameLabel, name, descriptionLabel, description });
        Controls.AddRange(buttons);
    }

    private void SelectCategory(object? sender, EventArgs e)
    {
        if (table.CurrentRow?.DataBoundItem is Category category)
        {
            name.Text = category.Name;
            description.Text = category.Description ?? "";
        }
    }

    private async void Execute(object? sender, EventArgs e)
    {
        Category? selected = table.CurrentRow?.DataBoundItem as Category;
        if ((sender == read || sender == update || sender == delete) && selected == null)
            return;

        SetEnabled(false);
        try
        {
            if (sender == read)
            {
                Category category = await client.Get(selected!.Id);
                name.Text = category.Name;
                description.Text = category.Description ?? "";
            }
            else
            {
                Category category = new Category { Name = name.Text, Description = description.Text };
                if (sender == create)
                    await client.Create(category);
                else if (sender == update)
                {
                    category.Id = selected!.Id;
                    await client.Update(category);
                }
                else if (sender == delete)
                    await client.Delete(selected!.Id);

                table.DataSource = await client.Load();
            }
        }
        catch (Exception error)
        {
            if (!IsDisposed)
                MessageBox.Show(error.Message, "Request error");
        }
        finally
        {
            if (!IsDisposed)
                SetEnabled(true);
        }
    }

    private void SetEnabled(bool enabled)
    {
        foreach (Control control in Controls)
            control.Enabled = enabled;
    }
}
