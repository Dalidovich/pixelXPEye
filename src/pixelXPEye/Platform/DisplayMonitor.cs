namespace pixelXPEye.Platform;

public sealed record DisplayMonitor(IntPtr Handle, ScreenRect Bounds, ScreenRect WorkArea, bool IsPrimary);
