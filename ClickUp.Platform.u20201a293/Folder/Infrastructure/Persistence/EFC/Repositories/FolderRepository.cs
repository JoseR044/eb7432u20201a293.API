using ClickUp.Platform.u20201a293.Folder.Domain.Model.Aggregates;
using ClickUp.Platform.u20201a293.Folder.Domain.Repositories;
using ClickUp.Platform.u20201a293.Shared.Infrastructure.Persistence.EFC;
using ClickUp.Platform.u20201a293.Shared.Infrastructure.Persistence.EFC.Repositories;

namespace ClickUp.Platform.u20201a293.Folder.Infrastructure.Persistence.EFC.Repositories;

public class FolderRepository : BaseRepository<Folder>, IFolderRepository
{
    public FolderRepository(AppDbContext context) : base(context)
    {
    }
}