using Lab12.data;
using Lab12.models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Lab12.Pages.Experiments;

public class IndexModel : PageModel
{
    private AppDbContext db;

    [BindProperty]
    public Experiment Item { get; set; } = new Experiment();

    public List<Experiment> Items { get; set; } = new List<Experiment>();

    public List<Researcher> Researchers { get; set; } = new List<Researcher>();
    public List<Project> Projects { get; set; } = new List<Project>();

    public IndexModel(AppDbContext db)
    {
        this.db = db;
    }

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        await Load();
        if (id != null)
        {
            Experiment? item = await db.Experiments.FindAsync(id.Value);
            if (item == null)
                return NotFound();
            Item = item;
        }
        return Page();
    }

    public async Task<IActionResult> OnPostSaveAsync()
    {
        if (!await db.Researchers.AnyAsync(item => item.Id == Item.ResearcherId))
            ModelState.AddModelError("Item.ResearcherId", "Выберите существующего сотрудника.");
        if (!await db.Projects.AnyAsync(item => item.Id == Item.ProjectId))
            ModelState.AddModelError("Item.ProjectId", "Выберите существующий проект.");

        if (!ModelState.IsValid)
        {
            await Load();
            return Page();
        }

        if (Item.Id == 0)
            db.Experiments.Add(Item);
        else
        {
            Experiment? current = await db.Experiments.FindAsync(Item.Id);
            if (current == null)
                return NotFound();
            current.Title = Item.Title;
            current.Date = Item.Date;
            current.ResearcherId = Item.ResearcherId;
            current.ProjectId = Item.ProjectId;
            current.Result = Item.Result;
        }
        await db.SaveChangesAsync();
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        Experiment? current = await db.Experiments.FindAsync(id);
        if (current == null)
            return NotFound();

        db.Experiments.Remove(current);
        await db.SaveChangesAsync();
        return RedirectToPage();
    }

    private async Task Load()
    {
        Items = await db.Experiments.Include(item => item.Researcher).Include(item => item.Project)
            .AsNoTracking().OrderBy(item => item.Date).ThenBy(item => item.Id).ToListAsync();
        Researchers = await db.Researchers.AsNoTracking().OrderBy(item => item.Name).ToListAsync();
        Projects = await db.Projects.AsNoTracking().OrderBy(item => item.Title).ToListAsync();
    }
}
