namespace GuildTools.Core.Models;

public sealed class Entity
{
    public string Id { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public Point Position { get; init; }
    public Color FillColor { get; init; } = new(0, 128, 255, 255);
    public double Radius { get; init; } = 16.0;
}
