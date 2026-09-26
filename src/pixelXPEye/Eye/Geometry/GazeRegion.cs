namespace pixelXPEye.Eye.Geometry;

public sealed class GazeRegion
{
    const double RasterSafetyMargin = 1.0;

    readonly Circle upper;
    readonly Circle lower;

    public GazeRegion(EyeGeometry geometry)
    {
        var clearance = geometry.PupilRadius + RasterSafetyMargin;
        upper = geometry.Lens.Upper.Shrunk(clearance);
        lower = geometry.Lens.Lower.Shrunk(clearance);
    }

    public bool Contains(Vector2D offset) => upper.Contains(offset) && lower.Contains(offset);

    public Vector2D Clamp(Vector2D direction)
    {
        if (direction == Vector2D.Zero || Contains(direction))
        {
            return direction;
        }

        var unit = direction.Normalized();
        var reach = Math.Min(RayExit(upper, unit), RayExit(lower, unit));
        return unit * Math.Max(0, reach);
    }

    static double RayExit(Circle circle, Vector2D unit)
    {
        var projection = unit.Dot(circle.Center);
        var discriminant = projection * projection - circle.Center.LengthSquared + circle.Radius * circle.Radius;
        return projection + Math.Sqrt(Math.Max(0, discriminant));
    }
}
