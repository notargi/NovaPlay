using System.Text.Json;
using NovaPlay.Models;

namespace NovaPlay.Services;

public static class SettingsService
{
    private static readonly JsonSerializerOptions JsonOpts = new()
    {
        WriteIndented = true
    };

    public static string SettingsDirectory =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "NovaPlay");

    public static string SettingsFilePath =>
        Path.Combine(SettingsDirectory, "settings.json");

    public static AppSettings Load()
    {
        try
        {
            if (File.Exists(SettingsFilePath))
            {
                string json = File.ReadAllText(SettingsFilePath);
                var loaded = JsonSerializer.Deserialize<AppSettings>(json);
                if (loaded != null)
                {
                    if (loaded.MaxSearchResults is not (10 or 15 or 25))
                        loaded.MaxSearchResults = 15;
                    return loaded;
                }
            }
        }
        catch (Exception ex)
        {
            LogService.LogError("Lettura impostazioni", ex);
        }

        return new AppSettings();
    }

    public static void Save(AppSettings settings)
    {
        try
        {
            Directory.CreateDirectory(SettingsDirectory);
            string json = JsonSerializer.Serialize(settings, JsonOpts);
            File.WriteAllText(SettingsFilePath, json);
        }
        catch (Exception ex)
        {
            LogService.LogError("Salvataggio impostazioni", ex);
        }
    }
}
