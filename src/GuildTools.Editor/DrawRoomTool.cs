using GuildTools.Core.Models;
using GuildTools.Core.Services;

namespace GuildTools.Editor;

public sealed class DrawRoomTool : ITool
{
    private readonly ISnappingService _snapping;
    private Point _start;

    public DrawRoomTool() : this(new SnappingService()) { }

    public DrawRoomTool(ISnappingService snapping)
    {
        _snapping = snapping;
    }

    public string Id => "room";

    public void OnPointerPressed(EditorContext context, Point position)
    {
        _start = _snapping.Snap(position, context.Map.Grid);
    }

    public void OnPointerMoved(EditorContext context, Point position)
    {
    }

    public void OnPointerReleased(EditorContext context, Point position)
    {
        var end = _snapping.Snap(position, context.Map.Grid);
        var rect = Rect.FromPoints(_start, end);

        if (rect.Width < 1 || rect.Height < 1)
            return;

        var nodes = new List<WallNode>
        {
            new() { Id = "n1", Position = rect.TopLeft },
            new() { Id = "n2", Position = rect.TopRight },
            new() { Id = "n3", Position = rect.BottomRight },
            new() { Id = "n4", Position = rect.BottomLeft }
        };

        var room = new Room
        {
            Id = Guid.NewGuid().ToString(),
            Name = "Room",
            Boundary = new WallGraph
            {
                Nodes = nodes,
                Edges =
                {
                    new WallEdge { Id = "e1", StartNodeId = "n1", EndNodeId = "n2" },
                    new WallEdge { Id = "e2", StartNodeId = "n2", EndNodeId = "n3" },
                    new WallEdge { Id = "e3", StartNodeId = "n3", EndNodeId = "n4" },
                    new WallEdge { Id = "e4", StartNodeId = "n4", EndNodeId = "n1" }
                }
            }
        };

        context.History.Execute(new AddRoomCommand(context.Map, room));
    }
}
