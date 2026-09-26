using pixelXPEye.Eye.Geometry;
using pixelXPEye.Eye.Shading;
using pixelXPEye.Rendering;

namespace pixelXPEye.Eye.Styles;

public sealed class NightStyle : FieldEyeStyle
{
    const double Darkness = 0.13;
    const double PupilToIris = 0.62;
    const double GlowStrength = 0.85;
    const double GlowFalloff = 0.025;
    const double LidShadowStrength = 0.6;
    const double LidShadowFalloff = 0.02;
    const double BloomStrength = 0.07;
    const double BloomFalloff = 0.12;

    public NightStyle(PixelRect viewport)
        : base(viewport, new EyeToneField(new EyeGeometry(viewport.Width, viewport.Height)))
    {
    }

    protected override bool IsWhite(int x, int y, IrisPlacement? placement)
    {
        var scale = Field.Geometry.Scale;
        var dark = Field.StaticTone(x, y) * Darkness;
        double tone;
        if (placement is { } placed && Field.IsIrisPixel(x, y, placed))
        {
            var distance = placed.OffsetOf(x, y).Length;
            var pupil = PupilToIris * placed.Radius;
            var glow = distance < pupil ? 1 : GlowStrength * Math.Exp(-(distance - pupil) / (GlowFalloff * scale));
            glow *= 1 - LidShadowStrength * Math.Exp(-Field.UpperLidInset(x, y) / (LidShadowFalloff * scale));
            tone = Math.Max(dark, glow);
        }
        else
        {
            var fromCenter = Field.Geometry.OffsetOf(x, y).Length / scale;
            tone = dark + BloomStrength * Math.Exp(-fromCenter / BloomFalloff);
        }

        return BayerDither.IsWhite(tone, x, y);
    }
}
