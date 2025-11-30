using System.Windows.Input;
using SecondClock.Core.Models;
using SecondClock.Core.Services;
using SecondClock.Audio;

namespace SecondClock.Wpf.ViewModels;

public class MainViewModel : ViewModelBase
{
    private readonly TimeService _timeService;
    private readonly CueEngine _cueEngine;
    private readonly AudioEngine _audioEngine;
    private readonly SettingsService _settingsService;
    private string _currentTime = "";
    private VisualState _visualState = VisualState.Normal;
    private int _lastSecond = -1;

    public MainViewModel(TimeService timeService, CueEngine cueEngine, AudioEngine audioEngine, SettingsService settingsService)
    {
        _timeService = timeService;
        _cueEngine = cueEngine;
        _audioEngine = audioEngine;
        _settingsService = settingsService;

        Settings = _settingsService.Load();
        ApplySettings();

        _cueEngine.VisualStateChanged += OnVisualStateChanged;
        _cueEngine.CueTick += OnCueTick;

        OpenSettingsCommand = new RelayCommand(OpenSettings);
        ExitCommand = new RelayCommand(Exit);
    }

    public AppSettings Settings { get; set; }

    public string CurrentTime
    {
        get => _currentTime;
        set => SetProperty(ref _currentTime, value);
    }

    public VisualState VisualState
    {
        get => _visualState;
        set => SetProperty(ref _visualState, value);
    }

    public ICommand OpenSettingsCommand { get; }
    public ICommand ExitCommand { get; }

    public void Update()
    {
        var now = _timeService.GetNow();

        if (now.Second != _lastSecond)
        {
            _lastSecond = now.Second;
            CurrentTime = now.ToString("HH:mm:ss");
            _cueEngine.Update(now);
        }
    }

    public void ApplySettings()
    {
        _timeService.SetTimeZone(Settings.OverlaySettings.TimeZoneId);
        _cueEngine.TargetConfig = Settings.TargetConfig;
        _audioEngine.SetSettings(Settings.AudioSettings);
        
        // Force UI refresh for all Settings properties
        OnPropertyChanged(nameof(Settings));
        SettingsChanged?.Invoke();
    }

    public event Action? SettingsChanged;

    public void SaveSettings()
    {
        _settingsService.Save(Settings);
    }

    private void OnVisualStateChanged(VisualState state, int delta)
    {
        VisualState = state;
    }

    private void OnCueTick(int delta)
    {
        if (delta <= Settings.TargetConfig.LeadSeconds && delta >= 0)
        {
            double ratio = (Settings.TargetConfig.LeadSeconds - delta) / Math.Max(Settings.TargetConfig.LeadSeconds, 1.0);
            double pitchFactor = 1.0 + ratio * 0.5;
            _audioEngine.PlayCue(pitchFactor);
        }
    }

    private void OpenSettings()
    {
        var settingsWindow = new Views.SettingsWindow(this);
        settingsWindow.ShowDialog();
    }

    private void Exit()
    {
        System.Windows.Application.Current.Shutdown();
    }
}
