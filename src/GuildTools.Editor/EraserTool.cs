using GuildTools.Core.Models;
using GuildTools.Core.Services;

namespace GuildTools.Editor;

public sealed class EraserTool : ITool
{
    private readonly IGeometryService _geometry;
    private readonly IWallGraphService _wallGraph;

    public EraserTool() : this(new GeometryService(), new WallGraphService()) { }

    public EraserTool(IGeometryService geometry)
        : this(geometry, new WallGraphService()) { }

    public EraserTool(IGeometryService geometry, IWallGraphService wallGraph)
    {
        _geometry = geometry;
        _wallGraph = wallGraph;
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

        foreach (var freeWall in context.Map.FreeWalls.ToArray())
        {
            if (_wallGraph.HitTestEdge(freeWall.Graph, position, 12) != null)
            {
                context.History.Execute(new RemoveFreeWallCommand(context.Map, freeWall));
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
