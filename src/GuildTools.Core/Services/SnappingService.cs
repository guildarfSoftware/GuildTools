using GuildTools.Core.Models;

namespace GuildTools.Core.Services;

/// <summary>
/// Provides grid snapping functionality for aligning points to the grid.
/// </summary>
public sealed class SnappingService : ISnappingService
{
    private readonly IGeometryService _geometryService;

    public SnappingService() : this(new GeometryService())
    {
    }

    public SnappingService(IGeometryService geometryService)
    {
        _geometryService = geometryService;
    }

    public Point Snap(Point worldPosition, GridSettings grid)
    {
        if (!grid.SnappingEnabled)
            return worldPosition;

        var cellSize = GetCellSizePixels(grid);
        return new Point(
            RoundToGrid(worldPosition.X, grid),
            RoundToGrid(worldPosition.Y, grid)
        );
    }

    public Point SnapWithThreshold(Point worldPosition, GridSettings grid, double threshold)
    {
        if (!grid.SnappingEnabled)
            return worldPosition;

        var snapped = Snap(worldPosition, grid);
        var distance = _geometryService.Distance(worldPosition, snapped);

        return distance <= threshold ? snapped : worldPosition;
    }

    public double FeetToPixels(double feet, GridSettings grid)
    {
        return feet * grid.PixelsPerFoot;
    }

    public double PixelsToFeet(double pixels, GridSettings grid)
    {
        return pixels / grid.PixelsPerFoot;
    }

    public double GetCellSizePixels(GridSettings grid)
    {
        return grid.CellSizeFeet * grid.PixelsPerFoot;
    }

    public double RoundToGrid(double value, GridSettings grid)
    {
        var cellSize = GetCellSizePixels(grid);
        return Math.Round(value / cellSize) * cellSize;
    }
}