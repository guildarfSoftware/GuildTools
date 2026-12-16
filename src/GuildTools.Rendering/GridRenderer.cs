using GuildTools.Core.Models;
using SkiaSharp;

namespace GuildTools.Rendering;

public sealed class GridRenderer
{
    public void Render(SKCanvas canvas, Viewport viewport, GridSettings grid)
    {
        if (!grid.IsEnabled)
            return;

        var cellSizeWorld = grid.CellSizeFeet * grid.PixelsPerFoot;
        var cellSizeScreen = cellSizeWorld * viewport.Camera.Zoom;
        if (cellSizeScreen < 8)
            return;

        using var paint = new SKPaint
        {
            Color = new SKColor(90, 100, 112, 80),
            StrokeWidth = 1,
            IsAntialias = false,
            Style = SKPaintStyle.Stroke
        };

        var topLeftWorld = viewport.ScreenToWorld(Point.Empty);
        var bottomRightWorld = viewport.ScreenToWorld(new Point(viewport.Width, viewport.Height));

        var firstX = Math.Floor(topLeftWorld.X / cellSizeWorld) * cellSizeWorld;
        var firstY = Math.Floor(topLeftWorld.Y / cellSizeWorld) * cellSizeWorld;

        for (var worldX = firstX; worldX <= bottomRightWorld.X; worldX += cellSizeWorld)
        {
            var screenX = viewport.WorldToScreen(new Point(worldX, 0)).X;
            canvas.DrawLine((float)screenX, 0, (float)screenX, (float)viewport.Height, paint);
        }

        for (var worldY = firstY; worldY <= bottomRightWorld.Y; worldY += cellSizeWorld)
        {
            var screenY = viewport.WorldToScreen(new Point(0, worldY)).Y;
            canvas.DrawLine(0, (float)screenY, (float)viewport.Width, (float)screenY, paint);
        }
    }
}
