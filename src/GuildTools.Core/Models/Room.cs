namespace GuildTools.Core.Models;

public sealed class Room
{
    public string Id { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public WallGraph Boundary { get; init; } = new();
    public Color FillColor { get; init; } = new(128, 128, 128, 255);
    public Color WallColor { get; init; } = new(60, 60, 60, 255);
    public double WallThickness { get; init; } = 4.0;
}
