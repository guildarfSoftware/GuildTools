using System.Collections.Generic;
using GuildTools.Core.Models;

namespace GuildTools.Core.Services;

/// <summary>
/// Provides geometric operations for the map editor: hit-testing, intersections,
/// distances, and rectangle normalization.
/// </summary>
public interface IGeometryService
{
    /// <summary>
    /// Calculates the distance between two points in world space.
    /// </summary>
    double Distance(Point a, Point b);

    /// <summary>
    /// Calculates the squared distance between two points (faster when only comparing).
    /// </summary>
    double DistanceSquared(Point a, Point b);

    /// <summary>
    /// Returns the closest point on a line segment to a given point.
    /// </summary>
    Point ClosestPointOnSegment(Point point, Point segmentStart, Point segmentEnd);

    /// <summary>
    /// Calculates the distance from a point to a line segment.
    /// </summary>
    double DistanceToSegment(Point point, Point segmentStart, Point segmentEnd);

    /// <summary>
    /// Checks if a point is inside a polygon defined by a list of vertices.
    /// </summary>
    bool PointInPolygon(Point point, IReadOnlyList<Point> polygon);

    /// <summary>
    /// Checks if two axis-aligned rectangles intersect.
    /// </summary>
    bool RectanglesIntersect(Rect a, Rect b);

    /// <summary>
    /// Returns the intersection rectangle of two rectangles, or null if they don't intersect.
    /// </summary>
    Rect? IntersectRectangles(Rect a, Rect b);

    /// <summary>
    /// Normalizes a rectangle (ensures left < right and top < bottom).
    /// </summary>
    Rect NormalizeRectangle(Rect rect);

    /// <summary>
    /// Calculates the bounding box of a WallGraph.
    /// </summary>
    Rect GetWallGraphBounds(WallGraph graph);

    /// <summary>
    /// Calculates the bounding box of a room.
    /// </summary>
    Rect GetRoomBounds(Room room);

    /// <summary>
    /// Calculates the bounding box of an entity.
    /// </summary>
    Rect GetEntityBounds(Entity entity);

    /// <summary>
    /// Checks if a point is within a certain distance of a line segment.
    /// </summary>
    bool IsPointNearSegment(Point point, Point segmentStart, Point segmentEnd, double threshold);

    /// <summary>
    /// Calculates the angle of a line segment in radians.
    /// </summary>
    double GetSegmentAngle(Point start, Point end);

    /// <summary>
    /// Rotates a point around a center by a given angle (in radians).
    /// </summary>
    Point RotatePoint(Point point, Point center, double angleRadians);

    /// <summary>
    /// Calculates the area of a polygon defined by a list of vertices (using the shoelace formula).
    /// Returns positive for counter-clockwise, negative for clockwise.
    /// </summary>
    double CalculatePolygonArea(IReadOnlyList<Point> vertices);

    /// <summary>
    /// Checks if a polygon defined by vertices is clockwise.
    /// </summary>
    bool IsPolygonClockwise(IReadOnlyList<Point> vertices);
}