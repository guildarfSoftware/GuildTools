using GuildTools.Core.Models;
using SkiaSharp;

namespace GuildTools.Rendering;

public sealed class MapRenderer
{
    private readonly GridRenderer _gridRenderer = new();

    public void Render(SKCanvas canvas, Map map, Viewport viewport)
    {
        canvas.Clear(new SKColor(24, 27, 31));

        _gridRenderer.Render(canvas, viewport, map.Grid);

        var roomLayer = map.Layers.FirstOrDefault(layer => layer.Type == LayerType.Rooms);
        if (roomLayer?.IsVisible != false)
        {
            foreach (var room in map.Rooms)
            {
                RenderRoom(canvas, room, viewport);
            }
        }
    }

    private static void RenderRoom(SKCanvas canvas, Room room, Viewport viewport)
    {
        if (room.Boundary.Nodes.Count < 3)
            return;

        var orderedNodes = OrderClosedGraphNodes(room.Boundary);
        if (orderedNodes.Count < 3)
            return;

        using var path = new SKPath();
        var firstScreen = viewport.WorldToScreen(orderedNodes[0].Position);
        path.MoveTo((float)firstScreen.X, (float)firstScreen.Y);

        foreach (var node in orderedNodes.Skip(1))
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

    private static IReadOnlyList<WallNode> OrderClosedGraphNodes(WallGraph graph)
    {
        if (graph.Nodes.Count == 0)
            return Array.Empty<WallNode>();

        var ordered = new List<WallNode>();
        var remainingEdges = graph.Edges.ToList();
        var start = graph.Nodes[0];
        var current = start;

        ordered.Add(current);

        while (remainingEdges.Count > 0)
        {
            var edgeIndex = remainingEdges.FindIndex(edge =>
                edge.StartNodeId == current.Id || edge.EndNodeId == current.Id);

            if (edgeIndex < 0)
                break;

            var edge = remainingEdges[edgeIndex];
            remainingEdges.RemoveAt(edgeIndex);

            var nextId = edge.StartNodeId == current.Id
                ? edge.EndNodeId
                : edge.StartNodeId;
            var next = graph.Nodes.FirstOrDefault(node => node.Id == nextId);

            if (next == null)
                break;

            ordered.Add(next);
            current = next;

            if (current.Id == start.Id)
                break;
        }

        if (ordered.Count > 1 && ordered[^1].Id == start.Id)
            ordered.RemoveAt(ordered.Count - 1);

        foreach (var node in graph.Nodes)
        {
            if (ordered.All(orderedNode => orderedNode.Id != node.Id))
                ordered.Add(node);
        }

        return ordered;
    }
}
