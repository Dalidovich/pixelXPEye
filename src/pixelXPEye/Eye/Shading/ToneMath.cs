namespace pixelXPEye.Eye.Shading;

public static class ToneMath
{
    public static double Ramp(double from, double to, double value)
    {
        var t = Math.Clamp((value - from) / (to - from), 0, 1);
        return t * t * (3 - 2 * t);
    }

    public static double Bump(double value, double center, double width)
    {
        var distance = (value - center) / width;
        return Math.Exp(-distance * distance);
    }
}
