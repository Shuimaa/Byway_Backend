using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Byway.Core.Models;

namespace Byway.Infrastructure;

public class BywayDbContext : IdentityDbContext<ApplicationUser>
{
    public BywayDbContext(DbContextOptions<BywayDbContext> options) : base(options) { }

    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Instructor> Instructors => Set<Instructor>();
    public DbSet<CartItem> CartItems => Set<CartItem>();
    public DbSet<Order> Orders => Set<Order>();
}
