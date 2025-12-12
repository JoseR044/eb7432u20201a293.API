using System.Globalization;
using ClickUp.Platform.u20201a293.Folder.Application.Internal.ACL;
using ClickUp.Platform.u20201a293.Folder.Domain.Model.Aggregates;
using ClickUp.Platform.u20201a293.Folder.Domain.Model.Commands;
using ClickUp.Platform.u20201a293.Folder.Domain.Model.ValueObjects;
using ClickUp.Platform.u20201a293.Folder.Domain.Repositories;
using ClickUp.Platform.u20201a293.Shared.Domain.Model.Events;
using ClickUp.Platform.u20201a293.Shared.Domain.Repositories;
using ClickUp.Platform.u20201a293.Shared.Application.Internal.EventHandlers;

namespace ClickUp.Platform.u20201a293.Folder.Application.Internal.CommandServices;

public class FolderCommandService
{
    private readonly IFolderRepository _folderRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ISpaceContextFacade _spaceContextFacade;
    private readonly IEventHandler<FolderRegisteredEvent> _folderRegisteredEventHandler;

    public FolderCommandService(
        IFolderRepository folderRepository,
        IUnitOfWork unitOfWork,
        ISpaceContextFacade spaceContextFacade,
        IEventHandler<FolderRegisteredEvent> folderRegisteredEventHandler)
    {
        _folderRepository = folderRepository;
        _unitOfWork = unitOfWork;
        _spaceContextFacade = spaceContextFacade;
        _folderRegisteredEventHandler = folderRegisteredEventHandler;
    }

    public async Task<Folder> Handle(CreateFolderCommand command)
    {
       
        if (!DateTime.TryParseExact(
                command.GeneratedAt,
                "yyyy-MM-dd HH:mm:ss",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var generatedAt))
        {
            throw new ArgumentException("generatedAt must follow format yyyy-MM-dd HH:mm:ss.", nameof(command.GeneratedAt));
        }

        if (generatedAt > DateTime.UtcNow)
            throw new ArgumentException("generatedAt cannot be greater than current date and time.", nameof(command.GeneratedAt));

   
        if (!Enum.TryParse<EVisibilityType>(command.VisibilityType, true, out var visibilityType))
            throw new ArgumentException("Invalid visibilityType value.", nameof(command.VisibilityType));

       
        var createdBy = CreatedBy.From(command.CreatedBy);

    
        var spaceExists = await _spaceContextFacade.ExistsSpaceForWorkSpaceIdAsync(command.SpaceId);
        if (!spaceExists)
            throw new ArgumentException("spaceId does not correspond to a valid workspace.", nameof(command.SpaceId));

        var folder = new Folder(
            command.SpaceId,
            command.Name,
            command.Description,
            visibilityType,
            createdBy,
            generatedAt);

        await _folderRepository.AddAsync(folder);
        await _unitOfWork.CompleteAsync();

        
        var integrationEvent = new FolderRegisteredEvent(command.SpaceId, command.Name);
        await _folderRegisteredEventHandler.HandleAsync(integrationEvent);

        return folder;
    }
}