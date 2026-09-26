using pixelXPEye.Eye.Geometry;
using pixelXPEye.Eye.Shading;
using pixelXPEye.Rendering;

namespace pixelXPEye.Eye.Styles;

public sealed class ClassicStyle : FieldEyeStyle
{
    public ClassicStyle(PixelRect viewport)
        : base(viewport, new EyeToneField(new EyeGeometry(viewport.Width, viewport.Height)))
    {
    }

    protected override bool IsWhite(int x, int y, IrisPlacement? placement) =>
        BayerDither.IsWhite(Field.ToneAt(x, y, placement), x, y);
}
