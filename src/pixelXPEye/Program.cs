using pixelXPEye.App;
using pixelXPEye.App.Startup;

namespace pixelXPEye;

public class Program
{
    const int SuccessExitCode = 0;
    const int FailureExitCode = 1;

    public static int Main(string[] args)
    {
        PortablePaths? paths = null;

        try
        {
            paths = PortablePaths.Resolve();
            InstallCrashHandler(paths);

            var unpacker = new RuntimeUnpacker(paths);
            if (!unpacker.IsComplete())
            {
                unpacker.Unpack();
                return SuccessExitCode;
            }

            EyeApplication.Run(paths);
            return SuccessExitCode;
        }
        catch (Exception failure)
        {
            if (paths is not null)
            {
                CrashLog.TryAppend(paths.CrashLogFile, failure);
            }

            return FailureExitCode;
        }
    }

    static void InstallCrashHandler(PortablePaths paths)
    {
        AppDomain.CurrentDomain.UnhandledException += (_, args) =>
        {
            if (args.ExceptionObject is Exception failure)
            {
                CrashLog.TryAppend(paths.CrashLogFile, failure);
            }

            Environment.Exit(FailureExitCode);
        };
    }
}
