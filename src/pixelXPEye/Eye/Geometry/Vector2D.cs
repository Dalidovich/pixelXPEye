namespace pixelXPEye.Eye.Geometry;

public readonly record struct Vector2D(double X, double Y)
{
    public static Vector2D Zero => default;

    public double Length => Math.Sqrt(LengthSquared);

    public double LengthSquared => X * X + Y * Y;

    public double Dot(Vector2D other) => X * other.X + Y * other.Y;

    public double DistanceTo(Vector2D other) => (this - other).Length;

    public Vector2D Normalized()
    {
        var length = Length;
        return length > 0 ? this / length : Zero;
    }

    public Vector2D Rotated(double radians)
    {
        var cos = Math.Cos(radians);
        var sin = Math.Sin(radians);
        return new Vector2D(X * cos - Y * sin, X * sin + Y * cos);
    }

    public static Vector2D operator +(Vector2D left, Vector2D right) => new(left.X + right.X, left.Y + right.Y);

    public static Vector2D operator -(Vector2D left, Vector2D right) => new(left.X - right.X, left.Y - right.Y);

    public static Vector2D operator -(Vector2D value) => new(-value.X, -value.Y);

    public static Vector2D operator *(Vector2D value, double factor) => new(value.X * factor, value.Y * factor);

    public static Vector2D operator /(Vector2D value, double divisor) => new(value.X / divisor, value.Y / divisor);
}
