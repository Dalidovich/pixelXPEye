namespace pixelXPEye.Eye.Geometry;

public sealed record EyeProportions(
    double SlitHalfWidthRatio,
    double SlitHeightRatio,
    double UpperLidRiseRatio,
    double TiltDegrees,
    double IrisDiameterToSlitHeight,
    double PupilDiameterToIris)
{
    public static EyeProportions Classic { get; } = new(0.36, 0.36, 0.19, -3, 0.72, 0.55);

    public double LowerLidDropRatio => SlitHeightRatio - UpperLidRiseRatio;
}
