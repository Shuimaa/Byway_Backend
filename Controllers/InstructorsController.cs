using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Byway.Core.Models;
using Byway.Infrastructure;   // ✅ أُضيف هنا

namespace Byway.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InstructorsController : ControllerBase
{
    private readonly BywayDbContext _db;
    public InstructorsController(BywayDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] string? search, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var q = _db.Instructors.AsQueryable();
        if (!string.IsNullOrEmpty(search)) q = q.Where(i => i.Name.Contains(search) || i.JobTitle.Contains(search));
        var total = await q.CountAsync();
        var items = await q.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return Ok(new { total, items });
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] Instructor dto)
    {
        _db.Instructors.Add(dto);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = dto.Id }, dto);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, [FromBody] Instructor dto)
    {
        var ex = await _db.Instructors.FindAsync(id);
        if (ex == null) return NotFound();
        ex.Name = dto.Name;
        ex.JobTitle = dto.JobTitle;
        ex.ImagePath = dto.ImagePath;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var ex = await _db.Instructors.FindAsync(id);
        if (ex == null) return NotFound();

        bool attachedToCourse = _db.Courses.Any(c => c.InstructorId == id);
        if (attachedToCourse) return BadRequest("Cannot delete instructor attached to a course.");

        _db.Instructors.Remove(ex);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
