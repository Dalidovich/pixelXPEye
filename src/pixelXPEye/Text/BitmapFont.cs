using pixelXPEye.Rendering;
using SFML.Graphics;

namespace pixelXPEye.Text;

public sealed class BitmapFont
{
    public const int LineHeight = 13;
    const int GlyphTopOffset = 3;
    const int LetterSpacing = 1;
    const char FallbackCharacter = '?';

    readonly IReadOnlyDictionary<char, Glyph> glyphs;

    BitmapFont(IReadOnlyDictionary<char, Glyph> glyphs)
    {
        this.glyphs = glyphs;
    }

    public static BitmapFont Regular { get; } = new(SansSerifGlyphs.Build());

    public static BitmapFont Bold { get; } = new(
        SansSerifGlyphs.Build().ToDictionary(entry => entry.Key, entry => entry.Value.Emboldened()));

    public int MeasureWidth(string text)
    {
        var width = 0;
        foreach (var character in text)
        {
            width += GlyphFor(character).Width + LetterSpacing;
        }

        return Math.Max(0, width - LetterSpacing);
    }

    public void Draw(PixelCanvas canvas, string text, int x, int lineTop, Color color, PixelRect clip)
    {
        var penX = x;
        foreach (var character in text)
        {
            if (penX >= clip.Right)
            {
                return;
            }

            var glyph = GlyphFor(character);
            DrawGlyph(canvas, glyph, penX, lineTop + GlyphTopOffset, color, clip);
            penX += glyph.Width + LetterSpacing;
        }
    }

    Glyph GlyphFor(char character) =>
        glyphs.TryGetValue(character, out var glyph) ? glyph : glyphs[FallbackCharacter];

    static void DrawGlyph(PixelCanvas canvas, Glyph glyph, int left, int top, Color color, PixelRect clip)
    {
        for (var row = 0; row < Glyph.RowCount; row++)
        {
            for (var column = 0; column < glyph.Width; column++)
            {
                var x = left + column;
                var y = top + row;
                if (glyph.IsInk(column, row) && clip.Contains(x, y))
                {
                    canvas.SetPixel(x, y, color);
                }
            }
        }
    }
}
