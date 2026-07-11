namespace CyberBoard.Core.Models;

public class LayerFolder
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public List<Layer> ChildLayers { get; set; } = [];
    public List<LayerFolder> ChildFolders { get; set; } = [];
}
