using GuildTools.Core.Models;
using GuildTools.Core.Services;

namespace GuildTools.Editor;

public sealed class SelectMoveTool : ITool
{
    private readonly IGeometryService _geometry;
    private Point _pressPosition;
    private Room? _selectedRoom;
    private Entity? _selectedEntity;

    public SelectMoveTool() : this(new GeometryService()) { }

    public SelectMoveTool(IGeometryService geometry)
    {
        _geometry = geometry;
    }

    public string Id => "select";

    public void OnPointerPressed(EditorContext context, Point position)
    {
        _pressPosition = position;
        _selectedRoom = null;
        _selectedEntity = null;
        context.Selection.Clear();

        foreach (var entity in context.Map.Entities)
        {
            if (_geometry.Distance(position, entity.Position) <= entity.Radius)
            {
                _selectedEntity = entity;
                context.Selection.SelectEntity(entity.Id);
                return;
            }
        }

        foreach (var room in context.Map.Rooms)
        {
            var vertices = room.Boundary.Nodes.Select(node => node.Position).ToArray();
            if (_geometry.PointInPolygon(position, vertices))
            {
                _selectedRoom = room;
                context.Selection.SelectRoom(room.Id);
                return;
            }
        }
    }

    public void OnPointerMoved(EditorContext context, Point position)
    {
    }

    public void OnPointerReleased(EditorContext context, Point position)
    {
        var delta = position - _pressPosition;
        if (_geometry.Distance(Point.Empty, delta) <= 0.001)
            return;

        if (_selectedRoom != null)
        {
            context.History.Execute(new MoveRoomCommand(_selectedRoom, delta));
            _selectedRoom = null;
        }
        else if (_selectedEntity != null)
        {
            context.History.Execute(new MoveEntityCommand(_selectedEntity, delta));
            _selectedEntity = null;
        }
    }
}
