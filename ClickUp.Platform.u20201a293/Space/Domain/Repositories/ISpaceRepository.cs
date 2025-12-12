using ClickUp.Platform.u20201a293.Shared.Domain.Repositories;
using ClickUp.Platform.u20201a293.Space.Domain.Model.Aggregates;

namespace ClickUp.Platform.u20201a293.Space.Domain.Repositories;

    public interface ISpaceRepository : IBaseRepository<Space>
    {
        Task<bool> ExistsByWorkSpaceIdAsync(int workSpaceId);
        Task<Space?> FindByWorkSpaceIdAsync(int workSpaceId);
    }
