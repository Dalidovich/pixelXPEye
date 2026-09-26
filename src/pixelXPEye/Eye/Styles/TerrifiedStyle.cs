using pixelXPEye.Eye.Geometry;
using pixelXPEye.Eye.Shading;
using pixelXPEye.Rendering;

namespace pixelXPEye.Eye.Styles;

public sealed class TerrifiedStyle : FieldEyeStyle
{
    static readonly EyeProportions WideOpen = new(0.37, 0.42, 0.22, 0, 0.36, 0.32);

    public TerrifiedStyle(PixelRect viewport)
        : base(viewport, BuildField(viewport))
    {
    }

    protected override bool IsWhite(int x, int y, IrisPlacement? placement) =>
        BayerDither.IsWhite(Field.ToneAt(x, y, placement), x, y);

    static EyeToneField BuildField(PixelRect viewport)
    {
        var geometry = new EyeGeometry(viewport.Width, viewport.Height, WideOpen);
        return new EyeToneField(geometry, tones => BloodshotVeins.Paint(tones, geometry));
    }
}
