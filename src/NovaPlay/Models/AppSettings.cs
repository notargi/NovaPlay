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

public sealed class AppSettings
{
    public bool AutoUpdateEnabled { get; set; } = true;
    public FontScaleLevel FontScale { get; set; } = FontScaleLevel.Normale;
    public VideoQualityPreference VideoQuality { get; set; } = VideoQualityPreference.Alta1080p;
    public int MaxSearchResults { get; set; } = 15;
    public bool SoundEffectsEnabled { get; set; } = true;

    public AppSettings Clone() => new()
    {
        AutoUpdateEnabled = AutoUpdateEnabled,
        FontScale = FontScale,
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

    public static string GetFontScaleLabel(FontScaleLevel level) => level switch
    {
        FontScaleLevel.Grande => "Grande",
        FontScaleLevel.MoltoGrande => "Molto grande",
        _ => "Normale"
    };

    public static string GetVideoQualityLabel(VideoQualityPreference quality) => quality switch
    {
        VideoQualityPreference.Standard720p => "Standard (720p - più veloce)",
        _ => "Alta (1080p HD)"
    };
}
