namespace pixelXPEye.Chrome;

public sealed class ButtonPressTracker
{
    public ChromeButton Pressed { get; private set; }

    public bool IsActive => Pressed != ChromeButton.None;

    public void Press(ChromeButton button) => Pressed = button;

    public ChromeButton ShownPressed(ChromeButton hovered) => hovered == Pressed ? Pressed : ChromeButton.None;

    public ChromeButton Release(ChromeButton hovered)
    {
        var activated = ShownPressed(hovered);
        Pressed = ChromeButton.None;
        return activated;
    }
}
