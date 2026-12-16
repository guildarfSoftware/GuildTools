using GuildTools.Core.Models;

namespace GuildTools.Rendering;

public sealed class Camera
{
    public Point Center { get; private set; } = Point.Empty;
    public double Zoom { get; private set; } = 1.0;

    public Camera(Point center, double zoom)
    {
        Center = center;
        SetZoom(zoom);
    }

    public void SetCenter(Point center)
    {
        Center = center;
    }

    public void SetZoom(double zoom)
    {
        if (!double.IsFinite(zoom) || zoom <= 0)
            throw new ArgumentOutOfRangeException(nameof(zoom), "Zoom must be a positive finite value.");

        Zoom = zoom;
    }
}
