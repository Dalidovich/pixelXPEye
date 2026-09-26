using pixelXPEye.Rendering;
using pixelXPEye.Text;

namespace pixelXPEye.Chrome;

public sealed class ChromeLayout
{
    public const int FrameThickness = 3;
    public const int TitleHeight = 18;
    public const int ContentPadding = 8;
    public const int PanelBevel = 2;
    public const int ButtonHeight = 23;
    public const int ButtonGap = 6;
    public const int ButtonCount = 3;
    public const int MinButtonWidth = 75;
    public const int MinViewportWidth = 64;
    public const int MinViewportHeight = 32;
    const int IconSize = 16;
    const int IconLeftMargin = 2;
    const int IconTextGap = 3;
    const int CloseButtonWidth = 16;
    const int CloseButtonHeight = 14;
    const int CloseButtonRightMargin = 2;
    const int TitleTextCloseGap = 2;
    const int InfoLineIndent = 16;

    const int ContentTop = FrameThickness + TitleHeight;
    const int ContentLeft = FrameThickness + ContentPadding;

    public ChromeLayout(int width, int height, int infoLineCount)
    {
        Width = width;
        Height = height;
        InfoLineCount = infoLineCount;

        Window = new PixelRect(0, 0, width, height);
        TitleBar = new PixelRect(FrameThickness, FrameThickness, width - 2 * FrameThickness, TitleHeight);
        TitleIcon = new PixelRect(TitleBar.X + IconLeftMargin, TitleBar.Y + (TitleHeight - IconSize) / 2, IconSize, IconSize);
        CloseButton = new PixelRect(
            TitleBar.Right - CloseButtonRightMargin - CloseButtonWidth,
            TitleBar.Y + (TitleHeight - CloseButtonHeight) / 2,
            CloseButtonWidth,
            CloseButtonHeight);
        TitleTextLeft = TitleIcon.Right + IconTextGap;
        TitleTextClip = new PixelRect(TitleTextLeft, TitleBar.Y, CloseButton.X - TitleTextCloseGap - TitleTextLeft, TitleHeight);

        var contentWidth = width - 2 * ContentLeft;
        var infoHeight = BitmapFont.LineHeight * infoLineCount;
        var panelHeight = height - (ContentTop + ContentPadding) - BottomReserve(infoLineCount);
        EyePanel = new PixelRect(ContentLeft, ContentTop + ContentPadding, contentWidth, panelHeight);
        EyeViewport = EyePanel.Inset(PanelBevel);

        InfoBlock = new PixelRect(ContentLeft, EyePanel.Bottom + ContentPadding, contentWidth, infoHeight);
        InfoHeaderLeft = ContentLeft;
        InfoLineLeft = ContentLeft + InfoLineIndent;

        var buttonTop = InfoBlock.Bottom + ContentPadding;
        var buttonWidth = (contentWidth - (ButtonCount - 1) * ButtonGap) / ButtonCount;
        var remainder = contentWidth - (ButtonCount - 1) * ButtonGap - buttonWidth * ButtonCount;
        OkButton = new PixelRect(ContentLeft, buttonTop, buttonWidth, ButtonHeight);
        CancelButton = new PixelRect(OkButton.Right + ButtonGap, buttonTop, buttonWidth, ButtonHeight);
        HelpButton = new PixelRect(CancelButton.Right + ButtonGap, buttonTop, buttonWidth + remainder, ButtonHeight);
        ButtonRow = new PixelRect(ContentLeft, buttonTop, contentWidth, ButtonHeight);
    }

    public static int MinimumWidth =>
        2 * ContentLeft + Math.Max(
            ButtonCount * MinButtonWidth + (ButtonCount - 1) * ButtonGap,
            MinViewportWidth + 2 * PanelBevel);

    public int Width { get; }

    public int Height { get; }

    public int InfoLineCount { get; }

    public PixelRect Window { get; }

    public PixelRect TitleBar { get; }

    public PixelRect TitleIcon { get; }

    public PixelRect CloseButton { get; }

    public int TitleTextLeft { get; }

    public PixelRect TitleTextClip { get; }

    public PixelRect EyePanel { get; }

    public PixelRect EyeViewport { get; }

    public PixelRect InfoBlock { get; }

    public int InfoHeaderLeft { get; }

    public int InfoLineLeft { get; }

    public PixelRect ButtonRow { get; }

    public PixelRect OkButton { get; }

    public PixelRect CancelButton { get; }

    public PixelRect HelpButton { get; }

    public static int MinimumHeight(int infoLineCount) =>
        ContentTop + ContentPadding + MinViewportHeight + 2 * PanelBevel + BottomReserve(infoLineCount);

    public PixelRect BoundsOf(ChromeButton button) => button switch
    {
        ChromeButton.Close => CloseButton,
        ChromeButton.Ok => OkButton,
        ChromeButton.Cancel => CancelButton,
        ChromeButton.Help => HelpButton,
        _ => default,
    };

    public ChromeButton ButtonAt(int x, int y)
    {
        foreach (var button in new[] { ChromeButton.Close, ChromeButton.Ok, ChromeButton.Cancel, ChromeButton.Help })
        {
            if (BoundsOf(button).Contains(x, y))
            {
                return button;
            }
        }

        return ChromeButton.None;
    }

    public bool IsDragArea(int x, int y) => TitleBar.Contains(x, y) && !CloseButton.Contains(x, y);

    static int BottomReserve(int infoLineCount) =>
        ContentPadding + BitmapFont.LineHeight * infoLineCount + ContentPadding + ButtonHeight + ContentPadding + FrameThickness;
}
