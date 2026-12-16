using GuildTools.Core.Models;
using GuildTools.Core.Services;

namespace GuildTools.Editor;

public sealed class EraserTool : ITool
{
    private readonly IGeometryService _geometry;

    public EraserTool() : this(new GeometryService()) { }

    public EraserTool(IGeometryService geometry)
    {
        _geometry = geometry;
    }

    public string Id => "eraser";

    public void OnPointerPressed(EditorContext context, Point position)
    {
        foreach (var entity in context.Map.Entities.ToArray())
        {
            if (_geometry.Distance(position, entity.Position) <= entity.Radius)
            {
                context.History.Execute(new RemoveEntityCommand(context.Map, entity));
                return;
            }
        }

        foreach (var room in context.Map.Rooms.ToArray())
        {
            var vertices = room.Boundary.Nodes.Select(node => node.Position).ToArray();
            if (_geometry.PointInPolygon(position, vertices))
            {
                context.History.Execute(new RemoveRoomCommand(context.Map, room));
                return;
            }
        }
    }

    public void OnPointerMoved(EditorContext context, Point position) { }
    public void OnPointerReleased(EditorContext context, Point position) { }
}
