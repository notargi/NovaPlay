namespace NovaPlay.Models;

public enum FontScaleLevel
{
    Normale = 0,
    Grande = 1,
    MoltoGrande = 2
}

public enum VideoQualityPreference
{
    Standard720p = 720,
    Alta1080p = 1080
}

public enum ColorTheme
{
    BiancoSuNero = 0,
    NeroSuBianco = 1,
    GialloSuNero = 2,
    VerdeSuNero = 3
}

public sealed class ThemePalette
{
    public Color WindowBg { get; init; }
    public Color SurfaceBg { get; init; }
    public Color SurfaceAltBg { get; init; }
    public Color TextPrimary { get; init; }
    public Color TextAccent { get; init; }

    public Color InputBg { get; init; }
    public Color InputText { get; init; }
    public Color InputBorder { get; init; }
    public Color InputFocusBorder { get; init; }

    public Color ButtonBg { get; init; }
    public Color ButtonHoverBg { get; init; }
    public Color ButtonPressedBg { get; init; }
    public Color ButtonBorder { get; init; }
    public Color ButtonText { get; init; }

    public Color ButtonFocusBg { get; init; }
    public Color ButtonFocusBorder { get; init; }
    public Color ButtonFocusText { get; init; }

    public Color ButtonDisabledBg { get; init; }
    public Color ButtonDisabledBorder { get; init; }
    public Color ButtonDisabledText { get; init; }

    public Color ListSelectedFocusBg { get; init; }
    public Color ListSelectedFocusText { get; init; }
    public Color ListSelectedFocusBorder { get; init; }
    public Color ListSelectedUnfocusedBg { get; init; }
    public Color ListSelectedUnfocusedText { get; init; }
    public Color ListSeparator { get; init; }

    public Color StatusBg { get; init; }
    public Color StatusText { get; init; }

    public Color MenuBg { get; init; }
    public Color MenuText { get; init; }
    public Color MenuSelectedBg { get; init; }
    public Color MenuSelectedText { get; init; }
    public Color MenuFocusBorder { get; init; }
    public Color MenuBorder { get; init; }

    public Color HeaderTopBg { get; init; }
    public Color HeaderBottomBg { get; init; }
    public Color HeaderText { get; init; }
    public Color HeaderSubText { get; init; }
    public Color HeaderSeparator { get; init; }
    public bool IsLightTheme { get; init; }

    public static ThemePalette FromTheme(ColorTheme theme) => theme switch
    {
        ColorTheme.NeroSuBianco => new ThemePalette
        {
            WindowBg = Color.FromArgb(250, 250, 250),
            SurfaceBg = Color.White,
            SurfaceAltBg = Color.FromArgb(238, 240, 244),
            TextPrimary = Color.Black,
            TextAccent = Color.FromArgb(0, 56, 150),

            InputBg = Color.White,
            InputText = Color.Black,
            InputBorder = Color.FromArgb(30, 30, 30),
            InputFocusBorder = Color.FromArgb(0, 68, 204),

            ButtonBg = Color.FromArgb(242, 244, 247),
            ButtonHoverBg = Color.FromArgb(222, 232, 246),
            ButtonPressedBg = Color.FromArgb(198, 214, 238),
            ButtonBorder = Color.FromArgb(25, 25, 25),
            ButtonText = Color.Black,

            ButtonFocusBg = Color.FromArgb(255, 235, 110),
            ButtonFocusBorder = Color.FromArgb(0, 52, 180),
            ButtonFocusText = Color.Black,

            ButtonDisabledBg = Color.FromArgb(232, 232, 232),
            ButtonDisabledBorder = Color.FromArgb(155, 155, 155),
            ButtonDisabledText = Color.FromArgb(110, 110, 110),

            ListSelectedFocusBg = Color.FromArgb(0, 62, 165),
            ListSelectedFocusText = Color.White,
            ListSelectedFocusBorder = Color.FromArgb(255, 130, 0),
            ListSelectedUnfocusedBg = Color.FromArgb(204, 222, 248),
            ListSelectedUnfocusedText = Color.Black,
            ListSeparator = Color.FromArgb(205, 208, 214),

            StatusBg = Color.FromArgb(232, 235, 240),
            StatusText = Color.Black,

            MenuBg = Color.FromArgb(238, 240, 244),
            MenuText = Color.Black,
            MenuSelectedBg = Color.FromArgb(0, 62, 165),
            MenuSelectedText = Color.White,
            MenuFocusBorder = Color.FromArgb(255, 130, 0),
            MenuBorder = Color.FromArgb(40, 40, 40),

            HeaderTopBg = Color.FromArgb(236, 239, 244),
            HeaderBottomBg = Color.FromArgb(220, 224, 232),
            HeaderText = Color.FromArgb(18, 24, 54),
            HeaderSubText = Color.FromArgb(40, 45, 65),
            HeaderSeparator = Color.FromArgb(150, 155, 168),
            IsLightTheme = true
        },

        ColorTheme.GialloSuNero => new ThemePalette
        {
            WindowBg = Color.Black,
            SurfaceBg = Color.Black,
            SurfaceAltBg = Color.FromArgb(18, 18, 0),
            TextPrimary = Color.FromArgb(255, 245, 0),
            TextAccent = Color.FromArgb(255, 245, 0),

            InputBg = Color.FromArgb(10, 10, 0),
            InputText = Color.FromArgb(255, 245, 0),
            InputBorder = Color.FromArgb(255, 245, 0),
            InputFocusBorder = Color.White,

            ButtonBg = Color.Black,
            ButtonHoverBg = Color.FromArgb(36, 36, 0),
            ButtonPressedBg = Color.FromArgb(58, 58, 0),
            ButtonBorder = Color.FromArgb(255, 245, 0),
            ButtonText = Color.FromArgb(255, 245, 0),

            ButtonFocusBg = Color.FromArgb(255, 245, 0),
            ButtonFocusBorder = Color.White,
            ButtonFocusText = Color.Black,

            ButtonDisabledBg = Color.FromArgb(10, 10, 0),
            ButtonDisabledBorder = Color.FromArgb(105, 105, 0),
            ButtonDisabledText = Color.FromArgb(120, 120, 0),

            ListSelectedFocusBg = Color.FromArgb(255, 245, 0),
            ListSelectedFocusText = Color.Black,
            ListSelectedFocusBorder = Color.White,
            ListSelectedUnfocusedBg = Color.FromArgb(54, 54, 0),
            ListSelectedUnfocusedText = Color.FromArgb(255, 245, 0),
            ListSeparator = Color.FromArgb(70, 70, 0),

            StatusBg = Color.FromArgb(14, 14, 0),
            StatusText = Color.FromArgb(255, 245, 0),

            MenuBg = Color.Black,
            MenuText = Color.FromArgb(255, 245, 0),
            MenuSelectedBg = Color.FromArgb(255, 245, 0),
            MenuSelectedText = Color.Black,
            MenuFocusBorder = Color.White,
            MenuBorder = Color.FromArgb(255, 245, 0),

            HeaderTopBg = Color.FromArgb(18, 18, 0),
            HeaderBottomBg = Color.Black,
            HeaderText = Color.FromArgb(255, 245, 0),
            HeaderSubText = Color.FromArgb(255, 235, 90),
            HeaderSeparator = Color.FromArgb(140, 140, 0),
            IsLightTheme = false
        },

        ColorTheme.VerdeSuNero => new ThemePalette
        {
            WindowBg = Color.Black,
            SurfaceBg = Color.Black,
            SurfaceAltBg = Color.FromArgb(0, 20, 6),
            TextPrimary = Color.FromArgb(64, 255, 64),
            TextAccent = Color.FromArgb(64, 255, 64),

            InputBg = Color.FromArgb(0, 14, 4),
            InputText = Color.FromArgb(64, 255, 64),
            InputBorder = Color.FromArgb(64, 255, 64),
            InputFocusBorder = Color.White,

            ButtonBg = Color.Black,
            ButtonHoverBg = Color.FromArgb(0, 38, 10),
            ButtonPressedBg = Color.FromArgb(0, 58, 16),
            ButtonBorder = Color.FromArgb(64, 255, 64),
            ButtonText = Color.FromArgb(64, 255, 64),

            ButtonFocusBg = Color.FromArgb(64, 255, 64),
            ButtonFocusBorder = Color.White,
            ButtonFocusText = Color.Black,

            ButtonDisabledBg = Color.FromArgb(4, 12, 4),
            ButtonDisabledBorder = Color.FromArgb(28, 102, 34),
            ButtonDisabledText = Color.FromArgb(40, 122, 46),

            ListSelectedFocusBg = Color.FromArgb(64, 255, 64),
            ListSelectedFocusText = Color.Black,
            ListSelectedFocusBorder = Color.White,
            ListSelectedUnfocusedBg = Color.FromArgb(0, 56, 18),
            ListSelectedUnfocusedText = Color.FromArgb(64, 255, 64),
            ListSeparator = Color.FromArgb(14, 72, 22),

            StatusBg = Color.FromArgb(0, 18, 5),
            StatusText = Color.FromArgb(64, 255, 64),

            MenuBg = Color.Black,
            MenuText = Color.FromArgb(64, 255, 64),
            MenuSelectedBg = Color.FromArgb(64, 255, 64),
            MenuSelectedText = Color.Black,
            MenuFocusBorder = Color.White,
            MenuBorder = Color.FromArgb(64, 255, 64),

            HeaderTopBg = Color.FromArgb(0, 22, 6),
            HeaderBottomBg = Color.Black,
            HeaderText = Color.FromArgb(64, 255, 64),
            HeaderSubText = Color.FromArgb(130, 255, 130),
            HeaderSeparator = Color.FromArgb(30, 140, 45),
            IsLightTheme = false
        },

        _ => new ThemePalette
        {
            WindowBg = Color.FromArgb(24, 24, 24),
            SurfaceBg = Color.FromArgb(18, 18, 18),
            SurfaceAltBg = Color.FromArgb(27, 27, 27),
            TextPrimary = Color.White,
            TextAccent = Color.FromArgb(255, 215, 0),

            InputBg = Color.White,
            InputText = Color.Black,
            InputBorder = Color.White,
            InputFocusBorder = Color.FromArgb(255, 215, 0),

            ButtonBg = Color.FromArgb(22, 22, 22),
            ButtonHoverBg = Color.FromArgb(44, 44, 44),
            ButtonPressedBg = Color.FromArgb(62, 62, 62),
            ButtonBorder = Color.FromArgb(235, 235, 235),
            ButtonText = Color.White,

            ButtonFocusBg = Color.FromArgb(20, 52, 86),
            ButtonFocusBorder = Color.FromArgb(255, 215, 0),
            ButtonFocusText = Color.White,

            ButtonDisabledBg = Color.FromArgb(26, 26, 26),
            ButtonDisabledBorder = Color.FromArgb(145, 145, 145),
            ButtonDisabledText = Color.FromArgb(120, 120, 120),

            ListSelectedFocusBg = Color.FromArgb(0, 84, 158),
            ListSelectedFocusText = Color.White,
            ListSelectedFocusBorder = Color.FromArgb(255, 215, 0),
            ListSelectedUnfocusedBg = Color.FromArgb(42, 66, 92),
            ListSelectedUnfocusedText = Color.White,
            ListSeparator = Color.FromArgb(45, 45, 45),

            StatusBg = Color.FromArgb(30, 30, 30),
            StatusText = Color.FromArgb(240, 240, 240),

            MenuBg = Color.FromArgb(34, 34, 34),
            MenuText = Color.White,
            MenuSelectedBg = Color.FromArgb(20, 62, 108),
            MenuSelectedText = Color.White,
            MenuFocusBorder = Color.FromArgb(255, 215, 0),
            MenuBorder = Color.FromArgb(200, 200, 200),

            HeaderTopBg = Color.FromArgb(88, 88, 88),
            HeaderBottomBg = Color.FromArgb(72, 72, 72),
            HeaderText = Color.White,
            HeaderSubText = Color.FromArgb(225, 225, 225),
            HeaderSeparator = Color.FromArgb(145, 145, 145),
            IsLightTheme = false
        }
    };
}

public sealed class AppSettings
{
    public bool AutoUpdateEnabled { get; set; } = true;
    public FontScaleLevel FontScale { get; set; } = FontScaleLevel.Normale;
    public ColorTheme Theme { get; set; } = ColorTheme.BiancoSuNero;
    public VideoQualityPreference VideoQuality { get; set; } = VideoQualityPreference.Alta1080p;
    public int MaxSearchResults { get; set; } = 15;
    public bool SoundEffectsEnabled { get; set; } = true;

    public AppSettings Clone() => new()
    {
        AutoUpdateEnabled = AutoUpdateEnabled,
        FontScale = FontScale,
        Theme = Theme,
        VideoQuality = VideoQuality,
        MaxSearchResults = MaxSearchResults,
        SoundEffectsEnabled = SoundEffectsEnabled
    };

    public float GetScaleFactor() => FontScale switch
    {
        FontScaleLevel.Grande => 1.20f,
        FontScaleLevel.MoltoGrande => 1.42f,
        _ => 1.0f
    };

    public ThemePalette GetPalette() => ThemePalette.FromTheme(Theme);

    public static string GetFontScaleLabel(FontScaleLevel level) => level switch
    {
        FontScaleLevel.Grande => "Grande",
        FontScaleLevel.MoltoGrande => "Molto grande",
        _ => "Normale"
    };

    public static string GetThemeLabel(ColorTheme theme) => theme switch
    {
        ColorTheme.NeroSuBianco => "Nero su Bianco",
        ColorTheme.GialloSuNero => "Giallo su Nero",
        ColorTheme.VerdeSuNero => "Verde su Nero",
        _ => "Bianco su Nero (Predefinito)"
    };

    public static string GetVideoQualityLabel(VideoQualityPreference quality) => quality switch
    {
        VideoQualityPreference.Standard720p => "Standard (720p - più veloce)",
        _ => "Alta (1080p HD)"
    };
}
