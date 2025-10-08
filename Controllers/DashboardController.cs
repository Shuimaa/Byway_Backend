using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Byway.Infrastructure;   // ✅ أُضيف هنا

namespace Byway.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class DashboardController : ControllerBase
{
    private readonly BywayDbContext _db;
    public DashboardController(BywayDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var instructorsCount = await _db.Instructors.CountAsync();
        var categoriesCount = await _db.Categories.CountAsync();
        var coursesCount = await _db.Courses.CountAsync();
        var monthTotal = await _db.Orders
            .Where(o => o.CreatedAt.Month == DateTime.UtcNow.Month && o.CreatedAt.Year == DateTime.UtcNow.Year)
            .SumAsync(o => o.TotalAmount);

        return Ok(new
        {
            instructorsCount,
            categoriesCount,
            coursesCount,
            monthTotal
        });
    }
}
