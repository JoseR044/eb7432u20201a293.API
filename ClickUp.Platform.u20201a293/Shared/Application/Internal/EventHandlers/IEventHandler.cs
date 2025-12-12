using ClickUp.Platform.u20201a293.Shared.Domain.Model.Events;

namespace ClickUp.Platform.u20201a293.Shared.Application.Internal.EventHandlers;

public interface IEventHandler<in TEvent> where TEvent : IEvent
{
    Task HandleAsync(TEvent @event);
}

