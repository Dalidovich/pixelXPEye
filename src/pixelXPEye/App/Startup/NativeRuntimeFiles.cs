namespace pixelXPEye.App.Startup;

public static class NativeRuntimeFiles
{
    const string ResourcePrefix = "pixelXPEye.Runtime.";

    public static IReadOnlyList<string> FileNames { get; } =
    [
        "csfml-system.dll",
        "csfml-window.dll",
        "csfml-graphics.dll",
    ];

    public static Stream OpenResource(string fileName)
    {
        var resourceName = ResourcePrefix + fileName;
        return typeof(NativeRuntimeFiles).Assembly.GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException($"Embedded resource '{resourceName}' is missing.");
    }
}
