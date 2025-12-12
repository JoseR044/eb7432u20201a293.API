using ClickUp.Platform.u20201a293.Shared.Domain.Model.Entities;

namespace ClickUp.Platform.u20201a293.Shared.Domain.Model.Aggregates;

public abstract class AuditableAbstractAggregateRoot
{
    public DateTime CreatedAt { get; protected set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; protected set; } = DateTime.UtcNow;
}