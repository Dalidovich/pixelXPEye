using pixelXPEye.Eye.Geometry;
using pixelXPEye.Eye.Shading;
using pixelXPEye.Rendering;

namespace pixelXPEye.Eye.Styles;

public sealed class LineScreenStyle : FieldEyeStyle
{
    const double LinePeriod = 5;

    public LineScreenStyle(PixelRect viewport)
        : base(viewport, new EyeToneField(new EyeGeometry(viewport.Width, viewport.Height), fadeToComposition: false))
    {
    }

    protected override bool IsWhite(int x, int y, IrisPlacement? placement) =>
        LineStroke.IsWhite(Field.ToneAt(x, y, placement), (y + 0.5) / LinePeriod);
}
