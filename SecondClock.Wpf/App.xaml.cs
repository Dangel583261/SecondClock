using System.Windows;
using SecondClock.Core.Services;
using SecondClock.Audio;
using SecondClock.Wpf.ViewModels;

namespace SecondClock.Wpf;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var settingsService = new SettingsService();
        var timeService = new TimeService();
        var cueEngine = new CueEngine();
        var audioEngine = new AudioEngine();

        var mainViewModel = new MainViewModel(timeService, cueEngine, audioEngine, settingsService);
        var mainWindow = new MainWindow(mainViewModel);
        mainWindow.Show();
    }
}

