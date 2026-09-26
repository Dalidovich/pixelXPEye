namespace pixelXPEye.Settings;

public static class SettingsStore
{
    public static SettingsLoadResult Load(string path)
    {
        if (TryRead(path, out var settings))
        {
            return new SettingsLoadResult(settings, false);
        }

        var rewritten = TryWrite(path, AppSettings.Default);
        return new SettingsLoadResult(AppSettings.Default, !rewritten);
    }

    static bool TryRead(string path, out AppSettings settings)
    {
        settings = AppSettings.Default;

        string json;
        try
        {
            json = File.ReadAllText(path);
        }
        catch (IOException)
        {
            return false;
        }
        catch (UnauthorizedAccessException)
        {
            return false;
        }

        return SettingsSerializer.TryParse(json, out settings);
    }

    static bool TryWrite(string path, AppSettings settings)
    {
        try
        {
            File.WriteAllBytes(path, SettingsSerializer.Serialize(settings));
            return true;
        }
        catch (IOException)
        {
            return false;
        }
        catch (UnauthorizedAccessException)
        {
            return false;
        }
    }
}
