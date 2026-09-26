namespace pixelXPEye.Text;

public sealed class Glyph
{
    public const int RowCount = 10;
    const char RowSeparator = '|';
    const char InkMark = '#';

    readonly bool[] ink;

    Glyph(int width, bool[] ink)
    {
        Width = width;
        this.ink = ink;
    }

    public int Width { get; }

    public bool IsInk(int x, int row) => ink[row * Width + x];

    public static Glyph Parse(string pattern)
    {
        var rows = pattern.Split(RowSeparator);
        if (rows.Length > RowCount)
        {
            throw new ArgumentException($"Glyph pattern has {rows.Length} rows; at most {RowCount} are allowed.", nameof(pattern));
        }

        var width = rows.Max(row => row.Length);
        var ink = new bool[width * RowCount];
        for (var row = 0; row < rows.Length; row++)
        {
            for (var x = 0; x < rows[row].Length; x++)
            {
                ink[row * width + x] = rows[row][x] == InkMark;
            }
        }

        return new Glyph(width, ink);
    }

    public Glyph Emboldened()
    {
        var width = Width + 1;
        var bold = new bool[width * RowCount];
        for (var row = 0; row < RowCount; row++)
        {
            for (var x = 0; x < width; x++)
            {
                var current = x < Width && IsInk(x, row);
                var previous = x > 0 && IsInk(x - 1, row);
                bold[row * width + x] = current || previous;
            }
        }

        return new Glyph(width, bold);
    }
}
