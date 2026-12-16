using GuildTools.Core.Models;

namespace GuildTools.Core.Services;

/// <summary>
/// Provides grid snapping functionality for aligning points to the grid.
/// </summary>
public interface ISnappingService
{
    /// <summary>
    /// Snaps a world position to the nearest grid point if snapping is enabled.
    /// </summary>
    Point Snap(Point worldPosition, GridSettings grid);

    /// <summary>
    /// Snaps a world position to the nearest grid point with a given threshold.
    /// If the distance to the nearest grid point exceeds the threshold, returns the original position.
    /// </summary>
    Point SnapWithThreshold(Point worldPosition, GridSettings grid, double threshold);

    /// <summary>
    /// Converts a distance in feet to world pixels.
    /// </summary>
    double FeetToPixels(double feet, GridSettings grid);

    /// <summary>
    /// Converts a distance in world pixels to feet.
    /// </summary>
    double PixelsToFeet(double pixels, GridSettings grid);

    /// <summary>
    /// Gets the grid cell size in world pixels.
    /// </summary>
    double GetCellSizePixels(GridSettings grid);

    /// <summary>
    /// Rounds a value to the nearest multiple of the grid cell size.
    /// </summary>
    double RoundToGrid(double value, GridSettings grid);
}