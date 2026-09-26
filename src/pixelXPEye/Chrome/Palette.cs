using SFML.Graphics;

namespace pixelXPEye.Chrome;

public static class Palette
{
    public static readonly Color Face = new(0xC0, 0xC0, 0xC0);
    public static readonly Color Highlight = new(0xFF, 0xFF, 0xFF);
    public static readonly Color Light = new(0xDF, 0xDF, 0xDF);
    public static readonly Color Shadow = new(0x80, 0x80, 0x80);
    public static readonly Color DarkShadow = new(0x00, 0x00, 0x00);
    public static readonly Color TitleGradientStart = new(0x00, 0x00, 0x80);
    public static readonly Color TitleGradientEnd = new(0x10, 0x84, 0xD0);
    public static readonly Color TitleText = new(0xFF, 0xFF, 0xFF);
    public static readonly Color Text = new(0x00, 0x00, 0x00);
    public static readonly Color Black = new(0x00, 0x00, 0x00);
    public static readonly Color White = new(0xFF, 0xFF, 0xFF);
}
