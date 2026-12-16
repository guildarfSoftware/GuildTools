using GuildTools.Core.Models;
using SkiaSharp;

namespace GuildTools.Rendering;

public sealed class MapRenderer
{
    private readonly GridRenderer _gridRenderer = new();
    private readonly EntityRenderer _entityRenderer = new();
    private readonly CullingService _culling = new();

    public void Render(SKCanvas canvas, Map map, Viewport viewport)
    {
        canvas.Clear(new SKColor(24, 27, 31));

        _gridRenderer.Render(canvas, viewport, map.Grid);

        var viewportBounds = GetViewportWorldBounds(viewport);

        foreach (var room in map.Rooms)
        {
            if (_culling.IsRoomVisible(room, viewportBounds))
                RenderRoom(canvas, room, viewport);
        }

        foreach (var freeWall in map.FreeWalls)
        {
            if (_culling.IsFreeWallVisible(freeWall, viewportBounds))
                RenderFreeWall(canvas, freeWall, viewport);
        }

        foreach (var entity in map.Entities)
        {
            if (_culling.IsEntityVisible(entity, viewportBounds))
                _entityRenderer.Render(canvas, entity, viewport);
        }
    }

    private static Rect GetViewportWorldBounds(Viewport viewport)
    {
        var topLeft = viewport.ScreenToWorld(Point.Empty);
        var bottomRight = viewport.ScreenToWorld(new Point(viewport.Width, viewport.Height));
        return Rect.FromPoints(topLeft, bottomRight);
    }

    private static void RenderFreeWall(SKCanvas canvas, FreeWall freeWall, Viewport viewport)
    {
        if (freeWall.Graph.Nodes.Count < 2)
            return;

        using var path = new SKPath();
        var first = viewport.WorldToScreen(freeWall.Graph.Nodes[0].Position);
        path.MoveTo((float)first.X, (float)first.Y);

        foreach (var edge in freeWall.Graph.Edges)
        {
            var startNode = freeWall.Graph.Nodes.FirstOrDefault(node => node.Id == edge.StartNodeId);
            var endNode = freeWall.Graph.Nodes.FirstOrDefault(node => node.Id == edge.EndNodeId);
            if (startNode == null || endNode == null)
                continue;

            var end = viewport.WorldToScreen(endNode.Position);
            path.LineTo((float)end.X, (float)end.Y);
        }

        using var paint = new SKPaint
        {
            Color = new SKColor(
                freeWall.WallColor.R,
                freeWall.WallColor.G,
                freeWall.WallColor.B,
                freeWall.WallColor.A),
            StrokeWidth = (float)(freeWall.WallThickness * viewport.Camera.Zoom),
            Style = SKPaintStyle.Stroke,
            IsAntialias = true
        };
        canvas.DrawPath(path, paint);
    }

    private static void RenderRoom(SKCanvas canvas, Room room, Viewport viewport)
    {
        if (room.Boundary.Nodes.Count < 3)
            return;

        using var path = new SKPath();
        var firstNode = room.Boundary.Nodes[0];
        var firstScreen = viewport.WorldToScreen(firstNode.Position);
        path.MoveTo((float)firstScreen.X, (float)firstScreen.Y);

        foreach (var node in room.Boundary.Nodes.Skip(1))
        {
            var screen = viewport.WorldToScreen(node.Position);
            path.LineTo((float)screen.X, (float)screen.Y);
        }

        path.Close();

        using var fill = new SKPaint
        {
            Color = new SKColor(room.FillColor.R, room.FillColor.G, room.FillColor.B, room.FillColor.A),
            Style = SKPaintStyle.Fill
        };
        canvas.DrawPath(path, fill);

        using var wall = new SKPaint
        {
            Color = new SKColor(room.WallColor.R, room.WallColor.G, room.WallColor.B, room.WallColor.A),
            StrokeWidth = (float)(room.WallThickness * viewport.Camera.Zoom),
            Style = SKPaintStyle.Stroke,
            IsAntialias = true
        };
        canvas.DrawPath(path, wall);
    }
}
