namespace GuildTools.Core.Models;

public sealed class GridSettings
{
    public bool IsEnabled { get; init; } = false;
    public bool SnappingEnabled { get; init; } = false;
    public double CellSizeFeet { get; init; } = 5.0;
    public double PixelsPerFoot { get; init; } = 20.0;
}
