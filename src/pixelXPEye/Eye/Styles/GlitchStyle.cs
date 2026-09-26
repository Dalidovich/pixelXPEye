using pixelXPEye.Eye.Geometry;
using pixelXPEye.Eye.Shading;
using pixelXPEye.Rendering;

namespace pixelXPEye.Eye.Styles;

public sealed class GlitchStyle : IEyeStyle
{
    const int Seed = 13;
    const double CalmChance = 0.35;
    const double MinCalmSeconds = 0.3;
    const double MaxCalmSeconds = 1.5;
    const double MinBurstSeconds = 0.05;
    const double MaxBurstSeconds = 0.3;
    const double MaxShiftToWidth = 0.14;
    const int MaxShiftBands = 20;
    const int MaxInvertBlocks = 6;
    const int MaxSmearBands = 4;
    const int MaxNoiseRows = 3;

    readonly ViewportTarget target;
    readonly EyeToneField field;
    readonly GazeRegion gazeRegion;
    readonly DirtyRegion dirty = new();
    readonly bool[] clean;
    readonly int[] rowShift;
    readonly int[] rowSource;
    readonly bool[] noiseRow;
    readonly List<PixelRect> invertBlocks = [];
    readonly Random random = new(Seed);
    double secondsUntilChange;
    int noiseSeed;

    public GlitchStyle(PixelRect viewport)
    {
        target = new ViewportTarget(viewport);
        field = new EyeToneField(new EyeGeometry(viewport.Width, viewport.Height));
        gazeRegion = new GazeRegion(field.Geometry);
        clean = new bool[field.Width * field.Height];
        rowShift = new int[field.Height];
        rowSource = new int[field.Height];
        noiseRow = new bool[field.Height];
        Calm();
    }

    public Vector2D ClampGaze(Vector2D target) => gazeRegion.Clamp(target);

    public PixelRect PaintStatic(PixelCanvas canvas)
    {
        RefreshClean(field.Bounds, null);
        Compose(canvas);
        return target.Viewport;
    }

    public PixelRect PaintFrame(PixelCanvas canvas, Vector2D gaze, double elapsedSeconds)
    {
        var placement = field.Place(gaze);
        RefreshClean(dirty.Advance(placement.Bounds, field.Bounds), placement);

        secondsUntilChange -= elapsedSeconds;
        if (secondsUntilChange <= 0)
        {
            if (random.NextDouble() < CalmChance)
            {
                Calm();
            }
            else
            {
                Burst();
            }
        }

        Compose(canvas);
        return target.Viewport;
    }

    void RefreshClean(PixelRect region, IrisPlacement? placement)
    {
        for (var y = region.Y; y < region.Bottom; y++)
        {
            for (var x = region.X; x < region.Right; x++)
            {
                clean[y * field.Width + x] = BayerDither.IsWhite(field.ToneAt(x, y, placement), x, y);
            }
        }
    }

    void Calm()
    {
        ResetRows();
        invertBlocks.Clear();
        secondsUntilChange = Between(MinCalmSeconds, MaxCalmSeconds);
    }

    void Burst()
    {
        ResetRows();
        invertBlocks.Clear();
        var width = field.Width;
        var height = field.Height;
        var maxShift = Math.Max(1, (int)(width * MaxShiftToWidth));

        for (var band = random.Next(3, MaxShiftBands); band > 0; band--)
        {
            var top = random.Next(height);
            var shift = random.Next(-maxShift, maxShift + 1);
            for (var y = top; y < Math.Min(height, top + random.Next(2, 12)); y++)
            {
                rowShift[y] = shift;
            }
        }

        for (var band = random.Next(MaxSmearBands + 1); band > 0; band--)
        {
            var top = random.Next(height);
            for (var y = top; y < Math.Min(height, top + random.Next(6, 30)); y++)
            {
                rowSource[y] = top;
            }
        }

        for (var block = random.Next(MaxInvertBlocks + 1); block > 0; block--)
        {
            invertBlocks.Add(new PixelRect(random.Next(width), random.Next(height), random.Next(10, 60), random.Next(4, 30)));
        }

        for (var row = random.Next(MaxNoiseRows + 1); row > 0; row--)
        {
            noiseRow[random.Next(height)] = true;
        }

        noiseSeed = random.Next();
        secondsUntilChange = Between(MinBurstSeconds, MaxBurstSeconds);
    }

    void ResetRows()
    {
        for (var y = 0; y < field.Height; y++)
        {
            rowShift[y] = 0;
            rowSource[y] = y;
            noiseRow[y] = false;
        }
    }

    void Compose(PixelCanvas canvas)
    {
        var width = field.Width;
        for (var y = 0; y < field.Height; y++)
        {
            var sourceRow = rowSource[y] * width;
            for (var x = 0; x < width; x++)
            {
                var white = noiseRow[y]
                    ? Hash(x, y) % 2 == 0
                    : clean[sourceRow + Wrap(x - rowShift[y], width)];
                if (IsInverted(x, y))
                {
                    white = !white;
                }

                target.Set(canvas, x, y, white);
            }
        }
    }

    bool IsInverted(int x, int y)
    {
        foreach (var block in invertBlocks)
        {
            if (block.Contains(x, y))
            {
                return true;
            }
        }

        return false;
    }

    uint Hash(int x, int y) => unchecked((uint)(x * 73856093 ^ y * 19349663 ^ noiseSeed) * 2654435761u >> 16);

    double Between(double min, double max) => min + (max - min) * random.NextDouble();

    static int Wrap(int value, int size) => ((value % size) + size) % size;
}
