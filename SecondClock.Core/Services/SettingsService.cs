using System.Text.Json;
using SecondClock.Core.Models;

namespace SecondClock.Core.Services;

public class SettingsService
{
    private readonly string _settingsPath;

    public SettingsService()
    {
        var appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        var folderPath = Path.Combine(appDataPath, "SecondClock");
        Directory.CreateDirectory(folderPath);
        _settingsPath = Path.Combine(folderPath, "settings.json");
    }

    public AppSettings Load()
    {
        if (!File.Exists(_settingsPath))
        {
            return CreateDefaultSettings();
        }

        try
        {
            var json = File.ReadAllText(_settingsPath);
            var settings = JsonSerializer.Deserialize<AppSettings>(json);
            return settings ?? CreateDefaultSettings();
        }
        catch
        {
            return CreateDefaultSettings();
        }
    }

    public void Save(AppSettings settings)
    {
        try
        {
            var json = JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_settingsPath, json);
        }
        catch
        {
            // Silently fail if unable to save
        }
    }

    private AppSettings CreateDefaultSettings()
    {
        return new AppSettings
        {
            TargetConfig = new TargetConfig
            {
                Mode = TargetMode.None,
                LeadSeconds = 5,
                TargetSecondInMinute = 0,
                TargetTimeOfDay = TimeSpan.Zero,
                RepeatAbsolute = false
            },
            AudioSettings = new AudioSettings
            {
                IsMuted = false,
                MasterVolume = 0.8
            },
            OverlaySettings = new OverlaySettings
            {
                OverlayOpacity = 0.8,
                IsAlwaysOnTop = true,
                UseBorderlessWindow = true,
                TimeZoneId = TimeZoneInfo.Local.Id
            }
        };
    }
}
