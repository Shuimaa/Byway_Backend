namespace Byway.Core.Models;

public class Course
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;
    public decimal Price { get; set; }
    public double Rating { get; set; }
    public int CategoryId { get; set; }
    public Category? Category { get; set; }
    public int InstructorId { get; set; }
    public Instructor? Instructor { get; set; }
    public string? ImagePath { get; set; } // store path string per spec
    public bool IsBought { get; set; } = false;
}
