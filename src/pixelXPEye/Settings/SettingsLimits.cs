using pixelXPEye.Chrome;

namespace pixelXPEye.Settings;

public static class SettingsLimits
{
    public const int MinFrameRateLimit = 15;
    public const int MaxFrameRateLimit = 144;
    public const double MinGazeSmoothingSeconds = 0.05;
    public const double MaxGazeSmoothingSeconds = 1.0;

    public static AppSettings Apply(AppSettings settings, int maxWindowWidth, int maxWindowHeight, int infoLineCount) =>
        new(
            ClampWithMinimumPriority(settings.WindowWidth, ChromeLayout.MinimumWidth, maxWindowWidth),
            ClampWithMinimumPriority(settings.WindowHeight, ChromeLayout.MinimumHeight(infoLineCount), maxWindowHeight),
            settings.AlwaysOnTop,
            Math.Clamp(settings.FrameRateLimit, MinFrameRateLimit, MaxFrameRateLimit),
            Math.Clamp(settings.GazeSmoothingSeconds, MinGazeSmoothingSeconds, MaxGazeSmoothingSeconds));

    static int ClampWithMinimumPriority(int value, int minimum, int maximum) =>
        Math.Clamp(value, minimum, Math.Max(minimum, maximum));
}
