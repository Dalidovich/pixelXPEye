using pixelXPEye.Platform;

namespace pixelXPEye.Chrome.Info;

public sealed record TrackingSnapshot(
    int CursorX,
    int CursorY,
    int CursorMonitorNumber,
    int MonitorCount,
    ScreenRect CursorMonitorBounds,
    int GazeX,
    int GazeY,
    int WindowX,
    int WindowY,
    int WindowMonitorNumber,
    bool SettingsReadOnly);
