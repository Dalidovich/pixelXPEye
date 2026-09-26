using pixelXPEye.Eye.Geometry;

namespace pixelXPEye.Eye.Shading;

public sealed class MaskRaster
{
    const double SamplePixels = 0.5;

    readonly bool[] mask;

    public MaskRaster(int width, int height)
    {
        Width = width;
        Height = height;
        mask = new bool[width * height];
    }

    public int Width { get; }

    public int Height { get; }

    public bool this[int x, int y] => mask[y * Width + x];

    public void Disk(Vector2D center, double radius)
    {
        var left = Math.Max(0, (int)Math.Floor(center.X - radius));
        var right = Math.Min(Width - 1, (int)Math.Ceiling(center.X + radius));
        var top = Math.Max(0, (int)Math.Floor(center.Y - radius));
        var bottom = Math.Min(Height - 1, (int)Math.Ceiling(center.Y + radius));
        for (var y = top; y <= bottom; y++)
        {
            for (var x = left; x <= right; x++)
            {
                var dx = x - center.X;
                var dy = y - center.Y;
                if (dx * dx + dy * dy <= radius * radius)
                {
                    mask[y * Width + x] = true;
                }
            }
        }
    }

    public void Polyline(IReadOnlyList<Vector2D> points, double width)
    {
        for (var index = 1; index < points.Count; index++)
        {
            var from = points[index - 1];
            var to = points[index];
            var samples = Math.Max(1, (int)Math.Ceiling(from.DistanceTo(to) / SamplePixels));
            for (var sample = 0; sample <= samples; sample++)
            {
                Disk(from + (to - from) * (sample / (double)samples), width / 2);
            }
        }
    }

    public void Triangle(Vector2D a, Vector2D b, Vector2D c)
    {
        var left = Math.Max(0, (int)Math.Floor(Math.Min(a.X, Math.Min(b.X, c.X))));
        var right = Math.Min(Width - 1, (int)Math.Ceiling(Math.Max(a.X, Math.Max(b.X, c.X))));
        var top = Math.Max(0, (int)Math.Floor(Math.Min(a.Y, Math.Min(b.Y, c.Y))));
        var bottom = Math.Min(Height - 1, (int)Math.Ceiling(Math.Max(a.Y, Math.Max(b.Y, c.Y))));
        for (var y = top; y <= bottom; y++)
        {
            for (var x = left; x <= right; x++)
            {
                var point = new Vector2D(x, y);
                var ab = Side(a, b, point);
                var bc = Side(b, c, point);
                var ca = Side(c, a, point);
                if ((ab >= 0 && bc >= 0 && ca >= 0) || (ab <= 0 && bc <= 0 && ca <= 0))
                {
                    mask[y * Width + x] = true;
                }
            }
        }
    }

    static double Side(Vector2D from, Vector2D to, Vector2D point) =>
        (to.X - from.X) * (point.Y - from.Y) - (to.Y - from.Y) * (point.X - from.X);
}
