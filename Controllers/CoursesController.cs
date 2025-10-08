using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Byway.Core.Models;
using Byway.Infrastructure;    // ✅ أُضيف هنا

namespace Byway.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CoursesController : ControllerBase
{
    private readonly BywayDbContext _db;
    public CoursesController(BywayDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] string? search, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var q = _db.Courses.Include(c => c.Category).Include(c => c.Instructor).AsQueryable();
        if (!string.IsNullOrEmpty(search)) q = q.Where(c => c.Name.Contains(search));
        var total = await q.CountAsync();
        var items = await q.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return Ok(new { total, items });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetBy(int id)
    {
        var item = await _db.Courses.Include(c => c.Category).Include(c => c.Instructor).FirstOrDefaultAsync(c => c.Id == id);
        if (item == null) return NotFound();
        var related = await _db.Courses
            .Where(c => c.CategoryId == item.CategoryId && c.Id != id)
            .OrderByDescending(c => c.Id)
            .Take(4)
            .ToListAsync();
        return Ok(new { item, related });
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] Course dto)
    {
        _db.Courses.Add(dto);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetBy), new { id = dto.Id }, dto);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, [FromBody] Course dto)
    {
        var ex = await _db.Courses.FindAsync(id);
        if (ex == null) return NotFound();
        if (ex.IsBought) return BadRequest("Cannot modify a bought course.");

        ex.Name = dto.Name;
        ex.Description = dto.Description;
        ex.Price = dto.Price;
        ex.Rating = dto.Rating;
        ex.CategoryId = dto.CategoryId;
        ex.InstructorId = dto.InstructorId;
        ex.ImagePath = dto.ImagePath;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var ex = await _db.Courses.FindAsync(id);
        if (ex == null) return NotFound();
        if (ex.IsBought) return BadRequest("Cannot delete a bought course.");

        _db.Courses.Remove(ex);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpGet("top")]
    public async Task<IActionResult> Top()
    {
        var top = await _db.Courses.OrderByDescending(c => c.Rating).Take(6).ToListAsync();
        return Ok(top);
    }
}
