using System.Collections.Generic;
using System.Linq;
using GuildTools.Core.Models;

namespace GuildTools.Core.Services;

/// <summary>
/// Provides geometric operations for the map editor: hit-testing, intersections,
/// distances, and rectangle normalization.
/// </summary>
public sealed class GeometryService : IGeometryService
{
    public double Distance(Point a, Point b)
    {
        var dx = b.X - a.X;
        var dy = b.Y - a.Y;
        return Math.Sqrt(dx * dx + dy * dy);
    }

    public double DistanceSquared(Point a, Point b)
    {
        var dx = b.X - a.X;
        var dy = b.Y - a.Y;
        return dx * dx + dy * dy;
    }

    public Point ClosestPointOnSegment(Point point, Point segmentStart, Point segmentEnd)
    {
        var dx = segmentEnd.X - segmentStart.X;
        var dy = segmentEnd.Y - segmentStart.Y;
        var lengthSquared = dx * dx + dy * dy;

        if (lengthSquared == 0)
            return segmentStart;

        var t = ((point.X - segmentStart.X) * dx + (point.Y - segmentStart.Y) * dy) / lengthSquared;
        t = Math.Max(0, Math.Min(1, t));

        return new Point(
            segmentStart.X + t * dx,
            segmentStart.Y + t * dy
        );
    }

    public double DistanceToSegment(Point point, Point segmentStart, Point segmentEnd)
    {
        var closest = ClosestPointOnSegment(point, segmentStart, segmentEnd);
        return Distance(point, closest);
    }

    public bool PointInPolygon(Point point, IReadOnlyList<Point> polygon)
    {
        if (polygon.Count < 3)
            return false;

        var inside = false;
        var j = polygon.Count - 1;

        for (var i = 0; i < polygon.Count; j = i++)
        {
            var pi = polygon[i];
            var pj = polygon[j];

            if ((pi.Y > point.Y) != (pj.Y > point.Y) &&
                point.X < (pj.X - pi.X) * (point.Y - pi.Y) / (pj.Y - pi.Y) + pi.X)
            {
                inside = !inside;
            }
        }

        return inside;
    }

    public bool RectanglesIntersect(Rect a, Rect b)
    {
        return a.IntersectsWith(b);
    }

    public Rect? IntersectRectangles(Rect a, Rect b)
    {
        return a.Intersect(b);
    }

    public Rect NormalizeRectangle(Rect rect)
    {
        return rect.Normalized();
    }

    public Rect GetWallGraphBounds(WallGraph graph)
    {
        if (graph.Nodes.Count == 0)
            return Rect.Empty;

        var minX = graph.Nodes.Min(n => n.Position.X);
        var minY = graph.Nodes.Min(n => n.Position.Y);
        var maxX = graph.Nodes.Max(n => n.Position.X);
        var maxY = graph.Nodes.Max(n => n.Position.Y);

        return new Rect(minX, minY, maxX - minX, maxY - minY);
    }

    public Rect GetRoomBounds(Room room)
    {
        return GetWallGraphBounds(room.Boundary);
    }

    public Rect GetEntityBounds(Entity entity)
    {
        var x = entity.Position.X - entity.Radius;
        var y = entity.Position.Y - entity.Radius;
        var size = entity.Radius * 2;
        return new Rect(x, y, size, size);
    }

    public bool IsPointNearSegment(Point point, Point segmentStart, Point segmentEnd, double threshold)
    {
        return DistanceToSegment(point, segmentStart, segmentEnd) <= threshold;
    }

    public double GetSegmentAngle(Point start, Point end)
    {
        return Math.Atan2(end.Y - start.Y, end.X - start.X);
    }

    public Point RotatePoint(Point point, Point center, double angleRadians)
    {
        var cos = Math.Cos(angleRadians);
        var sin = Math.Sin(angleRadians);
        var dx = point.X - center.X;
        var dy = point.Y - center.Y;

        return new Point(
            center.X + dx * cos - dy * sin,
            center.Y + dx * sin + dy * cos
        );
    }

    public double CalculatePolygonArea(IReadOnlyList<Point> vertices)
    {
        if (vertices.Count < 3)
            return 0;

        double area = 0;
        for (var i = 0; i < vertices.Count; i++)
        {
            var j = (i + 1) % vertices.Count;
            area += vertices[i].X * vertices[j].Y;
            area -= vertices[j].X * vertices[i].Y;
        }

        return area / 2.0;
    }

    public bool IsPolygonClockwise(IReadOnlyList<Point> vertices)
    {
        return CalculatePolygonArea(vertices) < 0;
    }
}