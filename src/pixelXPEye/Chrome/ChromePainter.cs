using pixelXPEye.Rendering;
using pixelXPEye.Text;
using SFML.Graphics;

namespace pixelXPEye.Chrome;

public sealed class ChromePainter
{
    public const string WindowTitle = "pixelXPEye.exe";
    const string OkLabel = "OK";
    const string CancelLabel = "Cancel";
    const string HelpLabel = "Help";
    const int LabelClipInset = 2;

    static readonly string[] CloseGlyph =
    [
        "##....##",
        ".##..##.",
        "..####..",
        "...##...",
        "..####..",
        ".##..##.",
        "##....##",
    ];

    readonly ChromeLayout layout;
    readonly IconFrame titleIcon;

    public ChromePainter(ChromeLayout layout, IconFrame titleIcon)
    {
        this.layout = layout;
        this.titleIcon = titleIcon;
    }

    public void PaintStatic(PixelCanvas canvas)
    {
        canvas.Fill(layout.Window, Palette.Face);
        BevelPainter.Draw(canvas, layout.Window, BevelStyle.WindowFrame);
        PaintTitleBar(canvas);
        BevelPainter.Draw(canvas, layout.EyePanel, BevelStyle.SunkenPanel);
    }

    public PixelRect PaintInfoBlock(PixelCanvas canvas, IReadOnlyList<string> lines)
    {
        var block = layout.InfoBlock;
        canvas.Fill(block, Palette.Face);

        for (var index = 0; index < lines.Count && index < layout.InfoLineCount; index++)
        {
            var isHeader = index == 0;
            var font = isHeader ? BitmapFont.Bold : BitmapFont.Regular;
            var left = isHeader ? layout.InfoHeaderLeft : layout.InfoLineLeft;
            font.Draw(canvas, lines[index], left, block.Y + index * BitmapFont.LineHeight, Palette.Text, block);
        }

        return block;
    }

    public PixelRect PaintCloseButton(PixelCanvas canvas, bool pressed)
    {
        var rect = layout.CloseButton;
        PaintButtonFace(canvas, rect, pressed);

        var shift = pressed ? 1 : 0;
        var left = rect.X + (rect.Width - CloseGlyph[0].Length) / 2 + shift;
        var top = rect.Y + (rect.Height - CloseGlyph.Length) / 2 + shift;
        for (var row = 0; row < CloseGlyph.Length; row++)
        {
            for (var column = 0; column < CloseGlyph[row].Length; column++)
            {
                if (CloseGlyph[row][column] == '#')
                {
                    canvas.SetPixel(left + column, top + row, Palette.Black);
                }
            }
        }

        return rect;
    }

    public PixelRect PaintButtonRow(PixelCanvas canvas, ChromeButton pressed)
    {
        canvas.Fill(layout.ButtonRow, Palette.Face);
        PaintLabeledButton(canvas, layout.OkButton, OkLabel, pressed == ChromeButton.Ok);
        PaintLabeledButton(canvas, layout.CancelButton, CancelLabel, pressed == ChromeButton.Cancel);
        PaintLabeledButton(canvas, layout.HelpButton, HelpLabel, pressed == ChromeButton.Help);
        return layout.ButtonRow;
    }

    void PaintTitleBar(PixelCanvas canvas)
    {
        var bar = layout.TitleBar;
        for (var column = 0; column < bar.Width; column++)
        {
            var progress = bar.Width > 1 ? column / (double)(bar.Width - 1) : 0;
            canvas.VerticalLine(bar.X + column, bar.Y, bar.Height, Blend(Palette.TitleGradientStart, Palette.TitleGradientEnd, progress));
        }

        PaintTitleIcon(canvas);

        var lineTop = bar.Y + (bar.Height - BitmapFont.LineHeight) / 2;
        BitmapFont.Bold.Draw(canvas, WindowTitle, layout.TitleTextLeft, lineTop, Palette.TitleText, layout.TitleTextClip);
    }

    void PaintTitleIcon(PixelCanvas canvas)
    {
        var target = layout.TitleIcon;
        for (var y = 0; y < titleIcon.Size && y < target.Height; y++)
        {
            for (var x = 0; x < titleIcon.Size && x < target.Width; x++)
            {
                if (titleIcon.IsOpaque(x, y))
                {
                    canvas.SetPixel(target.X + x, target.Y + y, titleIcon.IsWhite(x, y) ? Palette.White : Palette.Black);
                }
            }
        }
    }

    static void PaintLabeledButton(PixelCanvas canvas, PixelRect rect, string label, bool pressed)
    {
        PaintButtonFace(canvas, rect, pressed);

        var font = BitmapFont.Regular;
        var shift = pressed ? 1 : 0;
        var left = rect.X + (rect.Width - font.MeasureWidth(label)) / 2 + shift;
        var lineTop = rect.Y + (rect.Height - BitmapFont.LineHeight) / 2 + shift;
        font.Draw(canvas, label, left, lineTop, Palette.Text, rect.Inset(LabelClipInset));
    }

    static void PaintButtonFace(PixelCanvas canvas, PixelRect rect, bool pressed)
    {
        canvas.Fill(rect, Palette.Face);
        BevelPainter.Draw(canvas, rect, pressed ? BevelStyle.PressedButton : BevelStyle.RaisedButton);
    }

    static Color Blend(Color from, Color to, double progress) =>
        new(
            (byte)Math.Round(from.R + (to.R - from.R) * progress),
            (byte)Math.Round(from.G + (to.G - from.G) * progress),
            (byte)Math.Round(from.B + (to.B - from.B) * progress));
}
