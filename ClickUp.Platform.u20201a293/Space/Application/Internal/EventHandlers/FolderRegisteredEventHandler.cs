using ClickUp.Platform.u20201a293.Shared.Application.Internal.EventHandlers;
using ClickUp.Platform.u20201a293.Shared.Domain.Model.Events;
using ClickUp.Platform.u20201a293.Space.Domain.Repositories;

namespace ClickUp.Platform.u20201a293.Space.Application.Internal.EventHandlers;

public class FolderRegisteredEventHandler : IEventHandler<FolderRegisteredEvent>
{
    private readonly ISpaceRepository _spaceRepository;

    public FolderRegisteredEventHandler(ISpaceRepository spaceRepository)
    {
        _spaceRepository = spaceRepository;
    }

    public async Task HandleAsync(FolderRegisteredEvent @event)
    {
        var space = await _spaceRepository.FindByWorkSpaceIdAsync(@event.SpaceId);
        if (space is null) return;

       
        space.UpdateName(@event.Name);
        _spaceRepository.Update(space);
      
    }
}