using pixelXPEye.Eye.Shading;
using pixelXPEye.Rendering;
using static pixelXPEye.Eye.Shading.ToneMath;

namespace pixelXPEye.Eye.Styles;

public sealed class LedMatrixStyle : CellEyeStyle
{
    const int LedsAcrossComposition = 40;
    const int MinCellSize = 6;
    const double LedRadiusToCell = 0.34;
    const double ContrastFrom = 0.2;
    const double ContrastTo = 0.75;

    public LedMatrixStyle(PixelRect viewport)
        : this(viewport, CellSizeFor(viewport))
    {
    }

    LedMatrixStyle(PixelRect viewport, int cellSize)
        : base(viewport, cellSize, cellSize)
    {
    }

    protected override void PaintCell(PixelCanvas canvas, int column, int row, double tone)
    {
        FillCell(canvas, column, row, false);
        if (!BayerDither.IsWhite(Ramp(ContrastFrom, ContrastTo, tone), column, row))
        {
            return;
        }

        var center = CellWidth / 2.0;
        var radius = LedRadiusToCell * CellWidth;
        for (var dy = 0; dy < CellHeight; dy++)
        {
            for (var dx = 0; dx < CellWidth; dx++)
            {
                var ox = dx + 0.5 - center;
                var oy = dy + 0.5 - center;
                if (ox * ox + oy * oy <= radius * radius)
                {
                    SetCellPixel(canvas, column, row, dx, dy, true);
                }
            }
        }
    }

    static int CellSizeFor(PixelRect viewport) =>
        Math.Max(MinCellSize, (int)Math.Round(CompositionScale(viewport) / (double)LedsAcrossComposition));
}
