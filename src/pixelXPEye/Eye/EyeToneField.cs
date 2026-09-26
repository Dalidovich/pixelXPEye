using pixelXPEye.Eye.Geometry;
using pixelXPEye.Eye.Shading;
using pixelXPEye.Rendering;

namespace pixelXPEye.Eye;

public sealed class EyeToneField
{
    public const float HighlightTone = 1.2f;

    readonly float[] staticTones;
    readonly bool[] insideSlit;
    readonly float[] upperLidInset;
    readonly IrisShading iris;

    public EyeToneField(EyeGeometry geometry, Action<float[]>? decorate = null, bool fadeToComposition = true)
    {
        Geometry = geometry;
        Width = geometry.ViewportWidth;
        Height = geometry.ViewportHeight;
        iris = new IrisShading(geometry);

        var pixelCount = Width * Height;
        staticTones = new float[pixelCount];
        insideSlit = new bool[pixelCount];
        upperLidInset = new float[pixelCount];

        var shading = new EyeStaticShading(geometry, fadeToComposition);
        var lens = geometry.Lens;
        Parallel.For(0, Height, y =>
        {
            for (var x = 0; x < Width; x++)
            {
                var index = y * Width + x;
                var point = geometry.OffsetOf(x, y);
                staticTones[index] = (float)shading.ToneAt(x, y);
                insideSlit[index] = lens.Contains(point);
                upperLidInset[index] = (float)lens.Upper.Inset(point);
            }
        });

        LashPainter.Paint(staticTones, geometry);
        decorate?.Invoke(staticTones);
    }

    public EyeGeometry Geometry { get; }

    public int Width { get; }

    public int Height { get; }

    public PixelRect Bounds => new(0, 0, Width, Height);

    public IrisPlacement Place(Vector2D offset) =>
        new(
            Geometry.CenterX + (int)Math.Round(offset.X, MidpointRounding.AwayFromZero),
            Geometry.CenterY + (int)Math.Round(offset.Y, MidpointRounding.AwayFromZero),
            Geometry.IrisRadius);

    public double StaticTone(int x, int y) => staticTones[y * Width + x];

    public bool IsInsideSlit(int x, int y) => insideSlit[y * Width + x];

    public double UpperLidInset(int x, int y) => upperLidInset[y * Width + x];

    public bool IsIrisPixel(int x, int y, IrisPlacement placement) => IsInsideSlit(x, y) && placement.Covers(x, y);

    public double ToneAt(int x, int y, IrisPlacement? placement)
    {
        var index = y * Width + x;
        if (placement is not { } placed || !insideSlit[index] || !placed.Covers(x, y))
        {
            return staticTones[index];
        }

        var offset = placed.OffsetOf(x, y);
        return IsHighlight(offset) ? HighlightTone : iris.ToneAt(offset.X, offset.Y, upperLidInset[index]);
    }

    bool IsHighlight(Vector2D irisOffset) =>
        Geometry.LargeHighlight.Contains(irisOffset) || Geometry.SmallHighlight.Contains(irisOffset);
}
