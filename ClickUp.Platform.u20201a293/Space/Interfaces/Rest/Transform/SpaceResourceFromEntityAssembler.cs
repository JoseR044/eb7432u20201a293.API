using ClickUp.Platform.u20201a293.Space.Domain.Model.Aggregates;
using ClickUp.Platform.u20201a293.Space.Interfaces.Rest.Resources;

namespace ClickUp.Platform.u20201a293.Space.Interfaces.Rest.Transform;

public static class SpaceResourceFromEntityAssembler
{
    public static SpaceResource ToResource(Space entity)
        => new()
        {
            Id = entity.Id,
            WorkSpaceId = entity.WorkSpaceId,
            Name = entity.Name,
            State = entity.State.ToString().ToUpperInvariant(),
            ColorTag = entity.ColorTag
        };

    public static IEnumerable<SpaceResource> ToResourceList(IEnumerable<Space> entities)
        => entities.Select(ToResource);
}