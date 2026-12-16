namespace GuildTools.Core.Models;

/// <summary>
/// Represents a 2D point in world space.
/// </summary>
public readonly record struct Point(double X, double Y)
{
    public static readonly Point Empty = new(0, 0);

    public static Point operator +(Point a, Point b) => new(a.X + b.X, a.Y + b.Y);
    public static Point operator -(Point a, Point b) => new(a.X - b.X, a.Y - b.Y);
    public static Point operator *(Point a, double scalar) => new(a.X * scalar, a.Y * scalar);
    public static Point operator /(Point a, double scalar) => new(a.X / scalar, a.Y / scalar);

    public double Length() => Math.Sqrt(X * X + Y * Y);
    public double LengthSquared() => X * X + Y * Y;

    public Point Normalize()
    {
        var len = Length();
        return len > 0 ? this / len : Empty;
    }

    public override string ToString() => $"({X}, {Y})";
}