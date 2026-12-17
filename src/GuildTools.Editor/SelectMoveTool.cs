using GuildTools.Core.Models;
using GuildTools.Core.Services;

namespace GuildTools.Editor;

public sealed class SelectMoveTool : ITool
{
    private readonly IGeometryService _geometry;
    private readonly IWallGraphService _wallGraph;
    private readonly ISnappingService _snapping;

    private Point _pressPosition;
    private Room? _selectedRoom;
    private Entity? _selectedEntity;
    private WallNode? _selectedNode;
    private MoveNodeCommand? _moveNodeCommand;

    private WallGraph? _pendingSubdivideGraph;
    private WallEdge? _pendingSubdivideEdge;
    private Point? _edgePreviewPosition;

    private bool _isMarquee;
    private Point _marqueeStart;
    private Point _marqueeCurrent;
    private Point _selectionMoveStart;
    private bool _isSelectionMove;

    private double _edgeHitThreshold = 12;

    public Room? MovingRoom { get; private set; }
    public Entity? MovingEntity { get; private set; }
    public Point MovePreviewDelta { get; private set; }
    public WallGraph? EdgePreviewGraph { get; private set; }
    public WallEdge? EdgePreviewEdge { get; private set; }
    public Point? EdgePreviewPosition
    {
        get => _edgePreviewPosition;
        private set => _edgePreviewPosition = value;
    }
    public Point? NodePreviewPosition { get; private set; }
    public Rect? MarqueePreview { get; private set; }

    public SelectMoveTool() : this(new GeometryService(), new WallGraphService(), new SnappingService()) { }

    public SelectMoveTool(IGeometryService geometry)
        : this(geometry, new WallGraphService(), new SnappingService()) { }

    public SelectMoveTool(IGeometryService geometry, IWallGraphService wallGraph)
        : this(geometry, wallGraph, new SnappingService()) { }

    public SelectMoveTool(IGeometryService geometry, IWallGraphService wallGraph, ISnappingService snapping)
    {
        _geometry = geometry;
        _wallGraph = wallGraph;
        _snapping = snapping;
    }

    public string Id => "select";

    public void SetEdgeHitThreshold(double worldThreshold)
    {
        _edgeHitThreshold = worldThreshold > 0 ? worldThreshold : 12;
    }

    public void OnPointerPressed(EditorContext context, Point position)
    {
        ResetInteractionState();
        _pressPosition = position;
        context.Selection.Clear();

        foreach (var room in context.Map.Rooms)
        {
            var node = _wallGraph.HitTestNode(room.Boundary, position, 10);
            if (node != null)
            {
                _selectedNode = node;
                return;
            }
        }

        foreach (var freeWall in context.Map.FreeWalls)
        {
            var node = _wallGraph.HitTestNode(freeWall.Graph, position, 10);
            if (node != null)
            {
                _selectedNode = node;
                return;
            }
        }

        foreach (var entity in context.Map.Entities)
        {
            if (_geometry.Distance(position, entity.Position) <= entity.Radius)
            {
                _selectedEntity = entity;
                MovingEntity = entity;
                context.Selection.SelectEntity(entity.Id);
                return;
            }
        }

        foreach (var roomId in context.Selection.RoomIds)
        {
            var room = context.Map.Rooms.FirstOrDefault(item => item.Id == roomId);
            if (room != null && _geometry.PointInPolygon(position, room.Boundary.Nodes.Select(node => node.Position).ToArray()))
            {
                _isSelectionMove = true;
                _selectionMoveStart = position;
                return;
            }
        }

        foreach (var entityId in context.Selection.EntityIds)
        {
            var entity = context.Map.Entities.FirstOrDefault(item => item.Id == entityId);
            if (entity != null && _geometry.Distance(position, entity.Position) <= entity.Radius)
            {
                _isSelectionMove = true;
                _selectionMoveStart = position;
                return;
            }
        }

        if (TryGetNearestEdge(context, position, out var edgeGraph, out var edge))
        {
            _pendingSubdivideGraph = edgeGraph;
            _pendingSubdivideEdge = edge;
            EdgePreviewGraph = edgeGraph;
            EdgePreviewEdge = edge;
            return;
        }

        foreach (var room in context.Map.Rooms)
        {
            var vertices = room.Boundary.Nodes.Select(node => node.Position).ToArray();
            if (_geometry.PointInPolygon(position, vertices))
            {
                _selectedRoom = room;
                MovingRoom = room;
                context.Selection.SelectRoom(room.Id);
                return;
            }
        }

        _isMarquee = true;
        _marqueeStart = position;
        _marqueeCurrent = position;
    }

    public void OnPointerMoved(EditorContext context, Point position)
    {
        if (_selectedNode != null)
        {
            var snapped = _snapping.Snap(position, context.Map.Grid);
            NodePreviewPosition = snapped;

            if (_moveNodeCommand == null)
            {
                _moveNodeCommand = new MoveNodeCommand(_selectedNode, snapped);
                context.History.Execute(_moveNodeCommand);
            }
            else
            {
                _moveNodeCommand.MoveTo(snapped);
            }
            return;
        }

        if (_selectedRoom != null)
        {
            var rawDelta = position - _pressPosition;
            var originalBounds = GetRoomBounds(_selectedRoom);
            var snappedTopLeft = _snapping.Snap(originalBounds.TopLeft + rawDelta, context.Map.Grid);
            MovePreviewDelta = snappedTopLeft - originalBounds.TopLeft;
            return;
        }

        if (_selectedEntity != null)
        {
            var rawDelta = position - _pressPosition;
            var snappedPosition = _snapping.Snap(_selectedEntity.Position + rawDelta, context.Map.Grid);
            MovePreviewDelta = snappedPosition - _selectedEntity.Position;
            return;
        }

        if (_isMarquee)
        {
            _marqueeCurrent = position;
            MarqueePreview = Rect.FromPoints(_marqueeStart, _marqueeCurrent);
            return;
        }

        if (_isSelectionMove)
        {
            var rawDelta = position - _selectionMoveStart;
            MovePreviewDelta = CalculateSnappedSelectionDelta(context, rawDelta);
            return;
        }

        if (_pendingSubdivideGraph == null || _pendingSubdivideEdge == null)
            return;

        if (_geometry.Distance(_pressPosition, position) < 4)
        {
            EdgePreviewPosition = null;
            return;
        }

        EdgePreviewPosition = _snapping.Snap(position, context.Map.Grid);
    }

    public void OnPointerReleased(EditorContext context, Point position)
    {
        if (_selectedNode != null)
        {
            ResetInteractionState();
            return;
        }

        if (_isMarquee)
        {
            _marqueeCurrent = position;
            SelectMarquee(context);
            _isMarquee = false;
            MarqueePreview = null;
            return;
        }

        if (_pendingSubdivideGraph != null && _pendingSubdivideEdge != null)
        {
            if (EdgePreviewPosition != null)
            {
                context.History.Execute(new SubdivideEdgeCommand(
                    _pendingSubdivideGraph,
                    _pendingSubdivideEdge.Id,
                    EdgePreviewPosition.Value,
                    _wallGraph));
            }

            ResetInteractionState();
            return;
        }

        if (_isSelectionMove)
        {
            if (_geometry.Distance(Point.Empty, MovePreviewDelta) > 0.001)
                context.History.Execute(SelectionCommands.MoveSelection(context.Map, context.Selection, MovePreviewDelta));

            ResetInteractionState();
            return;
        }

        if (context.Selection.HasSelection)
        {
            if (_geometry.Distance(Point.Empty, MovePreviewDelta) > 0.001)
                context.History.Execute(SelectionCommands.MoveSelection(context.Map, context.Selection, MovePreviewDelta));

            ResetInteractionState();
            return;
        }

        if (_selectedRoom != null)
        {
            if (_geometry.Distance(Point.Empty, MovePreviewDelta) > 0.001)
                context.History.Execute(new MoveRoomCommand(_selectedRoom, MovePreviewDelta));

            ResetInteractionState();
            return;
        }

        if (_selectedEntity != null)
        {
            if (_geometry.Distance(Point.Empty, MovePreviewDelta) > 0.001)
                context.History.Execute(new MoveEntityCommand(_selectedEntity, MovePreviewDelta));

            ResetInteractionState();
        }
    }

    private Point CalculateSnappedSelectionDelta(EditorContext context, Point rawDelta)
    {
        var candidates = new List<Point>();

        foreach (var roomId in context.Selection.RoomIds)
        {
            var room = context.Map.Rooms.FirstOrDefault(item => item.Id == roomId);
            if (room != null)
                candidates.Add(GetRoomBounds(room).TopLeft);
        }

        foreach (var entityId in context.Selection.EntityIds)
        {
            var entity = context.Map.Entities.FirstOrDefault(item => item.Id == entityId);
            if (entity != null)
                candidates.Add(entity.Position);
        }

        if (candidates.Count == 0)
            return rawDelta;

        var anchor = candidates[0];
        var snappedAnchor = _snapping.Snap(anchor + rawDelta, context.Map.Grid);
        return snappedAnchor - anchor;
    }

    private void ResetInteractionState()
    {
        _selectedRoom = null;
        _selectedEntity = null;
        _selectedNode = null;
        _moveNodeCommand = null;
        _pendingSubdivideGraph = null;
        _pendingSubdivideEdge = null;
        EdgePreviewGraph = null;
        EdgePreviewEdge = null;
        _isMarquee = false;
        MovingRoom = null;
        MovingEntity = null;
        MovePreviewDelta = Point.Empty;
        EdgePreviewPosition = null;
        NodePreviewPosition = null;
        MarqueePreview = null;
        _isSelectionMove = false;
        _selectionMoveStart = Point.Empty;
    }

    private bool TryGetNearestEdge(
        EditorContext context,
        Point position,
        out WallGraph? graph,
        out WallEdge? edge)
    {
        graph = null;
        edge = null;
        var nearestDistance = double.MaxValue;

        foreach (var room in context.Map.Rooms)
        {
            foreach (var candidate in room.Boundary.Edges)
            {
                var start = room.Boundary.Nodes.FirstOrDefault(node => node.Id == candidate.StartNodeId);
                var end = room.Boundary.Nodes.FirstOrDefault(node => node.Id == candidate.EndNodeId);
                if (start == null || end == null)
                    continue;

                var distance = _geometry.DistanceToSegment(position, start.Position, end.Position);
                if (distance <= _edgeHitThreshold && distance < nearestDistance)
                {
                    nearestDistance = distance;
                    graph = room.Boundary;
                    edge = candidate;
                }
            }
        }

        foreach (var freeWall in context.Map.FreeWalls)
        {
            foreach (var candidate in freeWall.Graph.Edges)
            {
                var start = freeWall.Graph.Nodes.FirstOrDefault(node => node.Id == candidate.StartNodeId);
                var end = freeWall.Graph.Nodes.FirstOrDefault(node => node.Id == candidate.EndNodeId);
                if (start == null || end == null)
                    continue;

                var distance = _geometry.DistanceToSegment(position, start.Position, end.Position);
                if (distance <= _edgeHitThreshold && distance < nearestDistance)
                {
                    nearestDistance = distance;
                    graph = freeWall.Graph;
                    edge = candidate;
                }
            }
        }

        return graph != null && edge != null;
    }

    private void SelectMarquee(EditorContext context)
    {
        var bounds = Rect.FromPoints(_marqueeStart, _marqueeCurrent);
        var roomIds = new List<string>();
        var freeWallIds = new List<string>();
        var entityIds = new List<string>();

        foreach (var room in context.Map.Rooms)
        {
            if (GetRoomBounds(room).IntersectsWith(bounds))
                roomIds.Add(room.Id);
        }

        foreach (var freeWall in context.Map.FreeWalls)
        {
            if (freeWall.Graph.Nodes.Any(node => bounds.Contains(node.Position)))
                freeWallIds.Add(freeWall.Id);
        }

        foreach (var entity in context.Map.Entities)
        {
            if (bounds.Contains(entity.Position))
                entityIds.Add(entity.Id);
        }

        context.Selection.SetRooms(roomIds);
        context.Selection.SetFreeWalls(freeWallIds);
        context.Selection.SetEntities(entityIds);
    }

    private static Rect GetRoomBounds(Room room)
    {
        if (room.Boundary.Nodes.Count == 0)
            return Rect.Empty;

        var xs = room.Boundary.Nodes.Select(node => node.Position.X).ToArray();
        var ys = room.Boundary.Nodes.Select(node => node.Position.Y).ToArray();
        return Rect.FromPoints(new Point(xs.Min(), ys.Min()), new Point(xs.Max(), ys.Max()));
    }
}
