using pixelXPEye.Eye.Styles;

namespace pixelXPEye.Chrome.Info;

public static class InfoBlockText
{
    const string Header = "TRACKING:";
    const string ReadOnlySettingsLine = "Settings: read-only";
    const string SwitchHintLine = "Click the eye for the next style";
    const int BaseLineCount = 5;

    public static int LineCount(bool settingsReadOnly) => settingsReadOnly ? BaseLineCount + 1 : BaseLineCount;

    public static IReadOnlyList<string> Compose(TrackingSnapshot snapshot)
    {
        var monitor = snapshot.CursorMonitorBounds;
        var lines = new List<string>(LineCount(snapshot.SettingsReadOnly))
        {
            Header,
            FormattableString.Invariant($"Cursor: {snapshot.CursorX}, {snapshot.CursorY}"),
            FormattableString.Invariant(
                $"Monitor: {snapshot.CursorMonitorNumber}/{snapshot.MonitorCount} {monitor.Width}x{monitor.Height} @ ({monitor.Left}, {monitor.Top})"),
            $"Gaze: {GazeCompass.Describe(snapshot.GazeX, snapshot.GazeY)}",
            FormattableString.Invariant($"Window: {snapshot.WindowX}, {snapshot.WindowY} on monitor {snapshot.WindowMonitorNumber}"),
        };

        if (snapshot.SettingsReadOnly)
        {
            lines.Add(ReadOnlySettingsLine);
        }

        return lines;
    }

    public static IReadOnlyList<string> ComposeStyle(EyeStyleEntry style, int number, int count, bool settingsReadOnly)
    {
        var descriptionLines = BaseLineCount - 2;
        var lines = new List<string>(LineCount(settingsReadOnly))
        {
            FormattableString.Invariant($"STYLE {number}/{count}: {style.Name}"),
        };

        for (var index = 0; index < descriptionLines; index++)
        {
            lines.Add(index < style.Description.Count ? style.Description[index] : string.Empty);
        }

        lines.Add(SwitchHintLine);

        if (settingsReadOnly)
        {
            lines.Add(ReadOnlySettingsLine);
        }

        return lines;
    }
}
