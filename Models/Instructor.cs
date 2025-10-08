namespace Byway.Core.Models;

public class Instructor
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string JobTitle { get; set; } = null!; // can be enum in future
    public string? Bio { get; set; }
    public string? ImagePath { get; set; }
}
