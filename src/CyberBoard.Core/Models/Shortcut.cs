namespace CyberBoard.Core.Models;

public class Shortcut
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string KeyCombination { get; set; } = string.Empty;
    public string ActionName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}
