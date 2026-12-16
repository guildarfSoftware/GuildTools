namespace GuildTools.Core.Models;

/// <summary>
/// Represents an axis-aligned rectangle in world space.
/// </summary>
public readonly record struct Rect(double X, double Y, double Width, double Height)
{
    public static readonly Rect Empty = new(0, 0, 0, 0);

    public double Left => X;
    public double Top => Y;
    public double Right => X + Width;
    public double Bottom => Y + Height;

    public Point TopLeft => new(X, Y);
    public Point TopRight => new(Right, Y);
    public Point BottomLeft => new(X, Bottom);
    public Point BottomRight => new(Right, Bottom);

    public bool IsEmpty => Width <= 0 || Height <= 0;

    /// <summary>
    /// Creates a rectangle from two points (any order).
    /// </summary>
    public static Rect FromPoints(Point a, Point b)
    {
        var x = Math.Min(a.X, b.X);
        var y = Math.Min(a.Y, b.Y);
        var width = Math.Abs(b.X - a.X);
        var height = Math.Abs(b.Y - a.Y);
        return new Rect(x, y, width, height);
    }

    /// <summary>
    /// Normalizes the rectangle so that width and height are non-negative.
    /// </summary>
    public Rect Normalized()
    {
        if (Width >= 0 && Height >= 0)
            return this;

        var x = Width < 0 ? X + Width : X;
        var y = Height < 0 ? Y + Height : Y;
        var width = Math.Abs(Width);
        var height = Math.Abs(Height);
        return new Rect(x, y, width, height);
    }

    /// <summary>
    /// Checks if this rectangle contains a point.
    /// </summary>
    public bool Contains(Point point)
    {
        return point.X >= X && point.X < Right &&
               point.Y >= Y && point.Y < Bottom;
    }

    /// <summary>
    /// Checks if this rectangle intersects with another.
    /// </summary>
    public bool IntersectsWith(Rect other)
    {
        return X < other.Right && Right > other.X &&
               Y < other.Bottom && Bottom > other.Y;
    }

    /// <summary>
    /// Returns the intersection of two rectangles, or Empty if they don't intersect.
    /// </summary>
    public Rect? Intersect(Rect other)
    {
        var x = Math.Max(X, other.X);
        var y = Math.Max(Y, other.Y);
        var right = Math.Min(Right, other.Right);
        var bottom = Math.Min(Bottom, other.Bottom);

        if (x >= right || y >= bottom)
            return null;

        return new Rect(x, y, right - x, bottom - y);
    }

    public override string ToString() => $"({X}, {Y}, {Width}, {Height})";
}