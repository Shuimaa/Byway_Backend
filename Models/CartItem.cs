namespace Byway.Core.Models;

public class CartItem
{
    public int Id { get; set; }
    public string UserId { get; set; } = null!;
    public ApplicationUser? User { get; set; }
    public int CourseId { get; set; }
    public Course? Course { get; set; }
    public DateTime AddedAt { get; set; } = DateTime.UtcNow;
}
