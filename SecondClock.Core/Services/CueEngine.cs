using SecondClock.Core.Models;

namespace SecondClock.Core.Services;

public class CueEngine
{
    private VisualState _currentVisualState = VisualState.Normal;
    private bool _absoluteTimeFired = false;

    public TargetConfig TargetConfig { get; set; } = new();

    public event Action<VisualState, int>? VisualStateChanged;
    public event Action<int>? CueTick;

    public void Update(DateTimeOffset now)
    {
        if (TargetConfig.Mode == TargetMode.None)
        {
            SetVisualState(VisualState.Normal, 0);
            return;
        }

        int delta = CalculateDelta(now);

        if (TargetConfig.Mode == TargetMode.AbsoluteTime && !TargetConfig.RepeatAbsolute && _absoluteTimeFired)
        {
            SetVisualState(VisualState.Normal, delta);
            return;
        }

        VisualState newState;
        if (delta == 0)
        {
            newState = VisualState.OnTarget;
            if (TargetConfig.Mode == TargetMode.AbsoluteTime && !TargetConfig.RepeatAbsolute)
            {
                _absoluteTimeFired = true;
            }
            CueTick?.Invoke(delta);
        }
        else if (delta > 0 && delta <= TargetConfig.LeadSeconds)
        {
            newState = VisualState.Approaching;
            CueTick?.Invoke(delta);
        }
        else
        {
            newState = VisualState.Normal;
        }

        SetVisualState(newState, delta);
    }

    private int CalculateDelta(DateTimeOffset now)
    {
        if (TargetConfig.Mode == TargetMode.EveryMinute)
        {
            int currentSec = now.Second;
            int targetSec = TargetConfig.TargetSecondInMinute;
            int delta = (targetSec - currentSec + 60) % 60;
            return delta;
        }
        else if (TargetConfig.Mode == TargetMode.AbsoluteTime)
        {
            int nowSeconds = (int)now.TimeOfDay.TotalSeconds;
            int targetSeconds = (int)TargetConfig.TargetTimeOfDay.TotalSeconds;
            int delta = targetSeconds - nowSeconds;

            if (TargetConfig.RepeatAbsolute && delta < 0)
            {
                delta += 86400;
            }

            return delta;
        }

        return int.MaxValue;
    }

    private void SetVisualState(VisualState newState, int delta)
    {
        if (_currentVisualState != newState)
        {
            _currentVisualState = newState;
            VisualStateChanged?.Invoke(newState, delta);
        }
    }

    public void ResetAbsoluteTimeFired()
    {
        _absoluteTimeFired = false;
    }
}
