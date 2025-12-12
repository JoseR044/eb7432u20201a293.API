using ClickUp.Platform.u20201a293.Space.Domain.Model.Aggregates;
using ClickUp.Platform.u20201a293.Space.Domain.Repositories;

namespace ClickUp.Platform.u20201a293.Space.Application.Internal.QueryServices
{
    public class SpaceQueryService
    {
        private readonly ISpaceRepository _repository;

        public SpaceQueryService(ISpaceRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Space>> GetAllAsync()
            => await _repository.ListAsync();
    }
}