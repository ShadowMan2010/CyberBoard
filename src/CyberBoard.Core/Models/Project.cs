namespace CyberBoard.Core.Models;

public class Project
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public List<Notebook> Notebooks { get; set; } = [];
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime ModifiedAt { get; set; } = DateTime.UtcNow;
    public string Description { get; set; } = string.Empty;
    public string? CoverImagePath { get; set; }
    public string? FilePath { get; set; }
}
