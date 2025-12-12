namespace ClickUp.Platform.u20201a293.Folder.Domain.Model.ValueObjects;

public record CreatedBy(string Value)
{
    public static CreatedBy From(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("CreatedBy value must be a non-empty string.", nameof(value));

        return new CreatedBy(value.Trim());
    }
}