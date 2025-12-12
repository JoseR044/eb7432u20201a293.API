namespace ClickUp.Platform.u20201a293.Folder.Domain.Model.Commands;

public record CreateFolderCommand(
    int SpaceId,
    string Name,
    string Description,
    string VisibilityType,
    string CreatedBy,
    string GeneratedAt);