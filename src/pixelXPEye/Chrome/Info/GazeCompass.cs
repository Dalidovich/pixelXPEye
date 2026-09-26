namespace pixelXPEye.Chrome.Info;

public static class GazeCompass
{
    const string CenterLabel = "center";
    const int FullTurnDegrees = 360;
    const double SectorDegrees = 45;

    static readonly string[] Directions = ["E", "NE", "N", "NW", "W", "SW", "S", "SE"];

    public static string Describe(int dx, int dy)
    {
        if (dx == 0 && dy == 0)
        {
            return CenterLabel;
        }

        var degrees = Math.Atan2(-dy, dx) * 180 / Math.PI;
        var whole = (int)Math.Round(degrees, MidpointRounding.AwayFromZero);
        whole = ((whole % FullTurnDegrees) + FullTurnDegrees) % FullTurnDegrees;
        var sector = (int)Math.Floor((whole + SectorDegrees / 2) / SectorDegrees) % Directions.Length;
        return FormattableString.Invariant($"{whole}° {Directions[sector]}");
    }
}
