namespace pixelXPEye.App.Startup;

public static class AtomicFileWriter
{
    public static void WriteIfAbsent(string targetPath, Action<Stream> writeContent)
    {
        var temporaryPath = $"{targetPath}.{Environment.ProcessId}.tmp";

        try
        {
            using (var stream = new FileStream(temporaryPath, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                writeContent(stream);
                stream.Flush(true);
            }

            File.Move(temporaryPath, targetPath, overwrite: false);
        }
        catch (IOException) when (File.Exists(targetPath))
        {
        }
        finally
        {
            TryDelete(temporaryPath);
        }
    }

    static void TryDelete(string path)
    {
        try
        {
            File.Delete(path);
        }
        catch (IOException)
        {
        }
        catch (UnauthorizedAccessException)
        {
        }
    }
}
