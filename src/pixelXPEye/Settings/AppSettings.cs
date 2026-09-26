namespace pixelXPEye.Settings;

public sealed record AppSettings(
    int WindowWidth,
    int WindowHeight,
    bool AlwaysOnTop,
    int FrameRateLimit,
    double GazeSmoothingSeconds)
{
    public static AppSettings Default { get; } = new(320, 320, true, 60, 0.25);
}
