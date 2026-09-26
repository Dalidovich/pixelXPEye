using pixelXPEye.Rendering;

namespace pixelXPEye.Eye.Styles;

public sealed class TinyIconStyle : CellEyeStyle
{
    const int CellsAcrossComposition = 32;
    const int MinCellSize = 2;

    static readonly int[] Bayer2 = [0, 2, 3, 1];

    public TinyIconStyle(PixelRect viewport)
        : this(viewport, CellSizeFor(viewport))
    {
    }

    TinyIconStyle(PixelRect viewport, int cellSize)
        : base(viewport, cellSize, cellSize)
    {
    }

    protected override void PaintCell(PixelCanvas canvas, int column, int row, double tone) =>
        FillCell(canvas, column, row, tone * 4 > Bayer2[((row & 1) << 1) | (column & 1)] + 0.5);

    static int CellSizeFor(PixelRect viewport) =>
        Math.Max(MinCellSize, (int)Math.Round(CompositionScale(viewport) / (double)CellsAcrossComposition));
}
