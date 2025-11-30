namespace SecondClock.Core.Models;

public class TargetConfig
{
    public TargetMode Mode { get; set; } = TargetMode.None;
    public int TargetSecondInMinute { get; set; } = 0;
    public TimeSpan TargetTimeOfDay { get; set; } = TimeSpan.Zero;
    public int LeadSeconds { get; set; } = 5;
    public bool RepeatAbsolute { get; set; } = false;
}
