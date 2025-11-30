namespace SecondClock.Core.Models;

public class OverlaySettings
{
    private double _overlayOpacity = 0.8;

    public double OverlayOpacity
    {
        get => _overlayOpacity;
        set => _overlayOpacity = Math.Clamp(value, 0.3, 1.0);
    }

    public bool IsAlwaysOnTop { get; set; } = true;
    public bool UseBorderlessWindow { get; set; } = true;
    public string TimeZoneId { get; set; } = TimeZoneInfo.Local.Id;
}
