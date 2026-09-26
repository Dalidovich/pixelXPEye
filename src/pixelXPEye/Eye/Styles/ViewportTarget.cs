using pixelXPEye.Rendering;
using SFML.Graphics;

namespace pixelXPEye.Eye.Styles;

public readonly record struct ViewportTarget(PixelRect Viewport)
{
    public int Width => Viewport.Width;

    public int Height => Viewport.Height;

    public PixelRect LocalBounds => new(0, 0, Viewport.Width, Viewport.Height);

    public void Set(PixelCanvas canvas, int x, int y, bool white) =>
        canvas.SetPixel(Viewport.X + x, Viewport.Y + y, white ? Color.White : Color.Black);

    public void Fill(PixelCanvas canvas, PixelRect local, bool white) =>
        canvas.Fill(local.Intersect(LocalBounds).Offset(Viewport.X, Viewport.Y), white ? Color.White : Color.Black);

    public PixelRect ToCanvas(PixelRect local) => local.Offset(Viewport.X, Viewport.Y);
}
