using Lab12.data;
using Lab12.models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Lab12.Pages.Projects;

public class IndexModel : PageModel
{
    private AppDbContext db;

    [BindProperty]
    public Project Item { get; set; } = new Project();

    public List<Project> Items { get; set; } = new List<Project>();

    public IndexModel(AppDbContext db)
    {
        this.db = db;
    }

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        await Load();
        if (id != null)
        {
            Project? item = await db.Projects.FindAsync(id.Value);
            if (item == null)
                return NotFound();
            Item = item;
        }
        return Page();
    }

    public async Task<IActionResult> OnPostSaveAsync()
    {
        if (!ModelState.IsValid)
        {
            await Load();
            return Page();
        }

        if (Item.Id == 0)
            db.Projects.Add(Item);
        else
        {
            Project? current = await db.Projects.FindAsync(Item.Id);
            if (current == null)
                return NotFound();
            current.Title = Item.Title;
            current.Description = Item.Description;
        }
        await db.SaveChangesAsync();
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        Project? current = await db.Projects.FindAsync(id);
        if (current == null)
            return NotFound();

        if (await db.Experiments.AnyAsync(item => item.ProjectId == id))
        {
            ModelState.Clear();
            ModelState.AddModelError("", "Сначала удалите связанные эксперименты.");
            await Load();
            return Page();
        }

        db.Projects.Remove(current);
        await db.SaveChangesAsync();
        return RedirectToPage();
    }

    private async Task Load()
    {
        Items = await db.Projects.AsNoTracking().OrderBy(item => item.Id).ToListAsync();
    }
}
