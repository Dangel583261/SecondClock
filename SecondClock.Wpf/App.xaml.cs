using System;
using System;
using System.Drawing;
using System.Windows;
using WinForms = System.Windows.Forms;
using SecondClock.Core.Services;
using SecondClock.Audio;
using SecondClock.Wpf.ViewModels;

namespace SecondClock.Wpf;

public partial class App : Application
{
    private WinForms.NotifyIcon? _notifyIcon;
    private MainWindow? _mainWindow;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var settingsService = new SettingsService();
        var timeService = new TimeService();
        var cueEngine = new CueEngine();
        var audioEngine = new AudioEngine();

        var mainViewModel = new MainViewModel(timeService, cueEngine, audioEngine, settingsService);
        _mainWindow = new MainWindow(mainViewModel);

        InitializeTrayIcon();

        _mainWindow.Show();
    }

    private void InitializeTrayIcon()
    {
        _notifyIcon = new WinForms.NotifyIcon();
        _notifyIcon.Icon = LoadClockIcon();
        _notifyIcon.Text = "SecondClock";
        _notifyIcon.Visible = true;

        var menu = new WinForms.ContextMenuStrip();


        var showItem = new WinForms.ToolStripMenuItem("Show");
        showItem.Click += (s, e) => Dispatcher.Invoke(() =>
        {
            if (_mainWindow != null)
            {
                _mainWindow.Show();
                _mainWindow.WindowState = WindowState.Normal;
                _mainWindow.Activate();
            }
        });
        menu.Items.Add(showItem);

        var hideItem = new WinForms.ToolStripMenuItem("Hide");
        hideItem.Click += (s, e) => Dispatcher.Invoke(() => _mainWindow?.Hide());
        menu.Items.Add(hideItem);

        var settingsItem = new WinForms.ToolStripMenuItem("Settings");
        settingsItem.Click += (s, e) => Dispatcher.Invoke(() =>
        {
            if (_mainWindow?.DataContext is MainViewModel vm && vm.OpenSettingsCommand?.CanExecute(null) == true)
            {
                vm.OpenSettingsCommand.Execute(null);
            }
        });
        menu.Items.Add(settingsItem);

        menu.Items.Add(new WinForms.ToolStripSeparator());

        var exitItem = new WinForms.ToolStripMenuItem("Exit");
        exitItem.Click += (s, e) => Dispatcher.Invoke(() => Shutdown());
        menu.Items.Add(exitItem);

        _notifyIcon.ContextMenuStrip = menu;

        _notifyIcon.DoubleClick += (s, e) => Dispatcher.Invoke(() =>
        {
            if (_mainWindow != null)
            {
                _mainWindow.Show();
                _mainWindow.WindowState = WindowState.Normal;
                _mainWindow.Activate();
            }
        });
    }

    protected override void OnExit(ExitEventArgs e)
    {
        base.OnExit(e);
        if (_notifyIcon != null)
        {
            _notifyIcon.Visible = false;
            _notifyIcon.Dispose();
            _notifyIcon = null;
        }
    }

    private Icon LoadClockIcon()
    {
        try
        {
            // Try multiple locations for the icon file
            var exeDir = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
            var iconPath = System.IO.Path.Combine(exeDir!, "clock_icon.ico");
            
            // Also try the working directory
            var workingDirIcon = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "clock_icon.ico");
            
            if (System.IO.File.Exists(iconPath))
            {
                return new Icon(iconPath);
            }
            else if (System.IO.File.Exists(workingDirIcon))
            {
                return new Icon(workingDirIcon);
            }
            
            // Try loading from embedded resource as last resort
            var assembly = System.Reflection.Assembly.GetExecutingAssembly();
            var resourceName = "SecondClock.Wpf.clock_icon.ico";
            using var stream = assembly.GetManifestResourceStream(resourceName);
            if (stream != null)
            {
                return new Icon(stream);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Failed to load clock icon: {ex.Message}");
        }
        
        // Fallback to system icon if file not found
        return SystemIcons.Application;
    }
}

