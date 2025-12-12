using ClickUp.Platform.u20201a293.Shared.Infrastructure.Persistence.EFC;
using ClickUp.Platform.u20201a293.Shared.Infrastructure.Persistence.EFC.Repositories;
using ClickUp.Platform.u20201a293.Space.Domain.Model.Aggregates;
using ClickUp.Platform.u20201a293.Space.Domain.Repositories;
using Microsoft.EntityFrameworkCore;


namespace ClickUp.Platform.u20201a293.Space.Infrastructure.Persistence.EFC.Repositories;

public class SpaceRepository : BaseRepository<Space>, ISpaceRepository
{
    public SpaceRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<bool> ExistsByWorkSpaceIdAsync(int workSpaceId)
    {
        return await Entities.AnyAsync(x => x.WorkSpaceId == workSpaceId);
    }

    public async Task<Space?> FindByWorkSpaceIdAsync(int workSpaceId)
    {
        return await Entities.FirstOrDefaultAsync(x => x.WorkSpaceId == workSpaceId);
    }
}