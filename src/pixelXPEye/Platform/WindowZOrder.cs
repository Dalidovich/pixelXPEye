namespace pixelXPEye.Platform;

public static class WindowZOrder
{
    public static void MakeTopmost(IntPtr window)
    {
        NativeMethods.SetWindowPos(
            window,
            NativeMethods.TopmostWindowHandle,
            0,
            0,
            0,
            0,
            NativeMethods.SetWindowPosNoMove | NativeMethods.SetWindowPosNoSize | NativeMethods.SetWindowPosNoActivate);
    }
}
