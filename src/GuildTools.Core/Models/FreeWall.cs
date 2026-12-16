namespace GuildTools.Core.Models;

public sealed class FreeWall
{
    public string Id { get; init; } = string.Empty;
    public WallGraph Graph { get; init; } = new();
    public Color WallColor { get; init; } = new(60, 60, 60, 255);
    public double WallThickness { get; init; } = 4.0;
}
