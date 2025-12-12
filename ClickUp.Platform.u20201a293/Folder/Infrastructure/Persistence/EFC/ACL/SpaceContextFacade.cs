using ClickUp.Platform.u20201a293.Folder.Application.Internal.ACL;
using ClickUp.Platform.u20201a293.Space.Domain.Repositories;

namespace ClickUp.Platform.u20201a293.Folder.Infrastructure.Persistence.EFC.ACL;

public class SpaceContextFacade : ISpaceContextFacade
{
    private readonly ISpaceRepository _spaceRepository;

    public SpaceContextFacade(ISpaceRepository spaceRepository)
    {
        _spaceRepository = spaceRepository;
    }

    public async Task<bool> ExistsSpaceForWorkSpaceIdAsync(int workSpaceId)
    {
        return await _spaceRepository.ExistsByWorkSpaceIdAsync(workSpaceId);
    }
}