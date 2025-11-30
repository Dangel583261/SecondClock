# SecondClock Implementation Plan

## Overview
Creating a WPF desktop application (.NET 8) that displays a precise clock overlay with optional audio/visual cues at target times.

## Implementation Steps

### Phase 1: Project Structure Setup
1. Create Solution with 3 projects:
   - `SecondClock.Core` (Class Library) - Core logic and models
   - `SecondClock.Audio` (Class Library) - Audio playback
   - `SecondClock.Wpf` (WPF Application) - UI layer

2. Configure project references:
   - `SecondClock.Audio` → references `SecondClock.Core`
   - `SecondClock.Wpf` → references both `Core` and `Audio`

3. Add NuGet packages:
   - `NAudio` to `SecondClock.Audio` project
   - `System.Text.Json` to `SecondClock.Core` (for settings persistence)

### Phase 2: Core Models (SecondClock.Core)
Create the following model classes in `Models` folder:

1. **TimeZoneSetting.cs**
   - Properties: Id (string), DisplayName (string)

2. **TargetMode.cs** (enum)
   - Values: None, EveryMinute, AbsoluteTime

3. **TargetConfig.cs**
   - Properties: Mode, TargetSecondInMinute, TargetTimeOfDay, LeadSeconds, RepeatAbsolute

4. **AudioSettings.cs**
   - Properties: IsMuted, MasterVolume (clamped 0-1)

5. **OverlaySettings.cs**
   - Properties: OverlayOpacity (0.3-1.0), IsAlwaysOnTop, UseBorderlessWindow, TimeZoneId

6. **AppSettings.cs**
   - Properties: TargetConfig, AudioSettings, OverlaySettings

7. **VisualState.cs** (enum)
   - Values: Normal, Approaching, OnTarget

### Phase 3: Core Services (SecondClock.Core)
Create the following service classes in `Services` folder:

1. **TimeService.cs**
   - Store TimeZoneInfo, provide GetNow(), SetTimeZone(), GetTimeZone()
   - Convert UTC to selected timezone

2. **CueEngine.cs**
   - Update(DateTimeOffset now) method
   - Calculate delta based on TargetMode
   - Expose events: VisualStateChanged, CueTick
   - Determine Normal/Approaching/OnTarget states

3. **SettingsService.cs**
   - Load/Save AppSettings to JSON
   - Path: %AppData%\SecondClock\settings.json
   - Create defaults on first run

### Phase 4: Audio Module (SecondClock.Audio)
1. **AudioEngine.cs**
   - Load sound.wav as embedded resource
   - PlayCue(double pitchFactor, double volumeOverride) method
   - Use NAudio for playback with pitch shifting
   - Apply mute and master volume
   - Keep wave data in memory for reuse

### Phase 5: WPF UI (SecondClock.Wpf)
1. **App.xaml / App.xaml.cs**
   - Initialize services on startup
   - Load settings
   - Set up dependency injection or service locator

2. **MainWindow.xaml / MainWindow.xaml.cs**
   - Large digital clock display
   - Bind to MainViewModel properties
   - DispatcherTimer (50ms interval)
   - Handle Topmost, Opacity, WindowStyle from settings
   - Context menu: Settings, Exit
   - Color changes based on VisualState

3. **MainViewModel.cs**
   - Properties: CurrentTime, VisualState, Settings
   - Commands: OpenSettingsCommand, ExitCommand
   - Subscribe to CueEngine events
   - Trigger AudioEngine on CueTick

4. **SettingsWindow.xaml / SettingsWindow.xaml.cs**
   - Sections for: Time Zone, Target Config, Audio, Overlay
   - ComboBoxes, Sliders, TextBoxes for configuration
   - Ok/Apply/Cancel buttons

5. **SettingsViewModel.cs**
   - Expose AppSettings for binding
   - Validation logic
   - Save through SettingsService
   - Notify services of changes

6. **Converters**
   - VisualStateToColorConverter (for text color changes)

### Phase 6: Asset Integration
1. Embed sound.wav in SecondClock.Audio or SecondClock.Wpf project
   - Build Action: Resource or Embedded Resource
   - Load using Application.GetResourceStream() or Assembly.GetManifestResourceStream()

### Phase 7: Timer and Cue Logic
1. In MainWindow or MainViewModel:
   - Track lastSecond
   - On timer tick (50ms):
     - Get current time from TimeService
     - If second changed:
       - Update CurrentTime string
       - Call CueEngine.Update(now)
   - Handle CueEngine events:
     - VisualStateChanged → update UI colors
     - CueTick → calculate pitchFactor and play audio

### Phase 8: Pitch Calculation
1. In MainViewModel or CueEngine callback:
   ```
   double ratio = (LeadSeconds - delta) / Math.Max(LeadSeconds, 1.0);
   double pitchFactor = 1.0 + ratio * 0.5;
   AudioEngine.PlayCue(pitchFactor);
   ```

### Phase 9: Default Settings
Create sensible defaults:
- Mode: None
- LeadSeconds: 5
- MasterVolume: 0.8
- IsMuted: false
- OverlayOpacity: 0.8
- IsAlwaysOnTop: true
- UseBorderlessWindow: true
- TimeZoneId: Local time zone

### Phase 10: Visual Design
1. Use monospace or digital font
2. Large font size (48-60pt)
3. DataTriggers for color changes:
   - Normal: Light color
   - Approaching: Orange
   - OnTarget: Red
4. Semi-transparent background
5. Optional pulse animation on target hit

### Phase 11: Testing
- Verify second precision
- Test all TargetMode values
- Test timezone switching
- Test audio mute/volume
- Test opacity limits
- Test always-on-top behavior

## File Structure
```
SecondClock/
├── SecondClock.sln
├── SecondClock.Core/
│   ├── SecondClock.Core.csproj
│   ├── Models/
│   │   ├── TimeZoneSetting.cs
│   │   ├── TargetMode.cs
│   │   ├── TargetConfig.cs
│   │   ├── AudioSettings.cs
│   │   ├── OverlaySettings.cs
│   │   ├── AppSettings.cs
│   │   └── VisualState.cs
│   └── Services/
│       ├── TimeService.cs
│       ├── CueEngine.cs
│       └── SettingsService.cs
├── SecondClock.Audio/
│   ├── SecondClock.Audio.csproj
│   ├── AudioEngine.cs
│   └── Assets/
│       └── sound.wav
├── SecondClock.Wpf/
│   ├── SecondClock.Wpf.csproj
│   ├── App.xaml
│   ├── App.xaml.cs
│   ├── MainWindow.xaml
│   ├── MainWindow.xaml.cs
│   ├── ViewModels/
│   │   ├── MainViewModel.cs
│   │   └── SettingsViewModel.cs
│   ├── Views/
│   │   └── SettingsWindow.xaml
│   └── Converters/
│       └── VisualStateToColorConverter.cs
├── sound.wav (existing asset)
└── PLAN.md
```

## Key Implementation Notes
- Use INotifyPropertyChanged for all ViewModel properties
- Use RelayCommand or DelegateCommand for MVVM commands
- Keep audio playback non-blocking
- Cache loaded audio data in memory
- Validate all user inputs in SettingsViewModel
- Handle timezone ID not found gracefully (fallback to local)
- Ensure minimum opacity of 0.3 for usability
- Use DispatcherTimer on UI thread for smooth updates

## Resume Points
If interrupted, continue from the last completed phase above.
