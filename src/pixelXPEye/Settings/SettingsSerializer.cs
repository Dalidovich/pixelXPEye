using System.Text.Json;

namespace pixelXPEye.Settings;

public static class SettingsSerializer
{
    static readonly JsonSerializerOptions WriteOptions = new() { WriteIndented = true };

    public static byte[] Serialize(AppSettings settings) =>
        JsonSerializer.SerializeToUtf8Bytes(settings, WriteOptions);

    public static bool TryParse(string json, out AppSettings settings)
    {
        settings = AppSettings.Default;

        JsonDocument document;
        try
        {
            document = JsonDocument.Parse(json);
        }
        catch (JsonException)
        {
            return false;
        }

        using (document)
        {
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object)
            {
                return false;
            }

            var defaults = AppSettings.Default;
            if (!TryReadInt(root, nameof(AppSettings.WindowWidth), defaults.WindowWidth, out var width)
                || !TryReadInt(root, nameof(AppSettings.WindowHeight), defaults.WindowHeight, out var height)
                || !TryReadBool(root, nameof(AppSettings.AlwaysOnTop), defaults.AlwaysOnTop, out var alwaysOnTop)
                || !TryReadInt(root, nameof(AppSettings.FrameRateLimit), defaults.FrameRateLimit, out var frameRate)
                || !TryReadDouble(root, nameof(AppSettings.GazeSmoothingSeconds), defaults.GazeSmoothingSeconds, out var smoothing))
            {
                return false;
            }

            settings = new AppSettings(width, height, alwaysOnTop, frameRate, smoothing);
            return true;
        }
    }

    static bool TryReadInt(JsonElement root, string name, int fallback, out int value)
    {
        value = fallback;
        if (!root.TryGetProperty(name, out var element))
        {
            return true;
        }

        if (element.ValueKind != JsonValueKind.Number || !element.TryGetInt64(out var raw))
        {
            return false;
        }

        value = (int)Math.Clamp(raw, int.MinValue, int.MaxValue);
        return true;
    }

    static bool TryReadDouble(JsonElement root, string name, double fallback, out double value)
    {
        value = fallback;
        if (!root.TryGetProperty(name, out var element))
        {
            return true;
        }

        if (element.ValueKind != JsonValueKind.Number || !element.TryGetDouble(out var raw) || !double.IsFinite(raw))
        {
            return false;
        }

        value = raw;
        return true;
    }

    static bool TryReadBool(JsonElement root, string name, bool fallback, out bool value)
    {
        value = fallback;
        if (!root.TryGetProperty(name, out var element))
        {
            return true;
        }

        if (element.ValueKind is not (JsonValueKind.True or JsonValueKind.False))
        {
            return false;
        }

        value = element.GetBoolean();
        return true;
    }
}
