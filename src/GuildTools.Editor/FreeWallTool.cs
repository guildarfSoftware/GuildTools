using GuildTools.Core.Models;
using GuildTools.Core.Services;

namespace GuildTools.Editor;

public sealed class FreeWallTool : ITool
{
    private readonly ISnappingService _snapping;
    private readonly List<Point> _points = new();
    private bool _isFreehand;
    private bool _freehandMode;
    private bool _movedDuringGesture;

    public FreeWallTool() : this(new SnappingService()) { }

    public FreeWallTool(ISnappingService snapping)
    {
        _snapping = snapping;
    }

    public string Id => "freewall";

    public void SetFreehandMode(bool enabled)
    {
        _freehandMode = enabled;
        _isFreehand = false;
        _movedDuringGesture = false;
    }

    public void OnPointerPressed(EditorContext context, Point position)
    {
        var snapped = _snapping.Snap(position, context.Map.Grid);

        if (_freehandMode)
        {
            _isFreehand = true;
            _movedDuringGesture = false;
            if (_points.Count == 0)
                _points.Add(snapped);
            return;
        }

        if (_points.Count > 0 && _geometryDistance(_points[^1], snapped) < 1)
            return;

        _points.Add(snapped);
    }

    public void OnPointerMoved(EditorContext context, Point position)
    {
        if (!_isFreehand)
            return;

        var snapped = _snapping.Snap(position, context.Map.Grid);
        if (_points.Count == 0)
        {
            _points.Add(snapped);
            return;
        }

        if (_geometryDistance(_points[^1], snapped) >= 12)
        {
            _points.Add(snapped);
            _movedDuringGesture = true;
        }
    }

    public void OnPointerReleased(EditorContext context, Point position)
    {
        if (!_isFreehand)
            return;

        if (_freehandMode && _movedDuringGesture && _points.Count >= 2)
            Finish(context);
        else
        {
            _isFreehand = false;
            _movedDuringGesture = false;
        }
    }

    public void Finish(EditorContext context)
    {
        if (_points.Count < 2)
            return;

        var nodes = new List<WallNode>();
        var edges = new List<WallEdge>();

        for (var i = 0; i < _points.Count; i++)
        {
            nodes.Add(new WallNode
            {
                Id = $"n{i + 1}",
                Position = _points[i]
            });

            if (i > 0)
            {
                edges.Add(new WallEdge
                {
                    Id = $"e{i}",
                    StartNodeId = $"n{i}",
                    EndNodeId = $"n{i + 1}"
                });
            }
        }

        var freeWall = new FreeWall
        {
            Id = Guid.NewGuid().ToString(),
            Graph = new WallGraph
            {
                Nodes = nodes,
                Edges = edges
            }
        };

        context.History.Execute(new AddFreeWallCommand(context.Map, freeWall));
        _points.Clear();
        _isFreehand = false;
        _movedDuringGesture = false;
    }

    public IReadOnlyList<Point> PreviewPoints => _points;

    private static double _geometryDistance(Point a, Point b)
    {
        var dx = b.X - a.X;
        var dy = b.Y - a.Y;
        return Math.Sqrt(dx * dx + dy * dy);
    }
}
