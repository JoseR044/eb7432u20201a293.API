
using ClickUp.Platform.u20201a293.Folder.Domain.Model.ValueObjects;
using ClickUp.Platform.u20201a293.Shared.Domain.Model.Aggregates;

namespace ClickUp.Platform.u20201a293.Folder.Domain.Model.Aggregates;

public class Folder : AuditableAbstractAggregateRoot
{
    public int Id { get; private set; }

    /// <summary>
    /// Space identifier (workSpaceId value).
    /// </summary>
    public int SpaceId { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string Description { get; private set; } = string.Empty;

    public EVisibilityType VisibilityType { get; private set; }

    public CreatedBy CreatedBy { get; private set; } = CreatedBy.From("system");

    public DateTime GeneratedAt { get; private set; }

    // Primitive fields for EF Core mapping of value object
    public string CreatedByValue { get; private set; } = string.Empty;

    protected Folder() { }

    public Folder(
        int spaceId,
        string name,
        string description,
        EVisibilityType visibilityType,
        CreatedBy createdBy,
        DateTime generatedAt)
    {
        SpaceId = spaceId;
        Name = name;
        Description = description;
        VisibilityType = visibilityType;
        CreatedBy = createdBy;
        CreatedByValue = createdBy.Value;
        GeneratedAt = generatedAt;
    }
}