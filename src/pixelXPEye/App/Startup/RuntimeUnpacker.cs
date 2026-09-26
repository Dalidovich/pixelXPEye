using pixelXPEye.Settings;

namespace pixelXPEye.App.Startup;

public sealed class RuntimeUnpacker
{
    readonly PortablePaths paths;

    public RuntimeUnpacker(PortablePaths paths)
    {
        this.paths = paths;
    }

    public bool IsComplete() =>
        NativeRuntimeFiles.FileNames.All(name => File.Exists(paths.RuntimeFile(name)))
        && File.Exists(paths.SettingsFile);

    public void Unpack()
    {
        Directory.CreateDirectory(paths.RuntimeDirectory);

        foreach (var name in NativeRuntimeFiles.FileNames)
        {
            var target = paths.RuntimeFile(name);
            if (!File.Exists(target))
            {
                AtomicFileWriter.WriteIfAbsent(target, stream => CopyResource(name, stream));
            }
        }

        if (!File.Exists(paths.SettingsFile))
        {
            var content = SettingsSerializer.Serialize(AppSettings.Default);
            AtomicFileWriter.WriteIfAbsent(paths.SettingsFile, stream => stream.Write(content));
        }
    }

    static void CopyResource(string name, Stream destination)
    {
        using var source = NativeRuntimeFiles.OpenResource(name);
        source.CopyTo(destination);
    }
}
