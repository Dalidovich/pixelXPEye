using pixelXPEye.Eye.Geometry;
using pixelXPEye.Eye.Shading;
using pixelXPEye.Rendering;

namespace pixelXPEye.Eye.Styles;

public sealed class ManyEyesStyle : IEyeStyle
{
    const int Seed = 11;
    const double ColumnSpacing = 0.2;
    const double RowSpacing = 0.187;
    const double JitterX = 0.025;
    const double JitterY = 0.02;
    const double MinSize = 0.55;
    const double MaxTiltDegrees = 20;
    const double HalfWidth = 0.09;
    const double UpperRise = 0.05;
    const double LowerDrop = 0.043;
    const double IrisRadius = 0.036;
    const double IrisReach = 0.03;
    const double HaloFalloff = 0.025;
    const double HaloMargin = 0.1;
    const double LidLine = 0.007;
    const double MaxGazeFactor = 4;

    readonly ViewportTarget target;
    readonly EyeGeometry geometry;
    readonly List<SmallEye> eyes = [];
    readonly float[] tones;
    readonly int[] owner;
    readonly PixelRect paintedBounds;

    public ManyEyesStyle(PixelRect viewport)
    {
        target = new ViewportTarget(viewport);
        geometry = new EyeGeometry(viewport.Width, viewport.Height);
        tones = new float[viewport.Width * viewport.Height];
        owner = new int[tones.Length];
        Array.Fill(owner, -1);

        var random = new Random(Seed);
        for (var index = 0; index < tones.Length; index++)
        {
            tones[index] = (float)(0.05 + 0.04 * random.NextDouble());
        }

        var scale = geometry.Scale;
        var columns = Math.Max(1, (int)(viewport.Width / (ColumnSpacing * scale)));
        var rows = Math.Max(1, (int)(viewport.Height / (RowSpacing * scale)));
        for (var row = 0; row < rows; row++)
        {
            for (var column = 0; column < columns; column++)
            {
                var size = (MinSize + (1 - MinSize) * random.NextDouble()) * scale;
                var center = new Vector2D(
                    viewport.Width / 2.0 + ((column - (columns - 1) / 2.0) * ColumnSpacing + (random.NextDouble() * 2 - 1) * JitterX) * scale,
                    viewport.Height / 2.0 + ((row - (rows - 1) / 2.0) * RowSpacing + (random.NextDouble() * 2 - 1) * JitterY) * scale);
                var tilt = (random.NextDouble() * 2 - 1) * MaxTiltDegrees * Math.PI / 180;
                var up = UpperRise * size;
                var down = LowerDrop * size;
                var lens = new EyeLens(HalfWidth * size, up, down, up - (up + down) / 2, tilt);
                var reach = (int)Math.Ceiling(HalfWidth * size) + 2;
                var bounds = new PixelRect((int)center.X - reach, (int)center.Y - reach, 2 * reach + 1, 2 * reach + 1)
                    .Intersect(target.LocalBounds);
                var eye = new SmallEye(eyes.Count, center, size, lens, bounds);
                eyes.Add(eye);
                paintedBounds = paintedBounds.Union(bounds);
            }
        }

        var lidLines = new bool[tones.Length];
        foreach (var eye in eyes)
        {
            BakeEye(eye, lidLines);
        }

        for (var index = 0; index < tones.Length; index++)
        {
            if (lidLines[index])
            {
                tones[index] = 0;
            }
        }
    }

    public Vector2D ClampGaze(Vector2D target)
    {
        var limit = MaxGazeFactor * (this.target.Width + this.target.Height);
        var length = target.Length;
        return length > limit ? target * (limit / length) : target;
    }

    public PixelRect PaintStatic(PixelCanvas canvas)
    {
        for (var y = 0; y < target.Height; y++)
        {
            for (var x = 0; x < target.Width; x++)
            {
                target.Set(canvas, x, y, BayerDither.IsWhite(tones[y * target.Width + x], x, y));
            }
        }

        return target.Viewport;
    }

    public PixelRect PaintFrame(PixelCanvas canvas, Vector2D gaze, double elapsedSeconds)
    {
        var cursor = new Vector2D(geometry.CenterX + gaze.X, geometry.CenterY + gaze.Y);
        foreach (var eye in eyes)
        {
            var toCursor = cursor - eye.Center;
            var distance = toCursor.Length;
            var iris = distance > 0
                ? eye.Center + toCursor * (Math.Min(distance, IrisReach * eye.Size) / distance)
                : eye.Center;
            PaintEye(canvas, eye, iris);
        }

        return target.ToCanvas(paintedBounds);
    }

    void PaintEye(PixelCanvas canvas, SmallEye eye, Vector2D iris)
    {
        var bounds = eye.Bounds;
        var radius = IrisRadius * eye.Size;
        for (var y = bounds.Y; y < bounds.Bottom; y++)
        {
            for (var x = bounds.X; x < bounds.Right; x++)
            {
                var index = y * target.Width + x;
                double tone = tones[index];
                if (owner[index] == eye.Index)
                {
                    var dx = x - iris.X;
                    var dy = y - iris.Y;
                    if (dx * dx + dy * dy < radius * radius)
                    {
                        tone = IrisTone(dx, dy, radius);
                    }
                }

                target.Set(canvas, x, y, BayerDither.IsWhite(tone, x, y));
            }
        }
    }

    static double IrisTone(double dx, double dy, double radius)
    {
        var distance = Math.Sqrt(dx * dx + dy * dy);
        if (Math.Sqrt(Math.Pow(dx + 0.35 * radius, 2) + Math.Pow(dy + 0.38 * radius, 2)) < 0.2 * radius)
        {
            return EyeToneField.HighlightTone;
        }

        if (distance > 0.85 * radius || distance < 0.45 * radius)
        {
            return 0;
        }

        return 0.25 + 0.15 * Math.Sin(Math.Atan2(dy, dx) * 17);
    }

    void BakeEye(SmallEye eye, bool[] lidLines)
    {
        var margin = (int)Math.Ceiling(HaloMargin * eye.Size);
        var area = new PixelRect(eye.Bounds.X - margin, eye.Bounds.Y - margin, eye.Bounds.Width + 2 * margin, eye.Bounds.Height + 2 * margin)
            .Intersect(target.LocalBounds);
        for (var y = area.Y; y < area.Bottom; y++)
        {
            for (var x = area.X; x < area.Right; x++)
            {
                var index = y * target.Width + x;
                var point = new Vector2D(x, y) - eye.Center;
                if (eye.Lens.Contains(point))
                {
                    owner[index] = eye.Index;
                    var upper = eye.Lens.Upper.Inset(point);
                    var lower = eye.Lens.Lower.Inset(point);
                    tones[index] = (float)(1 - 0.55 * Math.Exp(-upper / (0.012 * eye.Size)) - 0.4 * Math.Exp(-lower / (0.004 * eye.Size)));
                    continue;
                }

                var distance = eye.Lens.DistanceOutside(point).Distance;
                var halo = 0.05 + 0.32 * Math.Exp(-distance / (HaloFalloff * eye.Size));
                tones[index] = Math.Max(tones[index], (float)halo);
                if (distance < LidLine * eye.Size)
                {
                    lidLines[index] = true;
                }
            }
        }
    }

    sealed record SmallEye(int Index, Vector2D Center, double Size, EyeLens Lens, PixelRect Bounds);
}
