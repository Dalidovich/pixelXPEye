using pixelXPEye.Eye.Geometry;

namespace pixelXPEye.Eye;

public sealed class GazeSmoother
{
    const double ConvergenceRate = 3.0;

    readonly double smoothingSeconds;

    public GazeSmoother(double smoothingSeconds)
    {
        this.smoothingSeconds = smoothingSeconds;
    }

    public Vector2D Offset { get; private set; }

    public void Reset(Vector2D offset) => Offset = offset;

    public Vector2D Advance(Vector2D target, double elapsedSeconds)
    {
        var blend = 1 - Math.Exp(-ConvergenceRate * Math.Max(0, elapsedSeconds) / smoothingSeconds);
        Offset += (target - Offset) * blend;
        return Offset;
    }
}
