using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Byway.Core.Models;
using Byway.Infrastructure;   // ✅ أُضيف هنا

namespace Byway.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CartController : ControllerBase
{
    private readonly BywayDbContext _db;
    public CartController(BywayDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var items = await _db.CartItems.Include(c => c.Course).ToListAsync();
        return Ok(items);
    }

    [HttpPost("{courseId}")]
    public async Task<IActionResult> Add(int courseId)
    {
        if (_db.CartItems.Any(c => c.CourseId == courseId))
            return BadRequest("Already in cart");

        _db.CartItems.Add(new CartItem { CourseId = courseId });
        await _db.SaveChangesAsync();
        return Ok();
    }

    [HttpDelete("{courseId}")]
    public async Task<IActionResult> Remove(int courseId)
    {
        var ex = await _db.CartItems.FirstOrDefaultAsync(c => c.CourseId == courseId);
        if (ex == null) return NotFound();

        _db.CartItems.Remove(ex);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
