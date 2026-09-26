namespace pixelXPEye.Eye.Shading;

public sealed record LashRow(
    double From,
    double To,
    double Density,
    double BaseLength,
    double ProfileLength,
    double MaxLeanDegrees,
    double StartOffset);
