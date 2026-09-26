using pixelXPEye.Eye.Geometry;
using pixelXPEye.Eye.Shading;
using pixelXPEye.Rendering;
using static pixelXPEye.Eye.Shading.ToneMath;

namespace pixelXPEye.Eye.Styles;

public sealed class WoodcutStyle : FieldEyeStyle
{
    const double PeriodToScale = 1.0 / 40;
    const double MinPeriod = 5;
    const double IrisCuts = 44;
    const double OutlinePixels = 2;
    const double ContrastFrom = 0.2;
    const double ContrastTo = 0.8;

    readonly float[] contour;
    readonly bool[] outline;
    readonly double period;

    public WoodcutStyle(PixelRect viewport)
        : base(viewport, new EyeToneField(new EyeGeometry(viewport.Width, viewport.Height), fadeToComposition: false))
    {
        var geometry = Field.Geometry;
        var lens = geometry.Lens;
        period = Math.Max(MinPeriod, geometry.Scale * PeriodToScale);
        contour = new float[Field.Width * Field.Height];
        outline = new bool[contour.Length];

        Parallel.For(0, Field.Height, y =>
        {
            for (var x = 0; x < Field.Width; x++)
            {
                var index = y * Field.Width + x;
                var point = geometry.OffsetOf(x, y);
                if (lens.Contains(point))
                {
                    contour[index] = (float)lens.Upper.Inset(point);
                    outline[index] = Math.Min(lens.Upper.Inset(point), lens.Lower.Inset(point)) < OutlinePixels;
                }
                else
                {
                    var distance = lens.DistanceOutside(point).Distance;
                    contour[index] = (float)distance;
                    outline[index] = distance < OutlinePixels;
                }
            }
        });
    }

    protected override bool IsWhite(int x, int y, IrisPlacement? placement)
    {
        var index = y * Field.Width + x;
        if (outline[index])
        {
            return false;
        }

        var tone = Ramp(ContrastFrom, ContrastTo, Field.ToneAt(x, y, placement));
        var cycles = placement is { } placed && Field.IsIrisPixel(x, y, placed)
            ? Math.Atan2(y - placed.CenterY, x - placed.CenterX) * IrisCuts / (2 * Math.PI)
            : contour[index] / period;
        return LineStroke.IsWhite(tone, cycles);
    }
}
