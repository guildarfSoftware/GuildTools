using GuildTools.Core.Models;

namespace GuildTools.Rendering;

public sealed class Viewport
{
    public double Width { get; }
    public double Height { get; }
    public Camera Camera { get; }

    public Viewport(double width, double height, Camera camera)
    {
        if (!double.IsFinite(width) || width <= 0)
            throw new ArgumentOutOfRangeException(nameof(width));

        if (!double.IsFinite(height) || height <= 0)
            throw new ArgumentOutOfRangeException(nameof(height));

        Width = width;
        Height = height;
        Camera = camera ?? throw new ArgumentNullException(nameof(camera));
    }

    public Point WorldToScreen(Point world)
    {
        var screenX = (world.X - Camera.Center.X) * Camera.Zoom + Width * 0.5;
        var screenY = (world.Y - Camera.Center.Y) * Camera.Zoom + Height * 0.5;
        return new Point(screenX, screenY);
    }

    public Point ScreenToWorld(Point screen)
    {
        var worldX = (screen.X - Width * 0.5) / Camera.Zoom + Camera.Center.X;
        var worldY = (screen.Y - Height * 0.5) / Camera.Zoom + Camera.Center.Y;
        return new Point(worldX, worldY);
    }

    public void ZoomAt(Point screenPosition, double requestedZoom)
    {
        var worldAtCursor = ScreenToWorld(screenPosition);

        Camera.SetZoom(requestedZoom);

        Camera.SetCenter(new Point(
            worldAtCursor.X - (screenPosition.X - Width * 0.5) / Camera.Zoom,
            worldAtCursor.Y - (screenPosition.Y - Height * 0.5) / Camera.Zoom));
    }

    public void Pan(Point screenDelta)
    {
        Camera.SetCenter(new Point(
            Camera.Center.X - screenDelta.X / Camera.Zoom,
            Camera.Center.Y - screenDelta.Y / Camera.Zoom));
    }
}
