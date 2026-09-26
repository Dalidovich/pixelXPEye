using pixelXPEye.Eye.Geometry;
using static pixelXPEye.Eye.Shading.ToneMath;

namespace pixelXPEye.Eye.Shading;

public sealed class EyeStaticShading
{
    public const double BaseSkinTone = 0.42;
    const double CompositionFadeRatio = 0.16;
    const double CaruncleRadius = 0.028;
    const double CaruncleInset = 0.03;
    const double SpeckRadius = 0.006;

    static readonly Vector2D[] CaruncleSpecks = [new(-0.004, -0.008), new(0.010, 0.003)];

    readonly EyeGeometry geometry;
    readonly EyeLens lens;
    readonly double scale;
    readonly Vector2D caruncleCenter;
    readonly bool fadeToComposition;

    public EyeStaticShading(EyeGeometry geometry, bool fadeToComposition = true)
    {
        this.geometry = geometry;
        this.fadeToComposition = fadeToComposition;
        lens = geometry.Lens;
        scale = geometry.Scale;
        caruncleCenter = lens.InnerCorner + lens.Axis * (CaruncleInset * scale);
    }

    public double ToneAt(int x, int y)
    {
        var point = geometry.OffsetOf(x, y);
        if (lens.Contains(point))
        {
            return ScleraTone(point);
        }

        var skin = SkinTone(point);
        return fadeToComposition ? BaseSkinTone + (skin - BaseSkinTone) * CompositionWeight(x, y) : skin;
    }

    double ScleraTone(Vector2D point)
    {
        var caruncle = geometry.Normalized(point - caruncleCenter);
        if (caruncle.Length < CaruncleRadius)
        {
            return CaruncleSpecks.Any(speck => caruncle.DistanceTo(speck) < SpeckRadius) ? 1 : 0.1;
        }

        var upperInset = lens.Upper.Inset(point) / scale;
        var lowerInset = lens.Lower.Inset(point) / scale;
        var along = Math.Abs(lens.Along(point));

        var tone = 1.0;
        tone -= 0.55 * Math.Exp(-upperInset / 0.022);
        tone -= 0.45 * Math.Exp(-lowerInset / 0.006);
        tone -= 0.30 * Ramp(0.55, 1.0, along);
        return tone;
    }

    double SkinTone(Vector2D point)
    {
        var normalized = geometry.Normalized(point);
        var outside = lens.DistanceOutside(point);
        var distance = outside.Distance / scale;
        var along = lens.Along(point);
        var lidProfile = Math.Max(0, 1 - along * along);
        var cornerFade = 1 - Ramp(0.8, 1.3, Math.Abs(along));

        var tone = BaseSkinTone;
        tone += 0.36 * Ramp(0.10, 0.37, normalized.Y);
        tone -= 0.14 * Ramp(-0.10, -0.37, normalized.Y);

        if (outside.IsUpperSide)
        {
            var margin = 0.010 + 0.014 * lidProfile + 0.006 * Math.Max(0, along) * lidProfile;
            if (distance < margin)
            {
                return 0;
            }

            tone += 0.30 * Bump(distance, margin + 0.022, 0.020) * cornerFade;
            tone -= 0.45 * Bump(distance, 0.085, 0.020) * cornerFade;
            tone -= 0.12 * Math.Exp(-distance / 0.2);
        }
        else
        {
            var rim = 0.003 + 0.006 * lidProfile;
            if (distance < rim)
            {
                return 0.92;
            }

            var lashLine = rim + 0.003 + 0.005 * lidProfile;
            if (distance < lashLine)
            {
                return 0.05;
            }

            tone -= 0.22 * Math.Exp(-(distance - lashLine) / 0.03);
            tone += 0.12 * Bump(distance, lashLine + 0.035, 0.02) * cornerFade;
            tone -= 0.18 * Bump(distance, 0.1, 0.03) * cornerFade;
        }

        tone -= 0.30 * Math.Exp(-point.DistanceTo(lens.OuterCorner) / scale / 0.05);
        tone -= 0.25 * Math.Exp(-point.DistanceTo(lens.InnerCorner) / scale / 0.04);
        return tone;
    }

    double CompositionWeight(int x, int y)
    {
        var composition = geometry.Composition;
        var fadeWidth = CompositionFadeRatio * scale;
        var sampleX = x + 0.5;
        var sampleY = y + 0.5;
        var weight = 1.0;

        if (composition.X > 0)
        {
            weight = Math.Min(weight, Ramp(0, fadeWidth, sampleX - composition.X));
        }

        if (composition.Right < geometry.ViewportWidth)
        {
            weight = Math.Min(weight, Ramp(0, fadeWidth, composition.Right - sampleX));
        }

        if (composition.Y > 0)
        {
            weight = Math.Min(weight, Ramp(0, fadeWidth, sampleY - composition.Y));
        }

        if (composition.Bottom < geometry.ViewportHeight)
        {
            weight = Math.Min(weight, Ramp(0, fadeWidth, composition.Bottom - sampleY));
        }

        return weight;
    }
}
