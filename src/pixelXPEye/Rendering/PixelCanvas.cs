using SFML.Graphics;

namespace pixelXPEye.Rendering;

public sealed class PixelCanvas
{
    const int BytesPerPixel = 4;

    public PixelCanvas(int width, int height)
    {
        Width = width;
        Height = height;
        Pixels = new byte[width * height * BytesPerPixel];
    }

    public int Width { get; }

    public int Height { get; }

    public byte[] Pixels { get; }

    public PixelRect Bounds => new(0, 0, Width, Height);

    public void SetPixel(int x, int y, Color color)
    {
        if ((uint)x >= (uint)Width || (uint)y >= (uint)Height)
        {
            return;
        }

        Write((y * Width + x) * BytesPerPixel, color);
    }

    public void Fill(PixelRect rect, Color color)
    {
        var clipped = rect.Intersect(Bounds);
        for (var y = clipped.Y; y < clipped.Bottom; y++)
        {
            var offset = (y * Width + clipped.X) * BytesPerPixel;
            for (var x = 0; x < clipped.Width; x++, offset += BytesPerPixel)
            {
                Write(offset, color);
            }
        }
    }

    public void HorizontalLine(int x, int y, int length, Color color) => Fill(new PixelRect(x, y, length, 1), color);

    public void VerticalLine(int x, int y, int length, Color color) => Fill(new PixelRect(x, y, 1, length), color);

    public void CopyRegion(PixelRect region, byte[] destination)
    {
        var rowBytes = region.Width * BytesPerPixel;
        for (var row = 0; row < region.Height; row++)
        {
            var source = ((region.Y + row) * Width + region.X) * BytesPerPixel;
            Buffer.BlockCopy(Pixels, source, destination, row * rowBytes, rowBytes);
        }
    }

    void Write(int offset, Color color)
    {
        Pixels[offset] = color.R;
        Pixels[offset + 1] = color.G;
        Pixels[offset + 2] = color.B;
        Pixels[offset + 3] = byte.MaxValue;
    }
}
