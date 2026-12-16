namespace GuildTools.Core.Models;

public enum LayerType
{
    Background,
    Rooms,
    FreeWalls,
    Entities,
    Overlays
}

public sealed class Layer
{
    public LayerType Type { get; init; }
    public bool IsVisible { get; init; } = true;
    public bool IsLocked { get; init; } = false;
}
