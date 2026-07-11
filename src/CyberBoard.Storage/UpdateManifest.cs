namespace CyberBoard.Storage;

public class UpdateManifest
{
    public string? StagedVersion { get; set; }
    public string? StagedPackagePath { get; set; }
    public DateTime DownloadedAt { get; set; }
    public bool IsStaged { get; set; }
    public bool ApplyOnNextLaunch { get; set; }
}