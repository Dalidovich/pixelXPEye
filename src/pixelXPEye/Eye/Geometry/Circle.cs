namespace pixelXPEye.Eye.Geometry;

public readonly record struct Circle(Vector2D Center, double Radius)
{
    public double Inset(Vector2D point) => Radius - point.DistanceTo(Center);

    public bool Contains(Vector2D point) => Inset(point) >= 0;

    public Circle Shrunk(double amount) => this with { Radius = Radius - amount };

    public Vector2D PointAt(double angle) => Center + new Vector2D(Math.Cos(angle), Math.Sin(angle)) * Radius;

    public double AngleOf(Vector2D point) => Math.Atan2(point.Y - Center.Y, point.X - Center.X);
}
