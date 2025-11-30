namespace SecondClock.Core.Services;

public class TimeService
{
    private TimeZoneInfo _currentTimeZone = TimeZoneInfo.Local;

    public DateTimeOffset GetNow()
    {
        var utcNow = DateTimeOffset.UtcNow;
        return TimeZoneInfo.ConvertTime(utcNow, _currentTimeZone);
    }

    public void SetTimeZone(string timeZoneId)
    {
        try
        {
            _currentTimeZone = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
        }
        catch
        {
            _currentTimeZone = TimeZoneInfo.Local;
        }
    }

    public string GetTimeZoneId()
    {
        return _currentTimeZone.Id;
    }
}
