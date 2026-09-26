using System.Diagnostics;
using pixelXPEye.App.Startup;
using pixelXPEye.Chrome;
using pixelXPEye.Chrome.Info;
using pixelXPEye.Eye;
using pixelXPEye.Eye.Geometry;
using pixelXPEye.Eye.Styles;
using pixelXPEye.Platform;
using pixelXPEye.Rendering;
using pixelXPEye.Settings;
using SFML.Graphics;
using SFML.System;
using SFML.Window;

namespace pixelXPEye.App;

public sealed class EyeApplication : IDisposable
{
    const int WindowIconSize = 32;
    const int TitleIconSize = 16;

    readonly ChromeLayout layout;
    readonly bool settingsReadOnly;
    readonly PixelCanvas canvas;
    readonly ChromePainter chrome;
    readonly Vector2i eyeCenter;
    readonly GazeSmoother gazeSmoother;
    readonly RenderWindow window;
    readonly CanvasPresenter presenter;
    readonly WindowDragger dragger = new();
    readonly ButtonPressTracker buttons = new();
    readonly Stopwatch frameTimer = new();
    MonitorSet monitors;
    IEyeStyle style;
    int styleIndex;
    bool showStyleInfo;

    EyeApplication(AppSettings settings, bool settingsReadOnly, MonitorSet monitors, ChromeLayout layout)
    {
        this.layout = layout;
        this.settingsReadOnly = settingsReadOnly;
        this.monitors = monitors;

        canvas = new PixelCanvas(layout.Width, layout.Height);
        chrome = new ChromePainter(layout, AppIcon.Load(TitleIconSize));
        var eyeGeometry = new EyeGeometry(layout.EyeViewport.Width, layout.EyeViewport.Height);
        eyeCenter = new Vector2i(layout.EyeViewport.X + eyeGeometry.CenterX, layout.EyeViewport.Y + eyeGeometry.CenterY);
        style = EyeStyleCatalog.All[styleIndex].Create(layout.EyeViewport);
        gazeSmoother = new GazeSmoother(settings.GazeSmoothingSeconds);
        chrome.PaintStatic(canvas);
        style.PaintStatic(canvas);

        window = CreateWindow(settings, layout, monitors.Primary.WorkArea);
        window.Closed += (_, _) => window.Close();
        window.KeyPressed += OnKeyPressed;
        window.MouseButtonPressed += OnMouseButtonPressed;
        window.Resized += (_, _) => KeepFixedSize();

        presenter = new CanvasPresenter(canvas);
        presenter.UploadAll();
    }

    public static void Run(PortablePaths paths)
    {
        NativeLibraryLoader.Register(paths);

        var monitors = MonitorSet.Enumerate();
        var loaded = SettingsStore.Load(paths.SettingsFile);
        var infoLineCount = InfoBlockText.LineCount(loaded.IsReadOnly);
        var workArea = monitors.Primary.WorkArea;
        var settings = SettingsLimits.Apply(loaded.Settings, workArea.Width, workArea.Height, infoLineCount);
        var layout = new ChromeLayout(settings.WindowWidth, settings.WindowHeight, infoLineCount);

        using var application = new EyeApplication(settings, loaded.IsReadOnly, monitors, layout);
        application.Loop();
    }

    public void Dispose()
    {
        presenter.Dispose();
        window.Dispose();
    }

    static RenderWindow CreateWindow(AppSettings settings, ChromeLayout layout, ScreenRect workArea)
    {
        var window = new RenderWindow(new VideoMode((uint)layout.Width, (uint)layout.Height), ChromePainter.WindowTitle, Styles.None);
        window.Position = new Vector2i(
            workArea.Left + FloorHalf(workArea.Width - layout.Width),
            workArea.Top + FloorHalf(workArea.Height - layout.Height));
        window.SetVerticalSyncEnabled(false);
        window.SetFramerateLimit((uint)settings.FrameRateLimit);

        var icon = AppIcon.Load(WindowIconSize);
        window.SetIcon((uint)icon.Size, (uint)icon.Size, icon.Rgba);

        if (settings.AlwaysOnTop)
        {
            WindowZOrder.MakeTopmost(window.SystemHandle);
        }

        return window;
    }

    static int FloorHalf(int value) => (int)Math.Floor(value / 2.0);

    void Loop()
    {
        frameTimer.Start();
        while (window.IsOpen)
        {
            window.DispatchEvents();
            if (window.IsOpen)
            {
                Tick();
            }
        }
    }

    void Tick()
    {
        var elapsedSeconds = frameTimer.Elapsed.TotalSeconds;
        frameTimer.Restart();

        var cursor = Mouse.GetPosition();
        var leftHeld = Mouse.IsButtonPressed(Mouse.Button.Left);
        FollowDrag(cursor, leftHeld);

        var windowPosition = window.Position;
        var hovered = layout.ButtonAt(cursor.X - windowPosition.X, cursor.Y - windowPosition.Y);
        if (buttons.IsActive && !leftHeld)
        {
            var activated = buttons.Release(hovered);
            if (activated == ChromeButton.Close)
            {
                window.Close();
                return;
            }

            if (activated == ChromeButton.Help)
            {
                showStyleInfo = !showStyleInfo;
            }
        }

        monitors = monitors.Refresh();

        var gaze = cursor - (windowPosition + eyeCenter);
        var target = style.ClampGaze(new Vector2D(gaze.X, gaze.Y));
        var offset = gazeSmoother.Advance(target, elapsedSeconds);

        var infoLines = showStyleInfo
            ? InfoBlockText.ComposeStyle(EyeStyleCatalog.All[styleIndex], styleIndex + 1, EyeStyleCatalog.All.Count, settingsReadOnly)
            : InfoBlockText.Compose(CaptureSnapshot(cursor, gaze, windowPosition));
        Render(offset, elapsedSeconds, infoLines, buttons.ShownPressed(hovered));
    }

    void SwitchToNextStyle()
    {
        styleIndex = (styleIndex + 1) % EyeStyleCatalog.All.Count;
        style = EyeStyleCatalog.All[styleIndex].Create(layout.EyeViewport);
        gazeSmoother.Reset(style.ClampGaze(gazeSmoother.Offset));
        presenter.Upload(style.PaintStatic(canvas));
    }

    void FollowDrag(Vector2i cursor, bool leftHeld)
    {
        if (!dragger.IsDragging)
        {
            return;
        }

        if (leftHeld)
        {
            window.Position = dragger.Follow(cursor);
        }
        else
        {
            dragger.End();
        }
    }

    TrackingSnapshot CaptureSnapshot(Vector2i cursor, Vector2i gaze, Vector2i windowPosition)
    {
        var cursorMonitorIndex = monitors.IndexNearest(cursor.X, cursor.Y);
        var windowMonitorIndex = monitors.IndexNearest(
            windowPosition.X + layout.Width / 2,
            windowPosition.Y + layout.Height / 2);

        return new TrackingSnapshot(
            cursor.X,
            cursor.Y,
            cursorMonitorIndex + 1,
            monitors.Count,
            monitors[cursorMonitorIndex].Bounds,
            gaze.X,
            gaze.Y,
            windowPosition.X,
            windowPosition.Y,
            windowMonitorIndex + 1,
            settingsReadOnly);
    }

    void Render(Vector2D gazeOffset, double elapsedSeconds, IReadOnlyList<string> infoLines, ChromeButton pressed)
    {
        presenter.Upload(style.PaintFrame(canvas, gazeOffset, elapsedSeconds));
        presenter.Upload(chrome.PaintInfoBlock(canvas, infoLines));
        presenter.Upload(chrome.PaintCloseButton(canvas, pressed == ChromeButton.Close));
        presenter.Upload(chrome.PaintButtonRow(canvas, pressed));

        window.Clear(Color.Black);
        presenter.Draw(window);
        window.Display();
    }

    void KeepFixedSize()
    {
        var size = window.Size;
        if (size.X != layout.Width || size.Y != layout.Height)
        {
            window.Size = new Vector2u((uint)layout.Width, (uint)layout.Height);
        }
    }

    void OnKeyPressed(object? sender, KeyEventArgs args)
    {
        if (args.Code == Keyboard.Key.F4 && args.Alt)
        {
            window.Close();
        }
    }

    void OnMouseButtonPressed(object? sender, MouseButtonEventArgs args)
    {
        if (args.Button != Mouse.Button.Left)
        {
            return;
        }

        var button = layout.ButtonAt(args.X, args.Y);
        if (button != ChromeButton.None)
        {
            buttons.Press(button);
            return;
        }

        if (layout.EyePanel.Contains(args.X, args.Y))
        {
            SwitchToNextStyle();
            return;
        }

        if (layout.IsDragArea(args.X, args.Y))
        {
            dragger.Begin(new Vector2i(args.X, args.Y));
        }
    }
}
