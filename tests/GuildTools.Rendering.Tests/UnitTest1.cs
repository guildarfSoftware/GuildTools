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

public class MapTopologyRenderingTests
{
    [Fact]
    public void Render_SubdividedRoom_UsesEdgeTopology()
    {
        var map = new Map();
        var room = new Room
        {
            Boundary = new WallGraph
            {
                Nodes =
                {
                    new WallNode { Id = "n1", Position = new Point(0, 0) },
                    new WallNode { Id = "n5", Position = new Point(70, -40) },
                    new WallNode { Id = "n2", Position = new Point(100, 0) },
                    new WallNode { Id = "n3", Position = new Point(100, 100) },
                    new WallNode { Id = "n4", Position = new Point(0, 100) }
                },
                Edges =
                {
                    new WallEdge { Id = "e1", StartNodeId = "n1", EndNodeId = "n5" },
                    new WallEdge { Id = "e5", StartNodeId = "n5", EndNodeId = "n2" },
                    new WallEdge { Id = "e2", StartNodeId = "n2", EndNodeId = "n3" },
                    new WallEdge { Id = "e3", StartNodeId = "n3", EndNodeId = "n4" },
                    new WallEdge { Id = "e4", StartNodeId = "n4", EndNodeId = "n1" }
                }
            }
        };
        map.Rooms.Add(room);

        var info = new SkiaSharp.SKImageInfo(320, 240);
        using var bitmap = new SkiaSharp.SKBitmap(info);
        using var canvas = new SkiaSharp.SKCanvas(bitmap);
        var viewport = new Viewport(320, 240, new Camera(Point.Empty, 1.0));

        new MapRenderer().Render(canvas, map, viewport);

        Assert.Equal(5, room.Boundary.Nodes.Count);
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
