using pixelXPEye.Eye.Geometry;

namespace pixelXPEye.Eye.Shading;

public static class BloodshotVeins
{
    const int Seed = 9;
    const int VeinCount = 22;
    const float VeinTone = 0.04f;
    const double StepToScale = 2.0 / 320;
    const double BranchChance = 0.09;
    const int MinSteps = 10;
    const int MaxSteps = 27;
    const int MinBranchingSteps = 8;
    const double SamplePixels = 0.5;

    public static void Paint(float[] tones, EyeGeometry geometry)
    {
        var random = new Random(Seed);
        var lens = geometry.Lens;
        var scale = geometry.Scale;
        var step = Math.Max(1.0, StepToScale * scale);
        var chordCenter = (lens.InnerCorner + lens.OuterCorner) / 2;
        var rise = geometry.Proportions.UpperLidRiseRatio * scale;
        var drop = geometry.Proportions.LowerLidDropRatio * scale;

        for (var vein = 0; vein < VeinCount; vein++)
        {
            var side = random.Next(2) == 0 ? -1 : 1;
            var along = side * (0.6 + 0.38 * random.NextDouble());
            var across = -0.6 + 1.2 * random.NextDouble();
            var reach = (across < 0 ? rise : drop) * (1 - along * along) * 0.9;
            var start = chordCenter + lens.Axis * (along * lens.HalfWidth) + lens.Down * (across * reach);
            var heading = Math.Atan2(-start.Y, -start.X) + (random.NextDouble() - 0.5);
            Walk(tones, geometry, random, start, heading, random.Next(MinSteps, MaxSteps), step, true);
        }
    }

    static void Walk(float[] tones, EyeGeometry geometry, Random random, Vector2D position, double heading, int steps, double step, bool thick)
    {
        for (var index = 0; index < steps; index++)
        {
            heading += random.NextDouble() - 0.5;
            var next = position + new Vector2D(Math.Cos(heading), Math.Sin(heading)) * step;
            Stroke(tones, geometry, position, next, thick && index < steps / 3);
            position = next;

            if (steps > MinBranchingSteps && random.NextDouble() < BranchChance)
            {
                var turn = (random.Next(2) == 0 ? -1 : 1) * (0.5 + 0.6 * random.NextDouble());
                Walk(tones, geometry, random, position, heading + turn, steps / 2, step, false);
            }
        }
    }

    static void Stroke(float[] tones, EyeGeometry geometry, Vector2D from, Vector2D to, bool thick)
    {
        var samples = Math.Max(1, (int)Math.Ceiling(from.DistanceTo(to) / SamplePixels));
        for (var sample = 0; sample <= samples; sample++)
        {
            var point = from + (to - from) * (sample / (double)samples);
            Stamp(tones, geometry, point);
            if (thick)
            {
                Stamp(tones, geometry, point + new Vector2D(0, 1));
            }
        }
    }

    static void Stamp(float[] tones, EyeGeometry geometry, Vector2D point)
    {
        var x = geometry.CenterX + (int)Math.Round(point.X, MidpointRounding.AwayFromZero);
        var y = geometry.CenterY + (int)Math.Round(point.Y, MidpointRounding.AwayFromZero);
        if ((uint)x >= (uint)geometry.ViewportWidth || (uint)y >= (uint)geometry.ViewportHeight)
        {
            return;
        }

        if (!geometry.Lens.Contains(geometry.OffsetOf(x, y)))
        {
            return;
        }

        var index = y * geometry.ViewportWidth + x;
        tones[index] = Math.Min(tones[index], VeinTone);
    }
}
