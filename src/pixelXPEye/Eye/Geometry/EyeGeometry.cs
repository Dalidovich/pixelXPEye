using pixelXPEye.Rendering;

namespace pixelXPEye.Eye.Geometry;

public sealed class EyeGeometry
{
    const int CompositionAspectWidth = 4;
    const int CompositionAspectHeight = 3;

    public EyeGeometry(int viewportWidth, int viewportHeight)
        : this(viewportWidth, viewportHeight, EyeProportions.Classic)
    {
    }

    public EyeGeometry(int viewportWidth, int viewportHeight, EyeProportions proportions)
    {
        Proportions = proportions;
        ViewportWidth = viewportWidth;
        ViewportHeight = viewportHeight;
        Composition = FitComposition(viewportWidth, viewportHeight);
        Scale = Composition.Width;
        CenterX = Composition.X + Composition.Width / 2;
        CenterY = Composition.Y + Composition.Height / 2;

        var slitHeight = proportions.SlitHeightRatio * Scale;
        var upperRise = proportions.UpperLidRiseRatio * Scale;
        Lens = new EyeLens(
            proportions.SlitHalfWidthRatio * Scale,
            upperRise,
            slitHeight - upperRise,
            upperRise - slitHeight / 2,
            proportions.TiltDegrees * Math.PI / 180);

        IrisRadius = proportions.IrisDiameterToSlitHeight * slitHeight / 2;
        PupilRadius = proportions.PupilDiameterToIris * IrisRadius;
        LargeHighlight = new Circle(new Vector2D(-0.35 * IrisRadius, -0.38 * IrisRadius), 0.15 * IrisRadius);
        SmallHighlight = new Circle(new Vector2D(-0.19 * IrisRadius, 0.04 * IrisRadius), 0.08 * IrisRadius);
    }

    public EyeProportions Proportions { get; }

    public int ViewportWidth { get; }

    public int ViewportHeight { get; }

    public PixelRect Composition { get; }

    public double Scale { get; }

    public int CenterX { get; }

    public int CenterY { get; }

    public EyeLens Lens { get; }

    public double IrisRadius { get; }

    public double PupilRadius { get; }

    public Circle LargeHighlight { get; }

    public Circle SmallHighlight { get; }

    public Vector2D OffsetOf(int x, int y) => new(x - CenterX, y - CenterY);

    public Vector2D Normalized(Vector2D offset) => offset / Scale;

    static PixelRect FitComposition(int width, int height)
    {
        var fitsByHeight = width * CompositionAspectHeight >= height * CompositionAspectWidth;
        var compositionWidth = fitsByHeight ? height * CompositionAspectWidth / CompositionAspectHeight : width;
        var compositionHeight = fitsByHeight ? height : width * CompositionAspectHeight / CompositionAspectWidth;
        return new PixelRect(
            (width - compositionWidth) / 2,
            (height - compositionHeight) / 2,
            compositionWidth,
            compositionHeight);
    }
}
