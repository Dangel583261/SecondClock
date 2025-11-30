using System.Windows;
using SecondClock.Core.Models;
using SecondClock.Wpf.ViewModels;

namespace SecondClock.Wpf.Views;

public partial class SettingsWindow : Window
{
    private readonly SettingsViewModel _viewModel;

    public SettingsWindow(MainViewModel mainViewModel)
    {
        InitializeComponent();
        
        _viewModel = new SettingsViewModel(mainViewModel);
        _viewModel.CloseRequested += () => Close();
        DataContext = _viewModel;

        Loaded += SettingsWindow_Loaded;
        TargetModeCombo.SelectionChanged += TargetModeCombo_SelectionChanged;
    }

    private void SettingsWindow_Loaded(object sender, RoutedEventArgs e)
    {
        UpdateTimeFields();
        UpdateVisibility();
    }

    private void TargetModeCombo_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        UpdateVisibility();
    }

    private void UpdateVisibility()
    {
        var mode = _viewModel.WorkingSettings.TargetConfig.Mode;
        EveryMinutePanel.Visibility = mode == TargetMode.EveryMinute ? Visibility.Visible : Visibility.Collapsed;
        AbsoluteTimePanel.Visibility = mode == TargetMode.AbsoluteTime ? Visibility.Visible : Visibility.Collapsed;
    }

    private void UpdateTimeFields()
    {
        var timeOfDay = _viewModel.WorkingSettings.TargetConfig.TargetTimeOfDay;
        HoursTextBox.Text = timeOfDay.Hours.ToString();
        MinutesTextBox.Text = timeOfDay.Minutes.ToString();
        SecondsTextBox.Text = timeOfDay.Seconds.ToString();

        HoursTextBox.LostFocus += TimeTextBox_LostFocus;
        MinutesTextBox.LostFocus += TimeTextBox_LostFocus;
        SecondsTextBox.LostFocus += TimeTextBox_LostFocus;
    }

    private void TimeTextBox_LostFocus(object sender, RoutedEventArgs e)
    {
        if (int.TryParse(HoursTextBox.Text, out int hours) &&
            int.TryParse(MinutesTextBox.Text, out int minutes) &&
            int.TryParse(SecondsTextBox.Text, out int seconds))
        {
            hours = Math.Clamp(hours, 0, 23);
            minutes = Math.Clamp(minutes, 0, 59);
            seconds = Math.Clamp(seconds, 0, 59);

            _viewModel.WorkingSettings.TargetConfig.TargetTimeOfDay = new TimeSpan(hours, minutes, seconds);
            
            HoursTextBox.Text = hours.ToString();
            MinutesTextBox.Text = minutes.ToString();
            SecondsTextBox.Text = seconds.ToString();
        }
    }
}
