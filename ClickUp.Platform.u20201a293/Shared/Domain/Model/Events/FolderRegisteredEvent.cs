using ClickUp.Platform.u20201a293.Shared.Domain.Model.Events;

namespace ClickUp.Platform.u20201a293.Shared.Domain.Model.Events;

public record FolderRegisteredEvent(int SpaceId, string Name) : IEvent;