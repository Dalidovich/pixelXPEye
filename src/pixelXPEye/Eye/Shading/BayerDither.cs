namespace pixelXPEye.Eye.Shading;

public static class BayerDither
{
    const int Levels = 16;

    static readonly int[] Matrix = [0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5];

    public static bool IsWhite(double tone, int x, int y) =>
        tone * Levels > Matrix[((y & 3) << 2) | (x & 3)] + 0.5;
}
