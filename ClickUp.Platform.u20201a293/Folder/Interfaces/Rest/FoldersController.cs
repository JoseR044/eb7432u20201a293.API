using ClickUp.Platform.u20201a293.Folder.Application.Internal.CommandServices;
using ClickUp.Platform.u20201a293.Folder.Interfaces.Rest.Resources;
using ClickUp.Platform.u20201a293.Folder.Interfaces.Rest.Transform;
using Microsoft.AspNetCore.Mvc;

namespace ClickUp.Platform.u20201a293.Folder.Interfaces.Rest;

[ApiController]
[Route("api/v1/folders")]
public class FoldersController : ControllerBase
{
    private readonly FolderCommandService _folderCommandService;

    public FoldersController(FolderCommandService folderCommandService)
    {
        _folderCommandService = folderCommandService;
    }

    /// <summary>
    /// Registers a new folder.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(FolderResource), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] CreateFolderResource resource)
    {
        var command = FolderResourceFromEntityAssembler.ToCommand(resource);
        var folder = await _folderCommandService.Handle(command);
        var folderResource = FolderResourceFromEntityAssembler.ToResource(folder);

        return CreatedAtAction(nameof(Create), new { id = folderResource.Id }, folderResource);
    }
}