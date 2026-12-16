using Lab11Api.data;
using Lab11Api.models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Lab11Api.controllers;

[ApiController]
[Route("api/categories")]
public class CategoriesController : ControllerBase
{
    private NorthwindContext db;

    public CategoriesController(NorthwindContext db)
    {
        this.db = db;
    }

    [HttpGet]
    public async Task<List<Category>> GetAll() =>
        await db.Categories.AsNoTracking().OrderBy(item => item.Id).ToListAsync();

    [HttpGet("{id}")]
    public async Task<ActionResult<Category>> Get(short id)
    {
        Category? category = await db.Categories.FindAsync(id);
        if (category == null)
            return NotFound();
        return Ok(category);
    }

    [HttpPost]
    public async Task<ActionResult<Category>> Create(Category category)
    {
        if (category.Id != 0)
            return BadRequest("id must be 0 for a new category");

        db.Categories.Add(category);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = category.Id }, category);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(short id, Category category)
    {
        if (id != category.Id)
            return BadRequest("id does not match");

        Category? current = await db.Categories.FindAsync(id);
        if (current == null)
            return NotFound();

        current.Name = category.Name;
        current.Description = category.Description;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(short id)
    {
        Category? category = await db.Categories.FindAsync(id);
        if (category == null)
            return NotFound();

        db.Categories.Remove(category);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException e) when (e.InnerException is PostgresException error && error.SqlState == "23503")
        {
            return Conflict("category is used by products");
        }
        return NoContent();
    }
}
