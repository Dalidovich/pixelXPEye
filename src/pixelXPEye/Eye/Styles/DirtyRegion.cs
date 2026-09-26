using pixelXPEye.Rendering;

namespace pixelXPEye.Eye.Styles;

public sealed class DirtyRegion
{
    PixelRect previous;

    public PixelRect Advance(PixelRect current, PixelRect bounds)
    {
        var clipped = current.Intersect(bounds);
        var dirty = clipped.Union(previous);
        previous = clipped;
        return dirty;
    }
}
