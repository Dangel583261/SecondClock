using System.Collections.ObjectModel;
using System.Windows.Input;
using SecondClock.Core.Models;

namespace SecondClock.Wpf.ViewModels;

public class SettingsViewModel : ViewModelBase
{
    private readonly MainViewModel _mainViewModel;
    private readonly AppSettings _originalSettings;
    private AppSettings _workingSettings;

    public SettingsViewModel(MainViewModel mainViewModel)
    {
        _mainViewModel = mainViewModel;
        _originalSettings = mainViewModel.Settings;
        _workingSettings = CloneSettings(_originalSettings);

        AvailableTimeZones = new ObservableCollection<TimeZoneSetting>(
            TimeZoneInfo.GetSystemTimeZones().Select(tz => new TimeZoneSetting
            {
                Id = tz.Id,
                DisplayName = tz.DisplayName
            }));

        OkCommand = new RelayCommand(Ok);
        ApplyCommand = new RelayCommand(Apply);
        CancelCommand = new RelayCommand(Cancel);
    }

    public AppSettings WorkingSettings
    {
        get => _workingSettings;
        set => SetProperty(ref _workingSettings, value);
    }

    public ObservableCollection<TimeZoneSetting> AvailableTimeZones { get; }

    public ICommand OkCommand { get; }
    public ICommand ApplyCommand { get; }
    public ICommand CancelCommand { get; }

    public event Action? CloseRequested;

    private void Ok()
    {
        Apply();
        CloseRequested?.Invoke();
    }

    private void Apply()
    {
        ValidateSettings();
        CopySettings(_workingSettings, _originalSettings);
        _mainViewModel.ApplySettings();
        _mainViewModel.SaveSettings();
    }

    private void Cancel()
    {
        CloseRequested?.Invoke();
    }

    private void ValidateSettings()
    {
        _workingSettings.TargetConfig.TargetSecondInMinute = Math.Clamp(_workingSettings.TargetConfig.TargetSecondInMinute, 0, 59);
        _workingSettings.TargetConfig.LeadSeconds = Math.Max(_workingSettings.TargetConfig.LeadSeconds, 0);
        _workingSettings.AudioSettings.MasterVolume = Math.Clamp(_workingSettings.AudioSettings.MasterVolume, 0.0, 1.0);
        _workingSettings.OverlaySettings.OverlayOpacity = Math.Clamp(_workingSettings.OverlaySettings.OverlayOpacity, 0.3, 1.0);
    }

    private AppSettings CloneSettings(AppSettings source)
    {
        return new AppSettings
        {
            TargetConfig = new TargetConfig
            {
                Mode = source.TargetConfig.Mode,
                TargetSecondInMinute = source.TargetConfig.TargetSecondInMinute,
                TargetTimeOfDay = source.TargetConfig.TargetTimeOfDay,
                LeadSeconds = source.TargetConfig.LeadSeconds,
                RepeatAbsolute = source.TargetConfig.RepeatAbsolute
            },
            AudioSettings = new AudioSettings
            {
                IsMuted = source.AudioSettings.IsMuted,
                MasterVolume = source.AudioSettings.MasterVolume
            },
            OverlaySettings = new OverlaySettings
            {
                OverlayOpacity = source.OverlaySettings.OverlayOpacity,
                IsAlwaysOnTop = source.OverlaySettings.IsAlwaysOnTop,
                UseBorderlessWindow = source.OverlaySettings.UseBorderlessWindow,
                TimeZoneId = source.OverlaySettings.TimeZoneId
            }
        };
    }

    private void CopySettings(AppSettings source, AppSettings dest)
    {
        dest.TargetConfig.Mode = source.TargetConfig.Mode;
        dest.TargetConfig.TargetSecondInMinute = source.TargetConfig.TargetSecondInMinute;
        dest.TargetConfig.TargetTimeOfDay = source.TargetConfig.TargetTimeOfDay;
        dest.TargetConfig.LeadSeconds = source.TargetConfig.LeadSeconds;
        dest.TargetConfig.RepeatAbsolute = source.TargetConfig.RepeatAbsolute;
        dest.AudioSettings.IsMuted = source.AudioSettings.IsMuted;
        dest.AudioSettings.MasterVolume = source.AudioSettings.MasterVolume;
        dest.OverlaySettings.OverlayOpacity = source.OverlaySettings.OverlayOpacity;
        dest.OverlaySettings.IsAlwaysOnTop = source.OverlaySettings.IsAlwaysOnTop;
        dest.OverlaySettings.UseBorderlessWindow = source.OverlaySettings.UseBorderlessWindow;
        dest.OverlaySettings.TimeZoneId = source.OverlaySettings.TimeZoneId;
    }
}
