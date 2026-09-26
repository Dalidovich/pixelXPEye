using SFML.Graphics;

namespace pixelXPEye.Chrome;

public sealed record BevelStyle(Color OuterTopLeft, Color OuterBottomRight, Color InnerTopLeft, Color InnerBottomRight)
{
    public static BevelStyle WindowFrame { get; } = new(Palette.Light, Palette.DarkShadow, Palette.Highlight, Palette.Shadow);

    public static BevelStyle RaisedButton { get; } = new(Palette.Highlight, Palette.DarkShadow, Palette.Light, Palette.Shadow);

    public static BevelStyle PressedButton { get; } = new(Palette.DarkShadow, Palette.Highlight, Palette.Shadow, Palette.Light);

    public static BevelStyle SunkenPanel { get; } = new(Palette.Shadow, Palette.Highlight, Palette.DarkShadow, Palette.Light);
}
