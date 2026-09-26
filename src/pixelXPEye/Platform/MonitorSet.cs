using System.Runtime.InteropServices;

namespace pixelXPEye.Platform;

public sealed class MonitorSet
{
    readonly IReadOnlyList<DisplayMonitor> monitors;

    MonitorSet(IReadOnlyList<DisplayMonitor> monitors)
    {
        this.monitors = monitors;
    }

    public int Count => monitors.Count;

    public DisplayMonitor this[int index] => monitors[index];

    public DisplayMonitor Primary => monitors.FirstOrDefault(monitor => monitor.IsPrimary) ?? monitors[0];

    public static MonitorSet Enumerate()
    {
        var found = Query();
        if (found.Count == 0)
        {
            throw new InvalidOperationException("No display monitors were found.");
        }

        return new MonitorSet(found);
    }

    public MonitorSet Refresh()
    {
        var found = Query();
        return found.Count == 0 ? this : new MonitorSet(found);
    }

    public int IndexNearest(int x, int y)
    {
        var handle = NativeMethods.MonitorFromPoint(new NativeMethods.Point { X = x, Y = y }, NativeMethods.MonitorDefaultToNearest);
        for (var index = 0; index < monitors.Count; index++)
        {
            if (monitors[index].Handle == handle)
            {
                return index;
            }
        }

        return IndexNearestByGeometry(x, y);
    }

    int IndexNearestByGeometry(int x, int y)
    {
        var bestIndex = 0;
        var bestDistance = long.MaxValue;
        for (var index = 0; index < monitors.Count; index++)
        {
            var distance = monitors[index].Bounds.DistanceSquaredTo(x, y);
            if (distance < bestDistance)
            {
                bestDistance = distance;
                bestIndex = index;
            }
        }

        return bestIndex;
    }

    static List<DisplayMonitor> Query()
    {
        var found = new List<DisplayMonitor>();

        bool Collect(IntPtr handle, IntPtr deviceContext, ref NativeMethods.Rect bounds, IntPtr data)
        {
            var info = new NativeMethods.MonitorInfo { Size = Marshal.SizeOf<NativeMethods.MonitorInfo>() };
            if (NativeMethods.GetMonitorInfo(handle, ref info))
            {
                found.Add(new DisplayMonitor(
                    handle,
                    ToScreenRect(info.Monitor),
                    ToScreenRect(info.Work),
                    (info.Flags & NativeMethods.MonitorInfoPrimaryFlag) != 0));
            }

            return true;
        }

        NativeMethods.EnumDisplayMonitors(IntPtr.Zero, IntPtr.Zero, Collect, IntPtr.Zero);

        found.Sort((left, right) => left.Bounds.Left != right.Bounds.Left
            ? left.Bounds.Left.CompareTo(right.Bounds.Left)
            : left.Bounds.Top.CompareTo(right.Bounds.Top));

        return found;
    }

    static ScreenRect ToScreenRect(NativeMethods.Rect rect) =>
        new(rect.Left, rect.Top, rect.Right - rect.Left, rect.Bottom - rect.Top);
}
