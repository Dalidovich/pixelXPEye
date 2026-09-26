using System.Buffers.Binary;

namespace pixelXPEye.Rendering;

public static class IcoDecoder
{
    const int DirectoryHeaderSize = 6;
    const int DirectoryEntrySize = 16;
    const int SupportedBitCount = 32;
    const int BytesPerPixel = 4;

    public static IconFrame ReadFrame(byte[] ico, int size)
    {
        var data = ico.AsSpan();
        var count = BinaryPrimitives.ReadUInt16LittleEndian(data[4..]);

        for (var index = 0; index < count; index++)
        {
            var entry = data.Slice(DirectoryHeaderSize + index * DirectoryEntrySize, DirectoryEntrySize);
            var width = entry[0] == 0 ? 256 : entry[0];
            if (width != size)
            {
                continue;
            }

            var length = (int)BinaryPrimitives.ReadUInt32LittleEndian(entry[8..]);
            var offset = (int)BinaryPrimitives.ReadUInt32LittleEndian(entry[12..]);
            return DecodeBitmap(data.Slice(offset, length), size);
        }

        throw new InvalidDataException($"Icon has no {size}x{size} frame.");
    }

    static IconFrame DecodeBitmap(ReadOnlySpan<byte> image, int size)
    {
        var headerSize = BinaryPrimitives.ReadInt32LittleEndian(image);
        var bitCount = BinaryPrimitives.ReadUInt16LittleEndian(image[14..]);
        if (bitCount != SupportedBitCount)
        {
            throw new InvalidDataException($"Icon frame {size}x{size} uses {bitCount} bits per pixel; only {SupportedBitCount} is supported.");
        }

        var pixels = image[headerSize..];
        var stride = size * BytesPerPixel;
        var rgba = new byte[size * stride];

        for (var y = 0; y < size; y++)
        {
            var sourceRow = pixels.Slice((size - 1 - y) * stride, stride);
            for (var x = 0; x < size; x++)
            {
                var source = x * BytesPerPixel;
                var target = y * stride + source;
                rgba[target] = sourceRow[source + 2];
                rgba[target + 1] = sourceRow[source + 1];
                rgba[target + 2] = sourceRow[source];
                rgba[target + 3] = sourceRow[source + 3];
            }
        }

        return new IconFrame(size, rgba);
    }
}
