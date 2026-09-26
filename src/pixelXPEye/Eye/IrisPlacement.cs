using pixelXPEye.Eye.Geometry;
using pixelXPEye.Rendering;

namespace pixelXPEye.Eye;

public readonly record struct IrisPlacement(int CenterX, int CenterY, double Radius)
{
    public PixelRect Bounds
    {
        get
        {
            var reach = (int)Math.Ceiling(Radius) + 1;
            return new PixelRect(CenterX - reach, CenterY - reach, 2 * reach + 1, 2 * reach + 1);
        }
    }

    public Vector2D OffsetOf(int x, int y) => new(x - CenterX, y - CenterY);

    public bool Covers(int x, int y)
    {
        double dx = x - CenterX;
        double dy = y - CenterY;
        return dx * dx + dy * dy <= Radius * Radius;
    }
}
