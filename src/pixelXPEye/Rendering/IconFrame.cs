namespace pixelXPEye.Rendering;

public sealed class IconFrame
{
    const int BytesPerPixel = 4;
    const byte OpaqueThreshold = 128;

    public IconFrame(int size, byte[] rgba)
    {
        Size = size;
        Rgba = rgba;
    }

    public int Size { get; }

    public byte[] Rgba { get; }

    public bool IsOpaque(int x, int y) => Rgba[(y * Size + x) * BytesPerPixel + 3] >= OpaqueThreshold;

    public bool IsWhite(int x, int y) => Rgba[(y * Size + x) * BytesPerPixel] >= OpaqueThreshold;
}
