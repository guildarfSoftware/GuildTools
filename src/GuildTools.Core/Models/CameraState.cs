namespace GuildTools.Core.Models;

public sealed class CameraState
{
    public Point Position { get; init; } = Point.Empty;
    public double Zoom { get; init; } = 1.0;
}
