using pixelXPEye.Eye.Geometry;
using pixelXPEye.Rendering;

namespace pixelXPEye.Eye.Styles;

public abstract class FieldEyeStyle : IEyeStyle
{
    readonly DirtyRegion dirty = new();
    readonly GazeRegion gazeRegion;

    protected FieldEyeStyle(PixelRect viewport, EyeToneField field)
    {
        Target = new ViewportTarget(viewport);
        Field = field;
        gazeRegion = new GazeRegion(field.Geometry);
    }

    protected ViewportTarget Target { get; }

    protected EyeToneField Field { get; }

    public Vector2D ClampGaze(Vector2D target) => gazeRegion.Clamp(target);

    public virtual PixelRect PaintStatic(PixelCanvas canvas)
    {
        Paint(canvas, Field.Bounds, null);
        return Target.Viewport;
    }

    public virtual PixelRect PaintFrame(PixelCanvas canvas, Vector2D gaze, double elapsedSeconds)
    {
        var placement = Field.Place(gaze);
        var region = dirty.Advance(placement.Bounds, Field.Bounds);
        Paint(canvas, region, placement);
        return Target.ToCanvas(region);
    }

    protected abstract bool IsWhite(int x, int y, IrisPlacement? placement);

    void Paint(PixelCanvas canvas, PixelRect region, IrisPlacement? placement)
    {
        for (var y = region.Y; y < region.Bottom; y++)
        {
            for (var x = region.X; x < region.Right; x++)
            {
                Target.Set(canvas, x, y, IsWhite(x, y, placement));
            }
        }
    }
}
