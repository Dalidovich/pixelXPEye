using System.Diagnostics;

namespace pixelXPEye.App.Startup;

public sealed class PortablePaths
{
    const string RuntimeFolderName = "runtime";
    const string SettingsFileName = "settings.json";
    const string CrashLogFileName = "crash.log";

    PortablePaths(string appDirectory)
    {
        AppDirectory = appDirectory;
        RuntimeDirectory = Path.Combine(appDirectory, RuntimeFolderName);
        SettingsFile = Path.Combine(appDirectory, SettingsFileName);
        CrashLogFile = Path.Combine(appDirectory, CrashLogFileName);
    }

    public string AppDirectory { get; }

    public string RuntimeDirectory { get; }

    public string SettingsFile { get; }

    public string CrashLogFile { get; }

    public string RuntimeFile(string fileName) => Path.Combine(RuntimeDirectory, fileName);

    public static PortablePaths Resolve()
    {
        var executable = Environment.ProcessPath;
        if (string.IsNullOrEmpty(executable))
        {
            using var process = Process.GetCurrentProcess();
            executable = process.MainModule?.FileName;
        }

        if (string.IsNullOrEmpty(executable))
        {
            throw new InvalidOperationException("Unable to determine the path of the running executable.");
        }

        var directory = Path.GetDirectoryName(Path.GetFullPath(executable))
            ?? throw new InvalidOperationException($"Executable path '{executable}' has no parent directory.");

        return new PortablePaths(directory);
    }
}
