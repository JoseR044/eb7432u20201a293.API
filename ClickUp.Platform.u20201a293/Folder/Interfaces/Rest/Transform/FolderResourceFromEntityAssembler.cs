using ClickUp.Platform.u20201a293.Folder.Domain.Model.Aggregates;
using ClickUp.Platform.u20201a293.Folder.Domain.Model.Commands;
using ClickUp.Platform.u20201a293.Folder.Interfaces.Rest.Resources;


namespace ClickUp.Platform.u20201a293.Folder.Interfaces.Rest.Transform;

public static class FolderResourceFromEntityAssembler
{
    public static FolderResource ToResource(Folder entity)
        => new()
        {
            Id = entity.Id,
            SpaceId = entity.SpaceId,
            Name = entity.Name,
            Description = entity.Description,
            VisibilityType = entity.VisibilityType.ToString().ToUpperInvariant(),
            CreatedBy = entity.CreatedByValue,
            GeneratedAt = entity.GeneratedAt.ToString("yyyy-MM-dd HH:mm:ss")
        };
    public static CreateFolderCommand ToCommand(CreateFolderResource resource)
        => new(
            resource.SpaceId,
            resource.Name,
            resource.Description,
            resource.VisibilityType,
            resource.CreatedBy,
            resource.GeneratedAt);

    
}