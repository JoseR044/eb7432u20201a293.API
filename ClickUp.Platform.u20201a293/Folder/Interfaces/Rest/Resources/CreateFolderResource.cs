namespace ClickUp.Platform.u20201a293.Folder.Interfaces.Rest.Resources;

public class CreateFolderResource
{
    public int SpaceId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string VisibilityType { get; set; } = string.Empty;

    public string CreatedBy { get; set; } = string.Empty;

    public string GeneratedAt { get; set; } = string.Empty;
}