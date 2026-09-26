using pixelXPEye.Rendering;

namespace pixelXPEye.App;

public static class AppIcon
{
    const string ResourceName = "pixelXPEye.Assets.pixelXPEye.ico";

    public static IconFrame Load(int size)
    {
        using var stream = typeof(AppIcon).Assembly.GetManifestResourceStream(ResourceName)
            ?? throw new InvalidOperationException($"Embedded resource '{ResourceName}' is missing.");
        using var buffer = new MemoryStream();
        stream.CopyTo(buffer);
        return IcoDecoder.ReadFrame(buffer.ToArray(), size);
    }
}
