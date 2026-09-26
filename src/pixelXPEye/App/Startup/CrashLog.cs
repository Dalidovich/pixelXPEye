using System.Text;

namespace pixelXPEye.App.Startup;

public static class CrashLog
{
    static readonly Encoding Utf8WithoutBom = new UTF8Encoding(false);

    public static void TryAppend(string path, Exception failure)
    {
        try
        {
            var entry = $"[{DateTime.UtcNow:O}] {failure}{Environment.NewLine}{Environment.NewLine}";
            File.AppendAllText(path, entry, Utf8WithoutBom);
        }
        catch (Exception)
        {
        }
    }
}
