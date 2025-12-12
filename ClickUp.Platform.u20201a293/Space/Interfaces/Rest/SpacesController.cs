using ClickUp.Platform.u20201a293.Shared.Domain.Repositories;
using ClickUp.Platform.u20201a293.Space.Application.Internal.QueryServices;
using ClickUp.Platform.u20201a293.Space.Interfaces.Rest.Transform;
using Microsoft.AspNetCore.Mvc;

namespace ClickUp.Platform.u20201a293.Space.Interfaces.Rest;

[ApiController]
[Route("api/v1/spaces")]
public class SpacesController : ControllerBase
{
    private readonly SpaceQueryService _spaceQueryService;
    private readonly IUnitOfWork _unitOfWork;

    public SpacesController(SpaceQueryService spaceQueryService, IUnitOfWork unitOfWork)
    {
        _spaceQueryService = spaceQueryService;
        _unitOfWork = unitOfWork;
    }

    /// <summary>
    /// Gets the list of spaces.
    /// </summary>
    /// <returns>Collection of spaces.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<object>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var spaces = await _spaceQueryService.GetAllSpacesAsync();
        var resources = SpaceResourceFromEntityAssembler.ToResourceList(spaces);
        return Ok(resources);
    }
}