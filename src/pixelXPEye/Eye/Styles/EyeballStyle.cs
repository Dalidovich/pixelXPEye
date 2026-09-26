using System.Numerics;
using pixelXPEye.Eye.Geometry;
using pixelXPEye.Eye.Shading;
using pixelXPEye.Rendering;
using static pixelXPEye.Eye.Shading.ToneMath;

namespace pixelXPEye.Eye.Styles;

public sealed class EyeballStyle : IEyeStyle
{
    const double ReferenceScale = 320;
    const double SphereRadius = 0.26;
    const double SphereShiftX = -0.03;
    const double DepthToRadius = 1.2;
    const double MaxGazeDegrees = 50;
    const double IrisDegrees = 26;
    const double PupilDegrees = 12;
    const double LimbalWidth = 0.012;
    const double NerveWidth = 34;
    const float CorneaOffset = 0.46f;
    const float CorneaRadius = 0.65f;
    const double GlintMaxDegrees = 20;
    const double GlintRadius = 0.075;

    static readonly Vector3 Light = Vector3.Normalize(new Vector3(-0.55f, -0.65f, 0.55f));
    static readonly Vector3 HalfVector = Vector3.Normalize(Light + Vector3.UnitZ);

    readonly ViewportTarget target;
    readonly float[] background;
    readonly PixelRect sphereBounds;
    readonly Vector3[] normals;
    readonly bool[] onSphere;
    readonly float[] lambert;
    readonly float[] frameTones;
    readonly float[] diffusion;
    readonly double radius;
    readonly double centerX;
    readonly double centerY;

    public EyeballStyle(PixelRect viewport)
    {
        target = new ViewportTarget(viewport);
        var geometry = new EyeGeometry(viewport.Width, viewport.Height);
        var scale = geometry.Scale;
        radius = SphereRadius * scale;
        centerX = geometry.CenterX + SphereShiftX * scale;
        centerY = geometry.CenterY;

        background = BuildBackground(geometry, centerX, centerY);

        var reach = (int)Math.Ceiling(radius) + 1;
        sphereBounds = new PixelRect((int)centerX - reach, (int)centerY - reach, 2 * reach + 1, 2 * reach + 1)
            .Intersect(target.LocalBounds);
        var count = sphereBounds.Width * sphereBounds.Height;
        normals = new Vector3[count];
        onSphere = new bool[count];
        lambert = new float[count];
        frameTones = new float[count];
        diffusion = new float[count];

        for (var row = 0; row < sphereBounds.Height; row++)
        {
            for (var column = 0; column < sphereBounds.Width; column++)
            {
                var index = row * sphereBounds.Width + column;
                var nx = (sphereBounds.X + column - centerX) / radius;
                var ny = (sphereBounds.Y + row - centerY) / radius;
                var rr = nx * nx + ny * ny;
                if (rr >= 1)
                {
                    continue;
                }

                var normal = new Vector3((float)nx, (float)ny, (float)Math.Sqrt(1 - rr));
                normals[index] = normal;
                onSphere[index] = true;
                lambert[index] = Math.Clamp(Vector3.Dot(normal, Light), 0, 1);
            }
        }
    }

    public Vector2D ClampGaze(Vector2D target)
    {
        var limit = DepthToRadius * radius * Math.Tan(MaxGazeDegrees * Math.PI / 180);
        var length = target.Length;
        return length > limit ? target * (limit / length) : target;
    }

    public PixelRect PaintStatic(PixelCanvas canvas)
    {
        for (var y = 0; y < target.Height; y++)
        {
            for (var x = 0; x < target.Width; x++)
            {
                target.Set(canvas, x, y, BayerDither.IsWhite(background[y * target.Width + x], x, y));
            }
        }

        PaintSphere(canvas, Vector2D.Zero);
        return target.Viewport;
    }

    public PixelRect PaintFrame(PixelCanvas canvas, Vector2D gaze, double elapsedSeconds)
    {
        PaintSphere(canvas, gaze);
        return target.ToCanvas(sphereBounds);
    }

    void PaintSphere(PixelCanvas canvas, Vector2D gaze)
    {
        var direction = Vector3.Normalize(new Vector3((float)gaze.X, (float)gaze.Y, (float)(DepthToRadius * radius)));
        var across = Vector3.Normalize(Vector3.Cross(direction, Vector3.UnitY));
        var upward = Vector3.Cross(direction, across);
        var irisCos = Math.Cos(IrisDegrees * Math.PI / 180);
        var pupilCos = Math.Cos(PupilDegrees * Math.PI / 180);
        var glint = GlintDirection(direction);
        var glintX = centerX + glint.X * radius - sphereBounds.X;
        var glintY = centerY + glint.Y * radius - sphereBounds.Y;
        var glintRadius = GlintRadius * radius;

        for (var index = 0; index < normals.Length; index++)
        {
            diffusion[index] = 0;
            if (!onSphere[index])
            {
                continue;
            }

            var dx = index % sphereBounds.Width - glintX;
            var dy = index / sphereBounds.Width - glintY;
            frameTones[index] = dx * dx + dy * dy <= glintRadius * glintRadius
                ? EyeToneField.HighlightTone
                : (float)SurfaceTone(index, direction, across, upward, irisCos, pupilCos);
        }

        var width = sphereBounds.Width;
        for (var row = 0; row < sphereBounds.Height; row++)
        {
            for (var column = 0; column < width; column++)
            {
                var index = row * width + column;
                if (!onSphere[index])
                {
                    continue;
                }

                var value = frameTones[index] + diffusion[index];
                var white = value > 0.5f;
                var error = value - (white ? 1f : 0f);
                Spread(column + 1, row, error * 7 / 16);
                Spread(column - 1, row + 1, error * 3 / 16);
                Spread(column, row + 1, error * 5 / 16);
                Spread(column + 1, row + 1, error / 16);
                target.Set(canvas, sphereBounds.X + column, sphereBounds.Y + row, white);
            }
        }
    }

    static Vector3 GlintDirection(Vector3 direction)
    {
        var glint = Vector3.Normalize(direction * CorneaOffset + HalfVector * CorneaRadius);
        var cosine = Vector3.Dot(glint, direction);
        var maxCosine = (float)Math.Cos(GlintMaxDegrees * Math.PI / 180);
        if (cosine >= maxCosine)
        {
            return glint;
        }

        var sideways = Vector3.Normalize(glint - direction * cosine);
        return direction * maxCosine + sideways * MathF.Sqrt(1 - maxCosine * maxCosine);
    }

    double SurfaceTone(int index, Vector3 direction, Vector3 across, Vector3 upward, double irisCos, double pupilCos)
    {
        var normal = normals[index];
        var light = lambert[index];
        var cosine = Vector3.Dot(normal, direction);
        var angle = Math.Atan2(Vector3.Dot(normal, upward), Vector3.Dot(normal, across));

        if (cosine > pupilCos)
        {
            return 0.02;
        }

        if (cosine > irisCos)
        {
            if (cosine < irisCos + LimbalWidth)
            {
                return 0.03;
            }

            var band = Math.Clamp((cosine - irisCos) / (pupilCos - irisCos), 0, 1);
            return (0.2 + 0.3 * (1 - band) + 0.12 * Math.Sin(angle * 27 + 2 * Math.Sin(angle * 5))) * (0.35 + 0.65 * light);
        }

        var sclera = 0.12 + 0.88 * light;
        var vein = Math.Abs(Math.Sin(angle * 7 + 4 * Math.Acos(Math.Clamp(cosine, -1, 1)))) < 0.07 && cosine < 0.55;
        return vein ? sclera * 0.45 : sclera;
    }

    void Spread(int column, int row, float error)
    {
        if ((uint)column >= (uint)sphereBounds.Width || (uint)row >= (uint)sphereBounds.Height)
        {
            return;
        }

        var index = row * sphereBounds.Width + column;
        if (onSphere[index])
        {
            diffusion[index] += error;
        }
    }

    static float[] BuildBackground(EyeGeometry geometry, double sphereX, double sphereY)
    {
        var width = geometry.ViewportWidth;
        var height = geometry.ViewportHeight;
        var scale = geometry.Scale;
        var stripe = 0.9 * ReferenceScale / scale;
        var tones = new float[width * height];

        var nerve = new MaskRaster(width, height);
        var origin = new Vector2D(geometry.CenterX, geometry.CenterY);
        nerve.Polyline(
            [
                new Vector2D(sphereX + 0.1 * scale, sphereY + 0.1 * scale),
                origin + new Vector2D(0.3, 0.22) * scale,
                origin + new Vector2D(0.6, 0.3) * scale,
            ],
            NerveWidth * scale / ReferenceScale);

        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < width; x++)
            {
                var offset = geometry.OffsetOf(x, y);
                var unitX = offset.X / scale;
                var unitY = offset.Y / scale;
                var tone = 0.05 + 0.1 * Ramp(0.4, -0.4, unitY);
                if (nerve[x, y])
                {
                    tone = 0.3 + 0.18 * Math.Sin((offset.X - 0.4 * offset.Y) * stripe) - 0.15 * Ramp(0.1, 0.3, unitY - 0.3 * unitX);
                }

                tones[y * width + x] = (float)tone;
            }
        }

        return tones;
    }
}
