using GuildTools.Core.Models;

namespace GuildTools.Rendering;

public sealed class CullingService
{
    public bool IsRoomVisible(Room room, Rect viewportWorldBounds)
    {
        return IsRectVisible(GetRoomBounds(room), viewportWorldBounds);
    }

    public bool IsEntityVisible(Entity entity, Rect viewportWorldBounds)
    {
        var bounds = new Rect(
            entity.Position.X - entity.Radius,
            entity.Position.Y - entity.Radius,
            entity.Radius * 2,
            entity.Radius * 2);
        return IsRectVisible(bounds, viewportWorldBounds);
    }

    public bool IsFreeWallVisible(FreeWall freeWall, Rect viewportWorldBounds)
    {
        if (freeWall.Graph.Nodes.Count == 0)
            return false;

        var xs = freeWall.Graph.Nodes.Select(node => node.Position.X).ToArray();
        var ys = freeWall.Graph.Nodes.Select(node => node.Position.Y).ToArray();
        var bounds = Rect.FromPoints(
            new Point(xs.Min(), ys.Min()),
            new Point(xs.Max(), ys.Max()));

        return IsRectVisible(bounds, viewportWorldBounds);
    }

    private static Rect GetRoomBounds(Room room)
    {
        if (room.Boundary.Nodes.Count == 0)
            return Rect.Empty;

        var xs = room.Boundary.Nodes.Select(node => node.Position.X).ToArray();
        var ys = room.Boundary.Nodes.Select(node => node.Position.Y).ToArray();
        return Rect.FromPoints(
            new Point(xs.Min(), ys.Min()),
            new Point(xs.Max(), ys.Max()));
    }

    private static bool IsRectVisible(Rect objectBounds, Rect viewportBounds)
    {
        if (objectBounds.IsEmpty || viewportBounds.IsEmpty)
            return false;

        return objectBounds.IntersectsWith(viewportBounds);
    }
}
