using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ShopApi;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly AppDbContext _db;

    public CategoriesController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var list = await _db.Categories
            .Include(c => c.Products)
            .Select(c => new CategoryResponse(c.Id, c.Name, c.Products.Count))
            .ToListAsync();

        return Ok(list);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var c = await _db.Categories.Include(c => c.Products).FirstOrDefaultAsync(c => c.Id == id);
        if (c is null) return NotFound();

        return Ok(new CategoryResponse(c.Id, c.Name, c.Products.Count));
    }

    [HttpPost]
    public async Task<IActionResult> Create(CategoryDto dto)
    {
        var c = new Category { Name = dto.Name };
        _db.Categories.Add(c);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = c.Id }, new CategoryResponse(c.Id, c.Name, 0));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, CategoryDto dto)
    {
        var c = await _db.Categories.FindAsync(id);
        if (c is null) return NotFound();

        c.Name = dto.Name;
        await _db.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var c = await _db.Categories.FindAsync(id);
        if (c is null) return NotFound();

        _db.Categories.Remove(c);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
