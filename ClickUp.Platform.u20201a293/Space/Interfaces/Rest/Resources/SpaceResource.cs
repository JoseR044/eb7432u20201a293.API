namespace ClickUp.Platform.u20201a293.Space.Interfaces.Rest.Resources;

public class SpaceResource
{
    public int Id { get; set; }

    public int WorkSpaceId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string State { get; set; } = string.Empty;

    public string ColorTag { get; set; } = string.Empty;
}