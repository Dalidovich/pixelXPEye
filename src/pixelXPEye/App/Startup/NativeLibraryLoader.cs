using System.Reflection;
using System.Runtime.InteropServices;

namespace pixelXPEye.App.Startup;

public static class NativeLibraryLoader
{
    const string LibraryExtension = ".dll";

    public static void Register(PortablePaths paths)
    {
        var handles = new Dictionary<string, IntPtr>(StringComparer.OrdinalIgnoreCase);
        foreach (var fileName in NativeRuntimeFiles.FileNames)
        {
            handles[Path.GetFileNameWithoutExtension(fileName)] = NativeLibrary.Load(paths.RuntimeFile(fileName));
        }

        IntPtr Resolve(string libraryName, Assembly assembly, DllImportSearchPath? searchPath)
        {
            var name = libraryName.EndsWith(LibraryExtension, StringComparison.OrdinalIgnoreCase)
                ? libraryName[..^LibraryExtension.Length]
                : libraryName;

            return handles.TryGetValue(name, out var handle) ? handle : IntPtr.Zero;
        }

        Assembly[] sfmlAssemblies =
        [
            typeof(SFML.System.Clock).Assembly,
            typeof(SFML.Window.Window).Assembly,
            typeof(SFML.Graphics.RenderWindow).Assembly,
        ];

        foreach (var assembly in sfmlAssemblies)
        {
            NativeLibrary.SetDllImportResolver(assembly, Resolve);
        }
    }
}
