using pixelXPEye.Eye.Geometry;

namespace pixelXPEye.Eye.Shading;

public static class LashPainter
{
    const int Seed = 1998;
    const float LashTone = 0.02f;
    const double MinSpacing = 3.0;
    const double SpacingRatio = 0.024;
    const double StepPixels = 0.4;
    const double Curl = 0.25;
    const double ThickBaseMinScale = 160;
    const double ThickBaseFraction = 0.35;

    static readonly LashRow UpperRow = new(0.04, 0.96, 1.0, 0.035, 0.030, 55, 0.0);
    static readonly LashRow LowerRow = new(0.14, 0.92, 0.6, 0.016, 0.014, 60, 0.012);

    public static void Paint(float[] tones, EyeGeometry geometry)
    {
        var random = new Random(Seed);
        PaintRow(tones, geometry, geometry.Lens.Upper, UpperRow, random);
        PaintRow(tones, geometry, geometry.Lens.Lower, LowerRow, random);
    }

    static void PaintRow(float[] tones, EyeGeometry geometry, Circle arc, LashRow row, Random random)
    {
        var lens = geometry.Lens;
        var scale = geometry.Scale;
        var innerAngle = arc.AngleOf(lens.InnerCorner);
        var outerAngle = arc.AngleOf(lens.OuterCorner);
        var arcLength = arc.Radius * Math.Abs(outerAngle - innerAngle) * (row.To - row.From);
        var spacing = Math.Max(MinSpacing, SpacingRatio * scale);
        var count = Math.Max(3, (int)Math.Round(arcLength / spacing * row.Density));
        var thickBase = scale >= ThickBaseMinScale;

        for (var index = 0; index < count; index++)
        {
            var jitter = (random.NextDouble() - 0.5) * 0.5;
            var position = row.From + (row.To - row.From) * ((index + 0.5 + jitter) / count);
            var angle = innerAngle + (outerAngle - innerAngle) * position;
            var normal = new Vector2D(Math.Cos(angle), Math.Sin(angle));
            var sideSign = Math.Sign(position - 0.5);
            var side = lens.Axis * (sideSign == 0 ? 1 : sideSign);
            var lean = Math.Abs(2 * position - 1) * row.MaxLeanDegrees * Math.PI / 180;
            var direction = (normal * Math.Cos(lean) + side * Math.Sin(lean)).Normalized();
            var profile = 1 - (2 * position - 1) * (2 * position - 1);
            var length = scale * (row.BaseLength + row.ProfileLength * profile) * (0.8 + 0.4 * random.NextDouble());
            var start = arc.PointAt(angle) + normal * (row.StartOffset * scale);

            var steps = Math.Max(1, (int)Math.Ceiling(length / StepPixels));
            for (var step = 0; step <= steps; step++)
            {
                var t = step / (double)steps;
                var point = start + direction * (length * t) + side * (length * Curl * t * t);
                Stamp(tones, geometry, point);
                if (thickBase && t < ThickBaseFraction)
                {
                    Stamp(tones, geometry, point + side);
                }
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

        if (geometry.Lens.Contains(geometry.OffsetOf(x, y)))
        {
            return;
        }

        var index = y * geometry.ViewportWidth + x;
        tones[index] = Math.Min(tones[index], LashTone);
    }
}
