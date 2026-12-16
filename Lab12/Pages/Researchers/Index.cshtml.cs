using Lab12.data;
using Lab12.models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Lab12.Pages.Researchers;

public class IndexModel : PageModel
{
    private AppDbContext db;

    [BindProperty]
    public Researcher Item { get; set; } = new Researcher();

    public List<Researcher> Items { get; set; } = new List<Researcher>();

    public IndexModel(AppDbContext db)
    {
        this.db = db;
    }

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        await Load();
        if (id != null)
        {
            Researcher? item = await db.Researchers.FindAsync(id.Value);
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
            db.Researchers.Add(Item);
        else
        {
            Researcher? current = await db.Researchers.FindAsync(Item.Id);
            if (current == null)
                return NotFound();
            current.Name = Item.Name;
            current.Specialty = Item.Specialty;
        }
        await db.SaveChangesAsync();
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        Researcher? current = await db.Researchers.FindAsync(id);
        if (current == null)
            return NotFound();

        if (await db.Experiments.AnyAsync(item => item.ResearcherId == id))
        {
            ModelState.Clear();
            ModelState.AddModelError("", "Сначала удалите связанные эксперименты.");
            await Load();
            return Page();
        }

        db.Researchers.Remove(current);
        await db.SaveChangesAsync();
        return RedirectToPage();
    }

    private async Task Load()
    {
        Items = await db.Researchers.AsNoTracking().OrderBy(item => item.Id).ToListAsync();
    }
}
