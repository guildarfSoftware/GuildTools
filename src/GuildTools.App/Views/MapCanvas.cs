using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using GuildTools.Core.Models;
using GuildTools.Editor;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using GuildTools.Rendering;
using GuildTools.Core.Services;
using GuildTools.App.ViewModels;
using SkiaSharp;
using CorePoint = GuildTools.Core.Models.Point;
using AvaloniaRect = Avalonia.Rect;
using CoreRect = GuildTools.Core.Models.Rect;

namespace GuildTools.App.Views;

public sealed class MapCanvas : Control
{
    public static readonly StyledProperty<Map?> MapProperty =
        AvaloniaProperty.Register<MapCanvas, Map?>(nameof(Map));

    public static readonly StyledProperty<string> ActiveToolNameProperty =
        AvaloniaProperty.Register<MapCanvas, string>(nameof(ActiveToolName), "Select");

    private readonly Camera _camera = new(CorePoint.Empty, 1.0);
    private readonly MapRenderer _renderer = new();
    private EditorSession? _session;
    private CorePoint _lastPointerPosition;
    private CorePoint _roomStartWorld;
    private CorePoint _roomCurrentWorld;
    private CorePoint? _edgeHandleWorld;
    private bool _isPanning;
    private bool _isDrawingRoom;

    public ITool? ActiveTool => _session?.Tools.ActiveTool;

    public string ActiveToolName
    {
        get => GetValue(ActiveToolNameProperty);
        private set => SetValue(ActiveToolNameProperty, value);
    }

    public MapCanvas()
    {
        Focusable = true;
    }

    public void ActivateTool(string toolId)
    {
        if (_session == null)
            return;

        if (_session.Tools.Activate(toolId))
        {
            if (_session.Tools.ActiveTool is SelectMoveTool selectTool)
                selectTool.SetEdgeHitThreshold(12 / _camera.Zoom);

            ActiveToolName = toolId == "room" ? "Room" : toolId == "eraser" ? "Eraser" : toolId == "freewall" ? "Free Wall" : "Select";
            InvalidateVisual();
        }
    }

    public Map? Map
    {
        get => GetValue(MapProperty);
        set => SetValue(MapProperty, value);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == MapProperty)
        {
            if (change.NewValue is Map map)
            {
                map.Grid.PropertyChanged += OnLayerPropertyChanged;

                foreach (var layer in map.Layers)
                    layer.PropertyChanged += OnLayerPropertyChanged;

                _session = new EditorSession(map);
                _session.Tools.Register(new SelectMoveTool());
                _session.Tools.Register(new DrawRoomTool());
                _session.Tools.Register(new EraserTool());
                _session.Tools.Register(new FreeWallTool());
                _session.Tools.Activate("select");
                ActiveToolName = "Select";
            }

            InvalidateVisual();
        }
        else if (change.Property == BoundsProperty)
        {
            InvalidateVisual();
        }
    }

    private void OnLayerPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        InvalidateVisual();
    }

    public override void Render(DrawingContext context)
    {
        base.Render(context);

        var width = (int)Math.Max(1, Bounds.Width);
        var height = (int)Math.Max(1, Bounds.Height);
        var pixelSize = new PixelSize(width, height);
        using var bitmap = new WriteableBitmap(pixelSize, new Vector(96, 96), PixelFormat.Bgra8888, AlphaFormat.Premul);

        using (var framebuffer = bitmap.Lock())
        {
            var info = new SKImageInfo(width, height, SKColorType.Bgra8888, SKAlphaType.Premul);
            using var surface = SKSurface.Create(info, framebuffer.Address, framebuffer.RowBytes);
            if (surface != null)
            {
                var viewport = new Viewport(width, height, _camera);
                _renderer.Render(surface.Canvas, Map ?? new Map(), viewport);

                if (_isDrawingRoom)
                    RenderRoomPreview(surface.Canvas, viewport);

                if (_edgeHandleWorld is { } edgeHandle)
                    RenderEdgeHandle(surface.Canvas, viewport, edgeHandle);

                if (_session?.Tools.ActiveTool is SelectMoveTool selectTool)
                {
                    if (selectTool.MovingRoom != null)
                        RenderRoomMovePreview(surface.Canvas, viewport, selectTool.MovingRoom, selectTool.MovePreviewDelta);

                    if (selectTool.MovingEntity != null)
                        RenderEntityMovePreview(surface.Canvas, viewport, selectTool.MovingEntity, selectTool.MovePreviewDelta);

                    if (selectTool.NodePreviewPosition is { } nodePosition)
                        RenderEdgeHandle(surface.Canvas, viewport, nodePosition);

                    if (selectTool.EdgePreviewGraph is { } edgeGraph &&
                        selectTool.EdgePreviewEdge is { } edge &&
                        selectTool.EdgePreviewPosition is { } edgePosition)
                    {
                        RenderEdgeSplitPreview(surface.Canvas, viewport, edgeGraph, edge, edgePosition);
                    }

                    if (selectTool.MarqueePreview is { } marquee)
                        RenderMarqueePreview(surface.Canvas, viewport, marquee);
                }

                if (_session?.Tools.ActiveTool is FreeWallTool freeWallTool)
                    RenderFreeWallPreview(surface.Canvas, viewport, freeWallTool.PreviewPoints);
            }
        }

        context.DrawImage(bitmap, new AvaloniaRect(0, 0, width, height));
    }

    private void RenderRoomPreview(SKCanvas canvas, Viewport viewport)
    {
        var topLeft = viewport.WorldToScreen(_roomStartWorld);
        var bottomRight = viewport.WorldToScreen(_roomCurrentWorld);
        var rect = new SKRect(
            (float)Math.Min(topLeft.X, bottomRight.X),
            (float)Math.Min(topLeft.Y, bottomRight.Y),
            (float)Math.Max(topLeft.X, bottomRight.X),
            (float)Math.Max(topLeft.Y, bottomRight.Y));

        using var fill = new SKPaint
        {
            Color = new SKColor(90, 150, 220, 55),
            Style = SKPaintStyle.Fill
        };
        using var stroke = new SKPaint
        {
            Color = new SKColor(110, 180, 255, 255),
            StrokeWidth = 2,
            Style = SKPaintStyle.Stroke,
            IsAntialias = true
        };

        canvas.DrawRect(rect, fill);
        canvas.DrawRect(rect, stroke);
    }

    private static void RenderRoomMovePreview(SKCanvas canvas, Viewport viewport, Room room, CorePoint delta)
    {
        if (room.Boundary.Nodes.Count < 3)
            return;

        using var path = new SKPath();
        var first = viewport.WorldToScreen(room.Boundary.Nodes[0].Position + delta);
        path.MoveTo((float)first.X, (float)first.Y);

        foreach (var node in room.Boundary.Nodes.Skip(1))
        {
            var screen = viewport.WorldToScreen(node.Position + delta);
            path.LineTo((float)screen.X, (float)screen.Y);
        }

        path.Close();

        using var fill = new SKPaint
        {
            Color = new SKColor(100, 170, 240, 55),
            Style = SKPaintStyle.Fill
        };
        using var stroke = new SKPaint
        {
            Color = new SKColor(110, 180, 255, 255),
            StrokeWidth = 2,
            Style = SKPaintStyle.Stroke,
            IsAntialias = true
        };

        canvas.DrawPath(path, fill);
        canvas.DrawPath(path, stroke);
    }

    private static void RenderEntityMovePreview(SKCanvas canvas, Viewport viewport, Entity entity, CorePoint delta)
    {
        var position = viewport.WorldToScreen(entity.Position + delta);
        var radius = entity.Radius * viewport.Camera.Zoom;

        using var fill = new SKPaint
        {
            Color = new SKColor(entity.FillColor.R, entity.FillColor.G, entity.FillColor.B, 120),
            Style = SKPaintStyle.Fill,
            IsAntialias = true
        };
        using var stroke = new SKPaint
        {
            Color = new SKColor(entity.FillColor.R, entity.FillColor.G, entity.FillColor.B, 255),
            StrokeWidth = 2,
            Style = SKPaintStyle.Stroke,
            IsAntialias = true
        };

        canvas.DrawCircle((float)position.X, (float)position.Y, (float)Math.Max(2, radius), fill);
        canvas.DrawCircle((float)position.X, (float)position.Y, (float)Math.Max(2, radius), stroke);
    }

    private static void RenderEdgeSplitPreview(
        SKCanvas canvas,
        Viewport viewport,
        WallGraph graph,
        WallEdge edge,
        CorePoint previewPosition)
    {
        var startNode = graph.Nodes.FirstOrDefault(node => node.Id == edge.StartNodeId);
        var endNode = graph.Nodes.FirstOrDefault(node => node.Id == edge.EndNodeId);
        if (startNode == null || endNode == null)
            return;

        var start = viewport.WorldToScreen(startNode.Position);
        var preview = viewport.WorldToScreen(previewPosition);
        var end = viewport.WorldToScreen(endNode.Position);

        using var original = new SKPaint
        {
            Color = new SKColor(180, 190, 200, 120),
            StrokeWidth = 2,
            Style = SKPaintStyle.Stroke,
            IsAntialias = true,
            PathEffect = SKPathEffect.CreateDash([8, 6], 0)
        };
        using var previewPaint = new SKPaint
        {
            Color = new SKColor(110, 180, 255, 255),
            StrokeWidth = 3,
            Style = SKPaintStyle.Stroke,
            IsAntialias = true
        };

        canvas.DrawLine((float)start.X, (float)start.Y, (float)preview.X, (float)preview.Y, previewPaint);
        canvas.DrawLine((float)preview.X, (float)preview.Y, (float)end.X, (float)end.Y, previewPaint);

        canvas.DrawCircle((float)preview.X, (float)preview.Y, 7, original);
        canvas.DrawCircle((float)preview.X, (float)preview.Y, 5, previewPaint);
    }

    private static void RenderMarqueePreview(SKCanvas canvas, Viewport viewport, CoreRect bounds)
    {
        var topLeft = viewport.WorldToScreen(bounds.TopLeft);
        var bottomRight = viewport.WorldToScreen(bounds.BottomRight);
        var rect = new SKRect(
            (float)Math.Min(topLeft.X, bottomRight.X),
            (float)Math.Min(topLeft.Y, bottomRight.Y),
            (float)Math.Max(topLeft.X, bottomRight.X),
            (float)Math.Max(topLeft.Y, bottomRight.Y));

        using var fill = new SKPaint
        {
            Color = new SKColor(110, 180, 255, 35),
            Style = SKPaintStyle.Fill
        };
        using var stroke = new SKPaint
        {
            Color = new SKColor(110, 180, 255, 255),
            StrokeWidth = 1,
            Style = SKPaintStyle.Stroke,
            IsAntialias = true
        };

        canvas.DrawRect(rect, fill);
        canvas.DrawRect(rect, stroke);
    }

    private void RenderEdgeHandle(SKCanvas canvas, Viewport viewport, CorePoint worldPosition)
    {
        var screen = viewport.WorldToScreen(worldPosition);

        using var fill = new SKPaint
        {
            Color = new SKColor(255, 255, 255, 235),
            Style = SKPaintStyle.Fill,
            IsAntialias = true
        };
        using var stroke = new SKPaint
        {
            Color = new SKColor(40, 140, 220, 255),
            StrokeWidth = 2,
            Style = SKPaintStyle.Stroke,
            IsAntialias = true
        };

        canvas.DrawCircle((float)screen.X, (float)screen.Y, 7, fill);
        canvas.DrawCircle((float)screen.X, (float)screen.Y, 7, stroke);
    }

    private static void RenderFreeWallPreview(SKCanvas canvas, Viewport viewport, IReadOnlyList<CorePoint> points)
    {
        if (points.Count < 1)
            return;

        using var path = new SKPath();
        var first = viewport.WorldToScreen(points[0]);
        path.MoveTo((float)first.X, (float)first.Y);

        for (var i = 1; i < points.Count; i++)
        {
            var screen = viewport.WorldToScreen(points[i]);
            path.LineTo((float)screen.X, (float)screen.Y);
        }

        using var paint = new SKPaint
        {
            Color = new SKColor(230, 190, 90, 255),
            StrokeWidth = 3,
            Style = SKPaintStyle.Stroke,
            IsAntialias = true
        };

        canvas.DrawPath(path, paint);
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);

        Focus();

        var pointerPosition = e.GetPosition(this);
        var screenPosition = new CorePoint(pointerPosition.X, pointerPosition.Y);

        if (e.GetCurrentPoint(this).Properties.IsRightButtonPressed)
        {
            _isPanning = true;
            _lastPointerPosition = screenPosition;
            e.Pointer.Capture(this);
            return;
        }

        if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed && _session != null)
        {
            var viewport = new Viewport(Bounds.Width, Bounds.Height, _camera);
            var worldPosition = viewport.ScreenToWorld(screenPosition);

            if (_session.Tools.ActiveTool is SelectMoveTool selectTool)
                selectTool.SetEdgeHitThreshold(12 / _camera.Zoom);

            _session.Tools.ActiveTool?.OnPointerPressed(_session.Context, worldPosition);

            if (DataContext is MainViewModel viewModel)
            {
                var selectedRoomId = _session.Context.Selection.RoomIds.FirstOrDefault();
                var selectedEntityId = _session.Context.Selection.EntityIds.FirstOrDefault();

                if (selectedRoomId != null)
                    viewModel.SelectRoom(_session.Context.Map.Rooms.FirstOrDefault(room => room.Id == selectedRoomId));
                else if (selectedEntityId != null)
                    viewModel.SelectEntity(_session.Context.Map.Entities.FirstOrDefault(entity => entity.Id == selectedEntityId));
                else
                    viewModel.ClearSelection();
            }

            if (_session.Tools.ActiveTool?.Id == "room")
            {
                var snapping = new SnappingService();
                _roomStartWorld = snapping.Snap(worldPosition, _session.Context.Map.Grid);
                _roomCurrentWorld = _roomStartWorld;
                _isDrawingRoom = true;
            }

            e.Pointer.Capture(this);
            InvalidateVisual();
        }
    }

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);

        var position = e.GetPosition(this);

        if (_isDrawingRoom && _session != null)
        {
            var moveViewport = new Viewport(Bounds.Width, Bounds.Height, _camera);
            var worldPosition = moveViewport.ScreenToWorld(new CorePoint(position.X, position.Y));
            _roomCurrentWorld = new SnappingService().Snap(worldPosition, _session.Context.Map.Grid);
            _session.Tools.ActiveTool?.OnPointerMoved(_session.Context, _roomCurrentWorld);
            InvalidateVisual();
            return;
        }

        if (!_isPanning)
        {
            if (_session != null)
            {
                var moveViewport = new Viewport(Bounds.Width, Bounds.Height, _camera);
                var worldPosition = moveViewport.ScreenToWorld(new CorePoint(position.X, position.Y));
                _session.Tools.ActiveTool?.OnPointerMoved(_session.Context, worldPosition);

                if (_session.Tools.ActiveTool?.Id == "select" && Map != null)
                {
                    var wallGraph = new WallGraphService();
                    var threshold = 12 / _camera.Zoom;
                    WallGraph? hoveredGraph = null;
                    WallEdge? hoveredEdge = null;

                    foreach (var room in Map.Rooms)
                    {
                        var edge = wallGraph.HitTestEdge(room.Boundary, worldPosition, threshold);
                        if (edge != null)
                        {
                            hoveredGraph = room.Boundary;
                            hoveredEdge = edge;
                            break;
                        }
                    }

                    if (hoveredGraph == null)
                    {
                        foreach (var freeWall in Map.FreeWalls)
                        {
                            var edge = wallGraph.HitTestEdge(freeWall.Graph, worldPosition, threshold);
                            if (edge != null)
                            {
                                hoveredGraph = freeWall.Graph;
                                hoveredEdge = edge;
                                break;
                            }
                        }
                    }

                    _edgeHandleWorld = hoveredGraph != null && hoveredEdge != null
                        ? wallGraph.ClosestPointOnEdge(hoveredGraph, hoveredEdge.Id, worldPosition)
                        : null;
                }
                else
                {
                    _edgeHandleWorld = null;
                }

                InvalidateVisual();
            }
            return;
        }

        var current = new CorePoint(position.X, position.Y);
        var panViewport = new Viewport(Bounds.Width, Bounds.Height, _camera);
        panViewport.Pan(new CorePoint(current.X - _lastPointerPosition.X, current.Y - _lastPointerPosition.Y));
        _lastPointerPosition = current;
        InvalidateVisual();
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);

        if (_isPanning)
        {
            _isPanning = false;
        }
        else if (_session != null)
        {
            _isDrawingRoom = false;
            var position = e.GetPosition(this);
            var viewport = new Viewport(Bounds.Width, Bounds.Height, _camera);
            _session.Tools.ActiveTool?.OnPointerReleased(
                _session.Context,
                viewport.ScreenToWorld(new CorePoint(position.X, position.Y)));
            InvalidateVisual();
        }

        _edgeHandleWorld = null;
        e.Pointer.Capture(null);
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);

        if (_session == null)
            return;

        if (e.Key == Key.Enter && _session.Tools.ActiveTool is FreeWallTool freeWallTool)
        {
            freeWallTool.Finish(_session.Context);
            InvalidateVisual();
            e.Handled = true;
        }
        else if (e.KeyModifiers.HasFlag(KeyModifiers.Control) && e.Key == Key.Z)
        {
            _session.Context.History.Undo();
            InvalidateVisual();
            e.Handled = true;
        }
        else if (e.KeyModifiers.HasFlag(KeyModifiers.Control) && e.Key == Key.Y)
        {
            _session.Context.History.Redo();
            InvalidateVisual();
            e.Handled = true;
        }
        else if (e.Key == Key.Delete)
        {
            _session.Context.History.Execute(
                SelectionCommands.DeleteSelection(_session.Context.Map, _session.Context.Selection));
            _session.Context.Selection.Clear();
            if (DataContext is MainViewModel viewModel)
                viewModel.MarkDirty();
            InvalidateVisual();
            e.Handled = true;
        }
        else if (e.KeyModifiers.HasFlag(KeyModifiers.Control) && e.Key == Key.D)
        {
            _session.Context.History.Execute(
                new DuplicateSelectionCommand(_session.Context.Map, _session.Context.Selection, new CorePoint(40, 40)));
            if (DataContext is MainViewModel viewModel)
                viewModel.MarkDirty();
            InvalidateVisual();
            e.Handled = true;
        }
        else if (e.KeyModifiers.HasFlag(KeyModifiers.Control) && e.Key == Key.A)
        {
            _session.Context.Selection.SetRooms(_session.Context.Map.Rooms.Select(room => room.Id));
            _session.Context.Selection.SetFreeWalls(_session.Context.Map.FreeWalls.Select(wall => wall.Id));
            _session.Context.Selection.SetEntities(_session.Context.Map.Entities.Select(entity => entity.Id));
            InvalidateVisual();
            e.Handled = true;
        }
        else if (e.Key == Key.V)
        {
            _session.Tools.Activate("select");
            if (_session.Tools.ActiveTool is SelectMoveTool selectTool)
                selectTool.SetEdgeHitThreshold(12 / _camera.Zoom);
            ActiveToolName = "Select";
            e.Handled = true;
        }
        else if (e.Key == Key.R)
        {
            _session.Tools.Activate("room");
            _edgeHandleWorld = null;
            ActiveToolName = "Room";
            e.Handled = true;
        }
        else if (e.Key == Key.P)
        {
            _session.Tools.Activate("freewall");
            _edgeHandleWorld = null;
            ActiveToolName = "Free Wall";
            e.Handled = true;
        }
        else if (e.Key == Key.E)
        {
            _session.Tools.Activate("eraser");
            _edgeHandleWorld = null;
            ActiveToolName = "Eraser";
            e.Handled = true;
        }
    }

    protected override void OnPointerWheelChanged(PointerWheelEventArgs e)
    {
        base.OnPointerWheelChanged(e);

        var position = e.GetPosition(this);
        var screen = new CorePoint(position.X, position.Y);
        var factor = e.Delta.Y > 0 ? 1.2 : 1 / 1.2;
        var viewport = new Viewport(Bounds.Width, Bounds.Height, _camera);
        var zoom = Math.Clamp(_camera.Zoom * factor, 0.1, 8.0);
        viewport.ZoomAt(screen, zoom);
        InvalidateVisual();
    }
}
