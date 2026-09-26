using pixelXPEye.Rendering;

namespace pixelXPEye.Eye.Styles;

public sealed record EyeStyleEntry(string Name, IReadOnlyList<string> Description, Func<PixelRect, IEyeStyle> Create);

public static class EyeStyleCatalog
{
    public static IReadOnlyList<EyeStyleEntry> All { get; } =
    [
        new("Classic", ["Ordered Bayer 4x4 dither.", "The original pixelXPEye look."], viewport => new ClassicStyle(viewport)),
        new("Line screen", ["Horizontal lines, thick where dark.", "Old newsprint or a TV screen."], viewport => new LineScreenStyle(viewport)),
        new("Woodcut", ["Bold strokes follow the eyelids,", "radial cuts run across the iris."], viewport => new WoodcutStyle(viewport)),
        new("Anime", ["Tall glossy iris, thick liner,", "a winged tip and flicked lashes."], viewport => new AnimeStyle(viewport)),
        new("Terrified", ["Wide-open lids, a tiny iris,", "bloodshot veins from the corners."], viewport => new TerrifiedStyle(viewport)),
        new("3D eyeball", ["A lit sphere with an optic nerve.", "The iris rolls over its surface.", "Floyd-Steinberg dither."], viewport => new EyeballStyle(viewport)),
        new("Many eyes", ["A crowd of eyes in the dark,", "all staring at your cursor."], viewport => new ManyEyesStyle(viewport)),
        new("Night eyeshine", ["A face lost in the dark,", "only the pupil glows back."], viewport => new NightStyle(viewport)),
        new("Glitch", ["Classic eye with a failing signal:", "rows shift, smear and invert."], viewport => new GlitchStyle(viewport)),
        new("ASCII art", ["Brightness drawn with characters", "from ' ' up to '@'."], viewport => new AsciiStyle(viewport)),
        new("LED matrix", ["Round LEDs on a black panel,", "each one either on or off."], viewport => new LedMatrixStyle(viewport)),
        new("Pixel art", ["Chunky pixels in three tones:", "black, checker and white."], viewport => new PixelArtStyle(viewport)),
        new("Tiny icon", ["About 32 blocks across", "with a 2x2 dither."], viewport => new TinyIconStyle(viewport)),
    ];
}
