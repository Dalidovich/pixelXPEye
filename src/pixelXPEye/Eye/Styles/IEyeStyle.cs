using pixelXPEye.Eye.Geometry;
using pixelXPEye.Rendering;

namespace pixelXPEye.Eye.Styles;

public interface IEyeStyle
{
    Vector2D ClampGaze(Vector2D target);

    PixelRect PaintStatic(PixelCanvas canvas);

    PixelRect PaintFrame(PixelCanvas canvas, Vector2D gaze, double elapsedSeconds);
}
