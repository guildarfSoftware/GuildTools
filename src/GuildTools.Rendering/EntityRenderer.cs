using GuildTools.Core.Models;
using SkiaSharp;

namespace GuildTools.Rendering;

public sealed class EntityRenderer
{
    public void Render(SKCanvas canvas, Entity entity, Viewport viewport)
    {
        var position = viewport.WorldToScreen(entity.Position);
        var radius = entity.Radius * viewport.Camera.Zoom;

        using var fill = new SKPaint
        {
            Color = new SKColor(entity.FillColor.R, entity.FillColor.G, entity.FillColor.B, entity.FillColor.A),
            Style = SKPaintStyle.Fill,
            IsAntialias = true
        };
        using var border = new SKPaint
        {
            Color = new SKColor(20, 24, 28, 255),
            StrokeWidth = 2,
            Style = SKPaintStyle.Stroke,
            IsAntialias = true
        };

        canvas.DrawCircle((float)position.X, (float)position.Y, (float)Math.Max(2, radius), fill);
        canvas.DrawCircle((float)position.X, (float)position.Y, (float)Math.Max(2, radius), border);

        if (string.IsNullOrWhiteSpace(entity.Name) || radius < 8)
            return;

        using var typeface = SKTypeface.FromFamilyName("Segoe UI", SKFontStyle.Bold);
        using var font = new SKFont(typeface, (float)Math.Clamp(radius * 0.55, 8, 18));
        using var textPaint = new SKPaint
        {
            Color = SKColors.White,
            IsAntialias = true
        };

        var textWidth = font.MeasureText(entity.Name);
        canvas.DrawText(
            entity.Name,
            (float)(position.X - textWidth * 0.5),
            (float)(position.Y + font.Size * 0.35),
            SKTextAlign.Left,
            font,
            textPaint);
    }
}
