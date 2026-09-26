using pixelXPEye.Eye.Geometry;
using pixelXPEye.Eye.Shading;
using pixelXPEye.Rendering;
using static pixelXPEye.Eye.Shading.ToneMath;

namespace pixelXPEye.Eye.Styles;

public sealed class AnimeStyle : IEyeStyle
{
    const double ReferenceScale = 320;
    const double IrisRadiusX = 0.095;
    const double IrisRadiusY = 0.135;
    const double PupilRadiusX = 0.04;
    const double PupilRadiusY = 0.065;
    const double LimbalRing = 0.82;
    const double GazeReachX = 0.16;
    const double GazeReachY = 0.04;
    const double LidShadowStrength = 0.45;
    const double LidShadowFalloff = 0.035;
    const double DoubleLidDistance = 0.06;
    const double BrowDistance = 0.15;

    static readonly EyeProportions Almond = new(0.30, 0.26, 0.15, 0, 0.72, 0.55);

    static readonly (double Along, double Dx, double Dy, double Width)[] Flicks =
    [
        (0.72, 0.06, -0.07, 3),
        (0.82, 0.075, -0.045, 3),
        (0.9, 0.08, -0.02, 2),
    ];

    readonly ViewportTarget target;
    readonly EyeGeometry geometry;
    readonly DirtyRegion dirty = new();
    readonly float[] tones;
    readonly bool[] ink;
    readonly bool[] insideSlit;
    readonly double scale;

    public AnimeStyle(PixelRect viewport)
    {
        target = new ViewportTarget(viewport);
        geometry = new EyeGeometry(viewport.Width, viewport.Height, Almond);
        scale = geometry.Scale;
        tones = new float[viewport.Width * viewport.Height];
        ink = new bool[tones.Length];
        insideSlit = new bool[tones.Length];
        BuildStatic();
    }

    public Vector2D ClampGaze(Vector2D target)
    {
        var reachX = GazeReachX * scale;
        var reachY = GazeReachY * scale;
        var normalized = Math.Sqrt(Math.Pow(target.X / reachX, 2) + Math.Pow(target.Y / reachY, 2));
        return normalized > 1 ? target / normalized : target;
    }

    public PixelRect PaintStatic(PixelCanvas canvas)
    {
        Paint(canvas, target.LocalBounds, null);
        return target.Viewport;
    }

    public PixelRect PaintFrame(PixelCanvas canvas, Vector2D gaze, double elapsedSeconds)
    {
        var center = new Vector2D(geometry.CenterX + gaze.X, geometry.CenterY + gaze.Y);
        var reachX = (int)Math.Ceiling(IrisRadiusX * scale) + 1;
        var reachY = (int)Math.Ceiling(IrisRadiusY * scale) + 1;
        var bounds = new PixelRect((int)center.X - reachX, (int)center.Y - reachY, 2 * reachX + 1, 2 * reachY + 1);
        var region = dirty.Advance(bounds, target.LocalBounds);
        Paint(canvas, region, center);
        return target.ToCanvas(region);
    }

    void Paint(PixelCanvas canvas, PixelRect region, Vector2D? irisCenter)
    {
        for (var y = region.Y; y < region.Bottom; y++)
        {
            for (var x = region.X; x < region.Right; x++)
            {
                var index = y * target.Width + x;
                double tone = ink[index] ? 0 : tones[index];
                if (irisCenter is { } center && insideSlit[index] && !ink[index])
                {
                    tone = IrisTone(x - center.X, y - center.Y) ?? tone;
                }

                target.Set(canvas, x, y, BayerDither.IsWhite(tone, x, y));
            }
        }
    }

    double? IrisTone(double dx, double dy)
    {
        var ellipse = Math.Pow(dx / (IrisRadiusX * scale), 2) + Math.Pow(dy / (IrisRadiusY * scale), 2);
        if (ellipse >= 1)
        {
            return null;
        }

        if (Math.Pow((dx + 0.035 * scale) / (0.03 * scale), 2) + Math.Pow((dy + 0.055 * scale) / (0.042 * scale), 2) < 1
            || Math.Sqrt(Math.Pow(dx - 0.035 * scale, 2) + Math.Pow(dy - 0.07 * scale, 2)) < 0.014 * scale)
        {
            return EyeToneField.HighlightTone;
        }

        if (ellipse > LimbalRing
            || Math.Pow(dx / (PupilRadiusX * scale), 2) + Math.Pow(dy / (PupilRadiusY * scale), 2) < 1)
        {
            return 0;
        }

        var angle = Math.Atan2(dy, dx);
        return 0.08
            + 0.55 * Ramp(-0.12 * scale, 0.12 * scale, dy)
            + 0.1 * Math.Sin(angle * 14) * Ramp(-0.05 * scale, 0.12 * scale, dy);
    }

    void BuildStatic()
    {
        var lens = geometry.Lens;
        var width = target.Width;
        var pixel = scale / ReferenceScale;
        Parallel.For(0, target.Height, y =>
        {
            for (var x = 0; x < width; x++)
            {
                var index = y * width + x;
                var point = geometry.OffsetOf(x, y);
                var inside = lens.Contains(point);
                var upperInset = lens.Upper.Inset(point);
                var lowerInset = lens.Lower.Inset(point);
                double signedDistance;
                bool upperSide;
                if (inside)
                {
                    signedDistance = -Math.Min(upperInset, lowerInset);
                    upperSide = upperInset < lowerInset;
                }
                else
                {
                    var outside = lens.DistanceOutside(point);
                    signedDistance = outside.Distance;
                    upperSide = outside.IsUpperSide;
                }

                insideSlit[index] = inside;
                tones[index] = inside ? (float)(1 - LidShadowStrength * Math.Exp(-upperInset / (LidShadowFalloff * scale))) : 1f;
                ink[index] = IsInk(lens.Along(point), signedDistance, upperSide, pixel);
            }
        });

        var raster = new MaskRaster(width, target.Height);
        var origin = new Vector2D(geometry.CenterX, geometry.CenterY);
        var outer = origin + lens.OuterCorner;
        raster.Triangle(
            outer + new Vector2D(-0.06, -0.05) * scale,
            outer + new Vector2D(0.07, -0.07) * scale,
            outer + new Vector2D(-0.01, -0.01) * scale);

        var innerAngle = lens.Upper.AngleOf(lens.InnerCorner);
        var outerAngle = lens.Upper.AngleOf(lens.OuterCorner);
        foreach (var (along, dx, dy, strokeWidth) in Flicks)
        {
            var angle = innerAngle + (outerAngle - innerAngle) * along;
            var radius = lens.Upper.Radius + 0.01 * scale;
            var start = origin + lens.Upper.Center + new Vector2D(Math.Cos(angle), Math.Sin(angle)) * radius;
            raster.Polyline(
                [start, start + new Vector2D(dx * 0.5, dy * 0.8) * scale, start + new Vector2D(dx, dy * 0.6) * scale],
                Math.Max(1.5, strokeWidth * pixel));
        }

        for (var y = 0; y < target.Height; y++)
        {
            for (var x = 0; x < width; x++)
            {
                if (raster[x, y])
                {
                    ink[y * width + x] = true;
                }
            }
        }
    }

    bool IsInk(double along, double signedDistance, bool upperSide, double pixel)
    {
        var lid = Math.Max(0, 1 - along * along);
        if (upperSide)
        {
            var liner = (0.012 + 0.02 * lid + 0.012 * Math.Max(0, along)) * scale;
            return (signedDistance > -0.5 && signedDistance < liner && along > -1.05)
                || (Math.Abs(signedDistance - DoubleLidDistance * scale) < Math.Max(0.6, 0.8 * pixel) && along > -0.7 && along < 0.6)
                || (Math.Abs(signedDistance - BrowDistance * scale) < Math.Max(0.8, 1.2 * pixel) && Math.Abs(along) < 0.8);
        }

        return signedDistance > -1 && signedDistance < 1.5 && along > -0.4 && along < 0.95;
    }
}
