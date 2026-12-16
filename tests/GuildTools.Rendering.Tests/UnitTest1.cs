using GuildTools.Core.Models;

namespace GuildTools.Rendering.Tests;

public class ViewportTests
{
    [Fact]
    public void CenterPoint_MapsToViewportCenter()
    {
        var viewport = new Viewport(800, 600, new Camera(Point.Empty, 1.0));

        var screen = viewport.WorldToScreen(Point.Empty);

        Assert.Equal(400, screen.X);
        Assert.Equal(300, screen.Y);
    }

    [Fact]
    public void WorldAndScreenConversions_AreInverse()
    {
        var viewport = new Viewport(800, 600, new Camera(new Point(100, 50), 2.0));
        var world = new Point(375, -125);

        var roundTrip = viewport.ScreenToWorld(viewport.WorldToScreen(world));

        Assert.Equal(world.X, roundTrip.X, 8);
        Assert.Equal(world.Y, roundTrip.Y, 8);
    }

    [Fact]
    public void ZoomAt_CursorKeepsWorldPointUnderCursor()
    {
        var viewport = new Viewport(800, 600, new Camera(Point.Empty, 1.0));
        var cursor = new Point(650, 200);
        var worldBeforeZoom = viewport.ScreenToWorld(cursor);

        viewport.ZoomAt(cursor, 2.0);

        var worldAfterZoom = viewport.ScreenToWorld(cursor);
        Assert.Equal(worldBeforeZoom.X, worldAfterZoom.X, 8);
        Assert.Equal(worldBeforeZoom.Y, worldAfterZoom.Y, 8);
    }
}

public class MapRendererTests
{
    [Fact]
    public void Render_DrawsBackgroundAndGridPixels()
    {
        var info = new SkiaSharp.SKImageInfo(320, 240);
        using var bitmap = new SkiaSharp.SKBitmap(info);
        using var canvas = new SkiaSharp.SKCanvas(bitmap);
        var map = new Map
        {
            Grid = new GridSettings
            {
                IsEnabled = true,
                CellSizeFeet = 5,
                PixelsPerFoot = 20
            }
        };

        var viewport = new Viewport(320, 240, new Camera(Point.Empty, 1.0));
        new MapRenderer().Render(canvas, map, viewport);

        var hasGridPixel = false;
        for (var y = 0; y < bitmap.Height && !hasGridPixel; y++)
        {
            for (var x = 0; x < bitmap.Width && !hasGridPixel; x++)
            {
                if (bitmap.GetPixel(x, y) != new SkiaSharp.SKColor(24, 27, 31))
                    hasGridPixel = true;
            }
        }

        Assert.True(hasGridPixel);
    }
}
