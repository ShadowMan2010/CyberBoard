namespace CyberBoard.Core.Models;

public class Notebook
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public List<Page> Pages { get; set; } = [];
    public string? CoverImagePath { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime ModifiedAt { get; set; } = DateTime.UtcNow;
    public List<string> Tags { get; set; } = [];
    public bool IsPinned { get; set; }
    public string? FolderPath { get; set; }
}
