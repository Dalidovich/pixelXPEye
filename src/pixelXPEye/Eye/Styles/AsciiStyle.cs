using pixelXPEye.Rendering;
using pixelXPEye.Text;
using static pixelXPEye.Eye.Shading.ToneMath;

namespace pixelXPEye.Eye.Styles;

public sealed class AsciiStyle : CellEyeStyle
{
    const int CharacterWidth = 4;
    const int CharacterHeight = 6;
    const double ContrastFrom = 0.05;
    const double ContrastTo = 1.05;

    static readonly Glyph[] AsciiRamp =
    [
        Glyph.Parse("...|...|...|...|..."),
        Glyph.Parse("...|...|...|...|.#."),
        Glyph.Parse("...|.#.|...|.#.|..."),
        Glyph.Parse("...|...|###|...|..."),
        Glyph.Parse("...|.#.|###|.#.|..."),
        Glyph.Parse("...|#.#|.#.|#.#|..."),
        Glyph.Parse("...|###|...|###|..."),
        Glyph.Parse("#.#|..#|.#.|#..|#.#"),
        Glyph.Parse("#.#|###|#.#|###|#.#"),
        Glyph.Parse("###|#.#|###|#..|###"),
    ];

    public AsciiStyle(PixelRect viewport)
        : base(viewport, CharacterWidth, CharacterHeight)
    {
    }

    protected override void PaintCell(PixelCanvas canvas, int column, int row, double tone)
    {
        FillCell(canvas, column, row, false);
        var brightness = Ramp(ContrastFrom, ContrastTo, tone);
        var glyph = AsciiRamp[(int)Math.Round(brightness * (AsciiRamp.Length - 1))];
        for (var glyphRow = 0; glyphRow < CharacterHeight - 1; glyphRow++)
        {
            for (var glyphColumn = 0; glyphColumn < glyph.Width; glyphColumn++)
            {
                if (glyph.IsInk(glyphColumn, glyphRow))
                {
                    SetCellPixel(canvas, column, row, glyphColumn, glyphRow, true);
                }
            }
        }
    }
}
