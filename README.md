# SecondClock

A precise WPF desktop clock overlay with audio and visual countdown cues.

## Features

- **Precise Digital Clock**: Displays current time with accurate seconds
- **Always-On-Top Overlay**: Stays visible above other windows
- **Time Zone Support**: Select any system time zone
- **Target Time Cues**: Visual and audio alerts as you approach a target time
  - **Every Minute Mode**: Trigger cue at a specific second each minute
  - **Absolute Time Mode**: Trigger cue at a specific time of day
- **Countdown Audio**: Pitch-shifting sound cues that increase in pitch as target approaches
- **Customizable Appearance**:
  - Adjustable transparency (0.3 - 1.0)
  - Borderless window option
  - Color-coded states: Green (normal), Orange (approaching), Red (on target)
- **Audio Controls**:
  - Master volume slider
  - Mute toggle
- **Draggable Window**: Click and drag to reposition

## Usage

### Basic Operation

1. Launch the application
2. The clock overlay appears showing the current time
3. Right-click the window to access:
   - **Settings**: Configure all options
   - **Exit**: Close the application

### Configuration

Open Settings (right-click → Settings) to configure:

#### Time Zone
- Select your preferred time zone from the dropdown

#### Target Configuration
Choose one of three modes:

1. **None**: No countdown or cues (just a clock)
2. **Every Minute**: 
   - Set target second (0-59)
   - Audio/visual cues trigger at that second each minute
3. **Absolute Time**:
   - Set specific time (HH:MM:SS)
   - Audio/visual cues trigger at that time
   - Option to repeat daily or fire once

**Lead Seconds**: Number of seconds before target to start countdown (default: 5)

#### Audio Settings
- **Mute Audio**: Disable all sounds
- **Master Volume**: Adjust volume (0.0 - 1.0)

#### Overlay Settings
- **Always On Top**: Keep window above others
- **Borderless Window**: Remove window frame
- **Window Opacity**: Adjust transparency (minimum 0.3 for visibility)

### Visual States

The clock text color indicates the current state:
- **Light Green**: Normal (no target active)
- **Orange**: Approaching target (within lead seconds)
- **Red**: On target (exact second)

### Audio Behavior

When within the lead time window:
- A "ding" sound plays each second
- Pitch increases progressively as you approach the target
- At target (delta=0): highest pitch (1.5x)
- At maximum distance (delta=LeadSeconds): normal pitch (1.0x)

## Technical Details

### Architecture
- **SecondClock.Core**: Core models and services
- **SecondClock.Audio**: Audio playback with pitch shifting (NAudio)
- **SecondClock.Wpf**: WPF user interface (MVVM pattern)

### Technologies
- .NET 10.0
- WPF (Windows Presentation Foundation)
- NAudio for audio playback
- JSON for settings persistence

### Settings Storage
Settings are saved to: `%AppData%\SecondClock\settings.json`

### Sound Asset
The included `sound.wav` is a custom-generated "ding" sound (44.1 kHz, 16-bit mono), licensed under the same terms as this project.

## Building from Source

### Requirements
- .NET 10.0 SDK
- Visual Studio 2022 Community or later (with .NET desktop workload)

### Build Steps

#### Command Line
```bash
cd SecondClock
dotnet build
dotnet run --project SecondClock.Wpf
```

#### Visual Studio
1. Open `SecondClock.sln`
2. Build → Build Solution (or press F6)
3. Debug → Start Debugging (or press F5)

## License

MIT License (or Apache-2.0) - See project files for details.

## Development

### Project Structure
```
SecondClock/
├── SecondClock.Core/        # Core logic and models
│   ├── Models/              # Data models
│   └── Services/            # Business logic
├── SecondClock.Audio/       # Audio engine
│   └── AudioEngine.cs       # NAudio wrapper
├── SecondClock.Wpf/         # WPF UI
│   ├── ViewModels/          # MVVM ViewModels
│   ├── Views/               # XAML windows
│   └── Converters/          # Value converters
└── sound.wav                # Audio cue sound
```

## Troubleshooting

### Clock not updating
- Ensure the application is running
- Check if window is minimized

### Audio not playing
- Check "Mute Audio" setting
- Verify Master Volume is above 0
- Ensure sound device is connected

### Window disappeared
- The minimum opacity is 0.3 - adjust in settings
- Check if always-on-top is enabled
- Restart application to reset position

### Settings not saving
- Ensure write permissions to `%AppData%` folder
- Check disk space availability

## Future Enhancements (Roadmap)

- Position locking
- Global hotkeys
- Multiple target profiles
- System tray icon
- Custom sound selection
