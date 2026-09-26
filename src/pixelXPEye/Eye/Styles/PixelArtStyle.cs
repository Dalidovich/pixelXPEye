using pixelXPEye.Rendering;

namespace pixelXPEye.Eye.Styles;

public sealed class PixelArtStyle : CellEyeStyle
{
    const int CellsAcrossComposition = 80;
    const int MinCellSize = 2;
    const double DarkLimit = 0.3;
    const double LightLimit = 0.68;
    const double OutlineCells = 0.7;

    readonly bool[] outline;

    public PixelArtStyle(PixelRect viewport)
        : this(viewport, CellSizeFor(viewport))
    {
    }

    PixelArtStyle(PixelRect viewport, int cellSize)
        : base(viewport, cellSize, cellSize)
    {
        var lens = Field.Geometry.Lens;
        var limit = OutlineCells * cellSize;
        outline = new bool[Columns * Rows];
        for (var row = 0; row < Rows; row++)
        {
            for (var column = 0; column < Columns; column++)
            {
                var point = CellCenterOffset(column, row);
                var distance = lens.Contains(point)
                    ? Math.Min(lens.Upper.Inset(point), lens.Lower.Inset(point))
                    : lens.DistanceOutside(point).Distance;
                outline[row * Columns + column] = distance < limit;
            }
        }
    }

    protected override void PaintCell(PixelCanvas canvas, int column, int row, double tone)
    {
        if (outline[row * Columns + column] || tone < DarkLimit)
        {
            FillCell(canvas, column, row, false);
            return;
        }

        FillCell(canvas, column, row, tone >= LightLimit || (column + row) % 2 == 0);
    }

    static int CellSizeFor(PixelRect viewport) =>
        Math.Max(MinCellSize, (int)Math.Round(CompositionScale(viewport) / (double)CellsAcrossComposition));
}
