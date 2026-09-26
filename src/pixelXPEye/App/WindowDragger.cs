using SFML.System;

namespace pixelXPEye.App;

public sealed class WindowDragger
{
    Vector2i grabOffset;

    public bool IsDragging { get; private set; }

    public void Begin(Vector2i grabOffsetInWindow)
    {
        grabOffset = grabOffsetInWindow;
        IsDragging = true;
    }

    public Vector2i Follow(Vector2i cursor) => cursor - grabOffset;

    public void End() => IsDragging = false;
}
