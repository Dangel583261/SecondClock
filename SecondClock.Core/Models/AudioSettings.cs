namespace SecondClock.Core.Models;

public class AudioSettings
{
    private double _masterVolume = 0.8;

    public bool IsMuted { get; set; } = false;

    public double MasterVolume
    {
        get => _masterVolume;
        set => _masterVolume = Math.Clamp(value, 0.0, 1.0);
    }
}
