using GuildTools.Core.Models;
using GuildTools.Core.Services;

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

public class PngExporterTests
{
    [Fact]
    public void Export_CreatesPngFile()
    {
        var map = new Map
        {
            Grid = new GridSettings
            {
                PixelsPerFoot = 20
            }
        };
        map.Rooms.Add(new Room
        {
            Boundary = new WallGraph
            {
                Nodes =
                {
                    new WallNode { Id = "n1", Position = new Point(0, 0) },
                    new WallNode { Id = "n2", Position = new Point(100, 0) },
                    new WallNode { Id = "n3", Position = new Point(100, 100) },
                    new WallNode { Id = "n4", Position = new Point(0, 100) }
                }
            }
        });

        var tempPath = Path.Combine(Path.GetTempPath(), $"guildtools-{Guid.NewGuid():N}.png");
        try
        {
            new PngExporter().Export(map, new MapExportOptions(), tempPath);

            Assert.True(File.Exists(tempPath));
            var bytes = File.ReadAllBytes(tempPath);
            Assert.True(bytes.Length > 8);
            Assert.Equal((byte)0x89, bytes[0]);
            Assert.Equal((byte)0x50, bytes[1]);
            Assert.Equal((byte)0x4E, bytes[2]);
            Assert.Equal((byte)0x47, bytes[3]);
        }
        finally
        {
            if (File.Exists(tempPath))
                File.Delete(tempPath);
        }
    }
}

public class CullingServiceTests
{
    [Fact]
    public void EntityInsideViewport_IsVisible()
    {
        var culling = new CullingService();
        var entity = new Entity
        {
            Position = new Point(50, 50),
            Radius = 10
        };

        Assert.True(culling.IsEntityVisible(entity, new Rect(0, 0, 100, 100)));
    }

    [Fact]
    public void EntityOutsideViewport_IsNotVisible()
    {
        var culling = new CullingService();
        var entity = new Entity
        {
            Position = new Point(500, 500),
            Radius = 10
        };

        Assert.False(culling.IsEntityVisible(entity, new Rect(0, 0, 100, 100)));
    }
}

public class EntityRendererTests
{
    [Fact]
    public void Render_DrawsEntityCircle()
    {
        var info = new SkiaSharp.SKImageInfo(320, 240);
        using var bitmap = new SkiaSharp.SKBitmap(info);
        using var canvas = new SkiaSharp.SKCanvas(bitmap);
        canvas.Clear(new SkiaSharp.SKColor(24, 27, 31));

        var entity = new Entity
        {
            Name = "Hero",
            Position = Point.Empty,
            Radius = 16,
            FillColor = new Color(70, 180, 120, 255)
        };
        var viewport = new Viewport(320, 240, new Camera(Point.Empty, 1.0));

        new EntityRenderer().Render(canvas, entity, viewport);

        var hasEntityPixel = false;
        for (var y = 100; y <= 140 && !hasEntityPixel; y++)
        {
            for (var x = 140; x <= 180 && !hasEntityPixel; x++)
            {
                if (bitmap.GetPixel(x, y) == new SkiaSharp.SKColor(70, 180, 120, 255))
                    hasEntityPixel = true;
            }
        }

        Assert.True(hasEntityPixel);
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
