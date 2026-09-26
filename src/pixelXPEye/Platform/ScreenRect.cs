namespace pixelXPEye.Platform;

public readonly record struct ScreenRect(int Left, int Top, int Width, int Height)
{
    public int Right => Left + Width;

    public int Bottom => Top + Height;

    public bool Contains(int x, int y) => x >= Left && x < Right && y >= Top && y < Bottom;

    public long DistanceSquaredTo(int x, int y)
    {
        long dx = x < Left ? Left - x : x >= Right ? x - (Right - 1) : 0;
        long dy = y < Top ? Top - y : y >= Bottom ? y - (Bottom - 1) : 0;
        return dx * dx + dy * dy;
    }
}
