using GuildTools.Core.Models;
using GuildTools.Core.Services;

namespace GuildTools.Editor;

public sealed class SelectMoveTool : ITool
{
    private readonly IGeometryService _geometry;
    private readonly IWallGraphService _wallGraph;
    private Point _pressPosition;
    private Room? _selectedRoom;
    private Entity? _selectedEntity;
    private WallGraph? _pendingSubdivideGraph;
    private WallEdge? _pendingSubdivideEdge;
    private SubdivideEdgeCommand? _subdivideCommand;
    private bool _edgeDragStarted;
    private double _edgeHitThreshold = 12;

    public SelectMoveTool() : this(new GeometryService(), new WallGraphService()) { }

    public SelectMoveTool(IGeometryService geometry)
        : this(geometry, new WallGraphService()) { }

    public SelectMoveTool(IGeometryService geometry, IWallGraphService wallGraph)
    {
        _geometry = geometry;
        _wallGraph = wallGraph;
    }

    public string Id => "select";

    public void SetEdgeHitThreshold(double worldThreshold)
    {
        _edgeHitThreshold = worldThreshold > 0
            ? worldThreshold
            : 12;
    }

    public void OnPointerPressed(EditorContext context, Point position)
    {
        _pressPosition = position;
        _selectedRoom = null;
        _selectedEntity = null;
        _pendingSubdivideGraph = null;
        _pendingSubdivideEdge = null;
        _subdivideCommand = null;
        _edgeDragStarted = false;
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
            var edge = _wallGraph.HitTestEdge(room.Boundary, position, _edgeHitThreshold);
            if (edge != null)
            {
                _pendingSubdivideGraph = room.Boundary;
                _pendingSubdivideEdge = edge;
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

        foreach (var freeWall in context.Map.FreeWalls)
        {
            var edge = _wallGraph.HitTestEdge(freeWall.Graph, position, _edgeHitThreshold);
            if (edge != null)
            {
                _pendingSubdivideGraph = freeWall.Graph;
                _pendingSubdivideEdge = edge;
                return;
            }
        }
    }

    public void OnPointerMoved(EditorContext context, Point position)
    {
        if (_pendingSubdivideGraph == null || _pendingSubdivideEdge == null)
            return;

        if (_geometry.Distance(_pressPosition, position) < 4)
            return;

        if (!_edgeDragStarted)
        {
            _subdivideCommand = new SubdivideEdgeCommand(
                _pendingSubdivideGraph,
                _pendingSubdivideEdge.Id,
                position,
                _wallGraph);
            context.History.Execute(_subdivideCommand);
            _edgeDragStarted = true;
        }
        else
        {
            _subdivideCommand!.MoveTo(position);
        }
    }

    public void OnPointerReleased(EditorContext context, Point position)
    {
        if (_pendingSubdivideGraph != null)
        {
            _pendingSubdivideGraph = null;
            _pendingSubdivideEdge = null;
            _subdivideCommand = null;
            _edgeDragStarted = false;
            return;
        }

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
