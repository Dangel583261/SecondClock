using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using SecondClock.Wpf.ViewModels;

namespace SecondClock.Wpf;

public partial class MainWindow : Window
{
    private readonly DispatcherTimer _timer;
    private readonly MainViewModel _viewModel;

    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        
        _viewModel = viewModel;
        DataContext = _viewModel;

        _viewModel.SettingsChanged += OnSettingsChanged;

        _timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(50)
        };
        _timer.Tick += Timer_Tick;
        _timer.Start();
    }

    private void OnSettingsChanged()
    {
        Opacity = _viewModel.Settings.OverlaySettings.OverlayOpacity;
        Topmost = _viewModel.Settings.OverlaySettings.IsAlwaysOnTop;
    }

    private void Timer_Tick(object? sender, EventArgs e)
    {
        _viewModel.Update();
    }

    private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ClickCount == 1)
        {
            DragMove();
        }
    }
}