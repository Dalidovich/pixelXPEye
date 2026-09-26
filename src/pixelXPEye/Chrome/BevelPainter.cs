using pixelXPEye.Rendering;
using SFML.Graphics;

namespace pixelXPEye.Chrome;

public static class BevelPainter
{
    public static void Draw(PixelCanvas canvas, PixelRect rect, BevelStyle style)
    {
        DrawEdge(canvas, rect, style.OuterTopLeft, style.OuterBottomRight);
        DrawEdge(canvas, rect.Inset(1), style.InnerTopLeft, style.InnerBottomRight);
    }

    static void DrawEdge(PixelCanvas canvas, PixelRect rect, Color topLeft, Color bottomRight)
    {
        canvas.HorizontalLine(rect.X, rect.Y, rect.Width - 1, topLeft);
        canvas.VerticalLine(rect.X, rect.Y, rect.Height - 1, topLeft);
        canvas.HorizontalLine(rect.X, rect.Bottom - 1, rect.Width, bottomRight);
        canvas.VerticalLine(rect.Right - 1, rect.Y, rect.Height, bottomRight);
    }
}
