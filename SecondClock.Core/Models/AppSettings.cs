namespace SecondClock.Core.Models;

public class AppSettings
{
    public TargetConfig TargetConfig { get; set; } = new();
    public AudioSettings AudioSettings { get; set; } = new();
    public OverlaySettings OverlaySettings { get; set; } = new();
}
