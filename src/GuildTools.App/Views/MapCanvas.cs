using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using GuildTools.Core.Models;
using System;
using GuildTools.Rendering;
using SkiaSharp;
using CorePoint = GuildTools.Core.Models.Point;
using AvaloniaRect = Avalonia.Rect;

namespace GuildTools.App.Views;

public sealed class MapCanvas : Control
{
    public static readonly StyledProperty<Map?> MapProperty =
        AvaloniaProperty.Register<MapCanvas, Map?>(nameof(Map));

    private readonly Camera _camera = new(CorePoint.Empty, 1.0);
    private readonly MapRenderer _renderer = new();
    private CorePoint _lastPointerPosition;
    private bool _isPanning;

    public Map? Map
    {
        get => GetValue(MapProperty);
        set => SetValue(MapProperty, value);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == BoundsProperty || change.Property == MapProperty)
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
            }
        }

        context.DrawImage(bitmap, new AvaloniaRect(0, 0, width, height));
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);

        if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            _isPanning = true;
            _lastPointerPosition = new CorePoint(e.GetPosition(this).X, e.GetPosition(this).Y);
            e.Pointer.Capture(this);
        }
    }

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);

        if (!_isPanning)
            return;

        var position = e.GetPosition(this);
        var current = new CorePoint(position.X, position.Y);
        var viewport = new Viewport(Bounds.Width, Bounds.Height, _camera);
        viewport.Pan(new CorePoint(current.X - _lastPointerPosition.X, current.Y - _lastPointerPosition.Y));
        _lastPointerPosition = current;
        InvalidateVisual();
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);

        _isPanning = false;
        e.Pointer.Capture(null);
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
