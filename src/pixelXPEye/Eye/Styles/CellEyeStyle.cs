using pixelXPEye.Eye.Geometry;
using pixelXPEye.Rendering;

namespace pixelXPEye.Eye.Styles;

public abstract class CellEyeStyle : IEyeStyle
{
    readonly DirtyRegion dirty = new();
    readonly GazeRegion gazeRegion;
    readonly int originX;
    readonly int originY;

    protected CellEyeStyle(PixelRect viewport, int cellWidth, int cellHeight)
    {
        Target = new ViewportTarget(viewport);
        Field = new EyeToneField(new EyeGeometry(viewport.Width, viewport.Height), fadeToComposition: false);
        gazeRegion = new GazeRegion(Field.Geometry);
        CellWidth = cellWidth;
        CellHeight = cellHeight;
        Columns = Math.Max(1, viewport.Width / cellWidth);
        Rows = Math.Max(1, viewport.Height / cellHeight);
        originX = (viewport.Width - Columns * cellWidth) / 2;
        originY = (viewport.Height - Rows * cellHeight) / 2;
    }

    protected ViewportTarget Target { get; }

    protected EyeToneField Field { get; }

    protected int CellWidth { get; }

    protected int CellHeight { get; }

    protected int Columns { get; }

    protected int Rows { get; }

    public Vector2D ClampGaze(Vector2D target) => gazeRegion.Clamp(target);

    public PixelRect PaintStatic(PixelCanvas canvas)
    {
        Target.Fill(canvas, Target.LocalBounds, false);
        PaintCells(canvas, 0, 0, Columns - 1, Rows - 1, null);
        return Target.Viewport;
    }

    public PixelRect PaintFrame(PixelCanvas canvas, Vector2D gaze, double elapsedSeconds)
    {
        var placement = Field.Place(gaze);
        var region = dirty.Advance(placement.Bounds, Field.Bounds);
        if (region.IsEmpty)
        {
            return default;
        }

        var firstColumn = Math.Clamp(FloorDivide(region.X - originX, CellWidth), 0, Columns - 1);
        var lastColumn = Math.Clamp(FloorDivide(region.Right - 1 - originX, CellWidth), 0, Columns - 1);
        var firstRow = Math.Clamp(FloorDivide(region.Y - originY, CellHeight), 0, Rows - 1);
        var lastRow = Math.Clamp(FloorDivide(region.Bottom - 1 - originY, CellHeight), 0, Rows - 1);
        PaintCells(canvas, firstColumn, firstRow, lastColumn, lastRow, placement);

        return Target.ToCanvas(new PixelRect(
            originX + firstColumn * CellWidth,
            originY + firstRow * CellHeight,
            (lastColumn - firstColumn + 1) * CellWidth,
            (lastRow - firstRow + 1) * CellHeight));
    }

    protected static int CompositionScale(PixelRect viewport) =>
        (int)new EyeGeometry(viewport.Width, viewport.Height).Scale;

    protected abstract void PaintCell(PixelCanvas canvas, int column, int row, double tone);

    protected void SetCellPixel(PixelCanvas canvas, int column, int row, int dx, int dy, bool white) =>
        Target.Set(canvas, originX + column * CellWidth + dx, originY + row * CellHeight + dy, white);

    protected void FillCell(PixelCanvas canvas, int column, int row, bool white) =>
        Target.Fill(canvas, new PixelRect(originX + column * CellWidth, originY + row * CellHeight, CellWidth, CellHeight), white);

    protected Vector2D CellCenterOffset(int column, int row) =>
        new(
            originX + (column + 0.5) * CellWidth - Field.Geometry.CenterX,
            originY + (row + 0.5) * CellHeight - Field.Geometry.CenterY);

    void PaintCells(PixelCanvas canvas, int firstColumn, int firstRow, int lastColumn, int lastRow, IrisPlacement? placement)
    {
        for (var row = firstRow; row <= lastRow; row++)
        {
            for (var column = firstColumn; column <= lastColumn; column++)
            {
                PaintCell(canvas, column, row, CellTone(column, row, placement));
            }
        }
    }

    double CellTone(int column, int row, IrisPlacement? placement)
    {
        var left = originX + column * CellWidth;
        var top = originY + row * CellHeight;
        var sum = 0.0;
        for (var y = top; y < top + CellHeight; y++)
        {
            for (var x = left; x < left + CellWidth; x++)
            {
                sum += Math.Clamp(Field.ToneAt(x, y, placement), 0, 1);
            }
        }

        return sum / (CellWidth * CellHeight);
    }

    static int FloorDivide(int value, int divisor) => (int)Math.Floor(value / (double)divisor);
}
