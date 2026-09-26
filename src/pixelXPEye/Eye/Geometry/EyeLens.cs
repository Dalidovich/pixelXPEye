namespace pixelXPEye.Eye.Geometry;

public sealed class EyeLens
{
    public EyeLens(double halfWidth, double upperRise, double lowerDrop, double chordOffset, double tiltRadians)
    {
        HalfWidth = halfWidth;
        Axis = new Vector2D(1, 0).Rotated(tiltRadians);
        Down = new Vector2D(0, 1).Rotated(tiltRadians);

        var chordCenter = Down * chordOffset;
        var upperRadius = CircleRadiusThrough(halfWidth, upperRise);
        var lowerRadius = CircleRadiusThrough(halfWidth, lowerDrop);
        Upper = new Circle(chordCenter + Down * (upperRadius - upperRise), upperRadius);
        Lower = new Circle(chordCenter - Down * (lowerRadius - lowerDrop), lowerRadius);
        InnerCorner = chordCenter - Axis * halfWidth;
        OuterCorner = chordCenter + Axis * halfWidth;
    }

    public double HalfWidth { get; }

    public Vector2D Axis { get; }

    public Vector2D Down { get; }

    public Circle Upper { get; }

    public Circle Lower { get; }

    public Vector2D InnerCorner { get; }

    public Vector2D OuterCorner { get; }

    public bool Contains(Vector2D point) => Upper.Inset(point) > 0 && Lower.Inset(point) > 0;

    public double Along(Vector2D point) => point.Dot(Axis) / HalfWidth;

    public LensDistance DistanceOutside(Vector2D point)
    {
        var toUpper = ArcDistance(Upper, Lower, point);
        var toLower = ArcDistance(Lower, Upper, point);
        return toUpper <= toLower ? new LensDistance(toUpper, true) : new LensDistance(toLower, false);
    }

    double ArcDistance(Circle arcCircle, Circle bounding, Vector2D point)
    {
        var offset = point - arcCircle.Center;
        var length = offset.Length;
        if (length > 0)
        {
            var nearest = arcCircle.Center + offset * (arcCircle.Radius / length);
            if (bounding.Inset(nearest) >= 0)
            {
                return Math.Abs(length - arcCircle.Radius);
            }
        }

        return Math.Min(point.DistanceTo(InnerCorner), point.DistanceTo(OuterCorner));
    }

    static double CircleRadiusThrough(double halfChord, double sagitta) =>
        (halfChord * halfChord + sagitta * sagitta) / (2 * sagitta);
}
