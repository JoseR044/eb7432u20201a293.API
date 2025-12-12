
namespace ClickUp.Platform.u20201a293.Shared.Domain.Model.Entities;

public abstract class AuditableModel
{
    public DateTime CreatedAt { get; protected set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; protected set; } = DateTime.UtcNow;
}