using pixelXPEye.Eye.Geometry;

namespace pixelXPEye.Eye.Shading;

public sealed class IrisShading
{
    const double RingWidthRatio = 0.12;
    const double MinRingWidth = 1.5;

    readonly double irisRadius;
    readonly double pupilRadius;
    readonly double ringInnerRadius;
    readonly double scale;

    public IrisShading(EyeGeometry geometry)
    {
        irisRadius = geometry.IrisRadius;
        pupilRadius = geometry.PupilRadius;
        ringInnerRadius = irisRadius - Math.Max(MinRingWidth, RingWidthRatio * irisRadius);
        scale = geometry.Scale;
    }

    public double ToneAt(double dx, double dy, double upperLidInset)
    {
        var distance = Math.Sqrt(dx * dx + dy * dy);
        if (distance <= pupilRadius || distance >= ringInnerRadius)
        {
            return 0;
        }

        var band = (distance - pupilRadius) / (ringInnerRadius - pupilRadius);
        var angle = Math.Atan2(dy, dx);

        var tone = 0.16 + 0.14 * band;
        tone += 0.08 * Math.Sin(angle * 23 + 2.5 * Math.Sin(angle * 7));
        tone += 0.22 * Math.Max(0, Math.Cos(angle - Math.PI / 4)) * band;
        tone -= 0.14 * Math.Exp(-(distance - pupilRadius) / (0.1 * irisRadius));
        tone -= 0.30 * Math.Exp(-upperLidInset / (0.03 * scale));
        return tone;
    }
}
