namespace pixelXPEye.Eye.Shading;

public static class LineStroke
{
    public static bool IsWhite(double tone, double cycles)
    {
        if (tone <= 0 || tone >= 1)
        {
            return tone >= 1;
        }

        var stroke = (1 - Math.Cos(2 * Math.PI * cycles)) / 2;
        return stroke >= 1 - tone;
    }
}
