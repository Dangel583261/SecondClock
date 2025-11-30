project:
  name: SecondClock
  type: WPF desktop app
  framework: .NET 8 (or latest LTS)
  language: C#
  assets:
    - sound.wav: Short “ding” cue sound (44.1 kHz, 16‑bit mono), embedded as a resource and used for all audio cues.
  ide: Visual Studio Community (free)
  license: MIT (or Apache-2.0)
  goals:
    - Display current time with precise seconds.
    - Provide overlay-style always-on-top window.
    - Offer optional target time cues (visual + audio).
    - Allow pitch-changing cue sounds as target approaches.
    - Allow master volume / mute for cues.
    - Allow adjustable transparency with safe minimum.
    - Allow user-selectable time zone (default local).
    - Document in README that sound.wav is a custom-generated “ding” sound, shipped under the same license as the project.

structure:
  projects:
    - SecondClock.Core
    - SecondClock.Audio
    - SecondClock.Wpf
  namespaces:
    - SecondClock.Core: core logic and models.
    - SecondClock.Audio: sound playback and pitch.
    - SecondClock.Wpf: UI (views, viewmodels, app startup).
  content:
    - Assets/sound.wav (included in project, copied to output or embedded as resource).
core_models:
  TimeZoneSetting:
    properties:
      - Id: string   # e.g. "Europe/Athens" or Windows ID
      - DisplayName: string
    notes:
      - Default to local system timezone on first run.
      - Populate list from available system time zones.

  TargetMode:
    type: enum
    values:
      - None           # no target, no cues
      - EveryMinute    # cue when second == targetSecond each minute
      - AbsoluteTime   # cue at specific HH:MM:SS (optionally once)
    notes:
      - When None, CueEngine does nothing for cues.

  TargetConfig:
    properties:
      - Mode: TargetMode
      - TargetSecondInMinute: int  # used when Mode == EveryMinute (0–59)
      - TargetTimeOfDay: TimeSpan  # used when Mode == AbsoluteTime
      - LeadSeconds: int           # seconds before target to start cues (>=0)
      - RepeatAbsolute: bool       # repeat every day or fire once (optional)

  AudioSettings:
    properties:
      - IsMuted: bool
      - MasterVolume: double  # 0.0–1.0
    constraints:
      - Clamp MasterVolume to [0.0, 1.0].

  OverlaySettings:
    properties:
      - OverlayOpacity: double  # 0.3–1.0 safe range
      - IsAlwaysOnTop: bool
      - UseBorderlessWindow: bool
      - TimeZoneId: string      # from TimeZoneSetting.Id
    constraints:
      - OverlayOpacity >= 0.3 to avoid fully invisible window.

  AppSettings:
    properties:
      - TargetConfig: TargetConfig
      - AudioSettings: AudioSettings
      - OverlaySettings: OverlaySettings
    persistence:
      - Saved to JSON file in user AppData folder.

core_services:
  TimeService:
    responsibilities:
      - Provide current time in configured time zone.
    methods:
      - DateTimeOffset GetNow();  # uses selected TimeZoneId
      - void SetTimeZone(string timeZoneId);
      - string GetTimeZone();     # returns current id
    implementation:
      - Store selected TimeZoneInfo.
      - Convert DateTimeOffset.UtcNow to that time zone.

  CueEngine:
    responsibilities:
      - Compute cue state based on current time and TargetConfig.
      - Notify UI and AudioEngine about visual/audio cues.
    properties:
      - TargetConfig TargetConfig
    methods:
      - void Update(DateTimeOffset now);
    internal_logic:
      - If TargetConfig.Mode == None: no cues.
      - If EveryMinute:
          currentSec = now.TimeOfDay.Seconds;
          targetSec = TargetSecondInMinute;
          delta = (targetSec - currentSec + 60) % 60;
      - If AbsoluteTime:
          nowSeconds = (int)now.TimeOfDay.TotalSeconds;
          targetSeconds = (int)TargetTimeOfDay.TotalSeconds;
          delta = targetSeconds - nowSeconds; # optional wrap if repeat daily
      - If delta < 0 and AbsoluteTime with RepeatAbsolute == false: stop cues.
      - Determine visual state:
          - Normal: delta > LeadSeconds or Mode == None
          - Approaching: 0 < delta <= LeadSeconds
          - OnTarget: delta == 0
    events_or_callbacks:
      - OnVisualStateChanged(VisualState state, int delta)
      - OnCueTick(int delta)  # called each second in the lead window

  VisualState:
    type: enum
    values:
      - Normal
      - Approaching
      - OnTarget

audio_module:
  library:
    - NAudio (NuGet)
  AudioEngine:
    responsibilities:
      - Load and play the embedded sound.wav cue sound with varying pitch.
      - Apply master volume and mute.
    properties:
      - AudioSettings Settings
    methods:
      - void SetSettings(AudioSettings settings)
      - void PlayCue(double pitchFactor, double volumeOverride = 1.0)
    behavior:
      - If Settings.IsMuted: do nothing.
      - EffectiveVolume = Settings.MasterVolume * volumeOverride.
      - pitchFactor:
          - Derived from delta; e.g.
            - For LeadSeconds N:
              - delta in [N..1] -> pitchFactor in [1.0 .. 1.0 + pitchGain]
          - Example mapping:
            - double ratio = (double)(LeadSeconds - delta) / Math.Max(LeadSeconds, 1);
            - On startup, load sound.wav into an NAudio wave provider for reuse on each PlayCue call.
            - Do not load from disk each time; reuse the in‑memory buffer.
            - pitchFactor = 1.0 + ratio * 0.5; # up to +50% pitch.
    implementation_hint:
      - Embed sound.wav as an application resource (e.g. Build Action: Resource or Embedded Resource).
      - Use NAudio sample provider for varispeed/pitch or a simple pitch-shift approach.
      - Keep playback non-blocking (fire-and-forget).

wpf_ui:
  MainWindow:
    role: Clock overlay and quick controls.
    XAML_features:
      - Topmost bound to OverlaySettings.IsAlwaysOnTop.
      - Optional borderless:
          - WindowStyle="None" when UseBorderlessWindow == true.
          - AllowsTransparency="True"
      - Opacity bound to OverlaySettings.OverlayOpacity.
      - Background partially transparent; text fully opaque.
      - Large digital clock TextBlock bound to CurrentTime.
    bindings (ViewModel: MainViewModel):
      - TextBlock Text="{Binding CurrentTime}"
      - Foreground color bound to VisualState (via converter or Trigger).
      - Context menu / small buttons:
        - Open Settings window.
        - Exit.
    code-behind / ViewModel:
      - DispatcherTimer tick handler:
          - now = TimeService.GetNow();
          - If second changed: update CurrentTime string.
          - CueEngine.Update(now);
      - React to CueEngine:
          - OnVisualStateChanged -> update VisualState property.
          - OnCueTick(delta) -> compute pitchFactor and call AudioEngine.PlayCue().

  MainViewModel:
    properties:
      - string CurrentTime
      - VisualState VisualState
      - AppSettings Settings
    commands:
      - OpenSettingsCommand
      - ExitCommand

  SettingsWindow:
    role: Configuration UI.
    sections:
      - Time zone:
          - ComboBox of available time zones.
          - Selected item bound to OverlaySettings.TimeZoneId.
      - Target mode and target time:
          - ComboBox: None / EveryMinute / AbsoluteTime.
          - For EveryMinute: numeric input or slider for TargetSecondInMinute (0–59).
          - For AbsoluteTime: TimePicker or three numeric fields (HH, MM, SS).
          - Numeric input for LeadSeconds.
      - Audio:
          - CheckBox for IsMuted.
          - Slider for MasterVolume (0.0–1.0).
      - Overlay:
          - Slider for OverlayOpacity (0.3–1.0).
          - CheckBox for IsAlwaysOnTop.
          - CheckBox for UseBorderlessWindow.
    viewmodel (SettingsViewModel):
      - Exposes AppSettings for binding.
      - Ok / Apply / Cancel commands.
      - When Ok/Apply:
          - Validate ranges (seconds, opacity).
          - Save settings through SettingsService.
          - Notify MainViewModel / engines of updates.

timing_logic:
  DispatcherTimer:
    - Interval: 50 ms.
    - On Tick:
      - Get current time via TimeService.
      - If second changed since last tick:
          - Update MainViewModel.CurrentTime.
          - Notify CueEngine (Update(now)).
      - Option: always call CueEngine.Update(now) but only emit cues on second boundaries.

  second_change_detection:
    - Keep lastSecond in MainViewModel or MainWindow:
      - int lastSecond = -1;
      - if (now.Second != lastSecond)
          - lastSecond = now.Second;
          - handle visual + audio update.

time_zone_support:
  TimeService implementation:
    - Holds TimeZoneInfo currentTzi.
    - On app start:
      - If settings have TimeZoneId:
          - Try get TimeZoneInfo by id; fallback to local if not found.
      - Else use local time zone.
    - GetNow():
      - var utcNow = DateTimeOffset.UtcNow;
      - return TimeZoneInfo.ConvertTime(utcNow, currentTzi);
  UI:
    - Populate list: TimeZoneInfo.GetSystemTimeZones().
    - Bind ComboBox to this list, store Id in settings.

settings_persistence:
  SettingsService:
    path:
      - base: Environment.SpecialFolder.ApplicationData
      - folder: "SecondClock"
      - file: "settings.json"
    methods:
      - AppSettings Load();
      - void Save(AppSettings settings);
    behavior:
      - On first run:
          - If file not found: create default settings:
            - Mode: None
            - LeadSeconds: 5
            - MasterVolume: 0.8
            - IsMuted: false
            - OverlayOpacity: 0.8
            - IsAlwaysOnTop: true
            - UseBorderlessWindow: true
            - TimeZoneId: local time zone id.
  integration:
    - App startup:
      - Load settings.
      - Initialize TimeService, CueEngine, AudioEngine, MainViewModel with settings.
    - On SettingsWindow Ok/Apply:
      - Update services and save settings.

visual_design:
  clock_overlay:
    - Font: monospace or digital-style.
    - Large font size (e.g. 40–60).
    - Color scheme:
      - Normal: white/green on dark semi-transparent background.
      - Approaching: orange.
      - OnTarget: red + optional subtle scale animation.
  triggers:
    - Use DataTriggers on VisualState to change Foreground/Background.
    - Optional Storyboards for small pulse on OnTarget.

audio_cue_design:
  pitch_mapping_example:
    - Suppose LeadSeconds = 5:
      - delta=5 -> pitchFactor=1.0
      - delta=4 -> 1.1
      - delta=3 -> 1.2
      - delta=2 -> 1.3
      - delta=1 -> 1.4
      - delta=0 -> 1.5 (highest pitch)
  volume:
    - Effective volume = MasterVolume * optional proximity factor (e.g. slightly louder at target).

testing_checklist:
  - Verify second change sync with system clock.
  - Test with TargetMode = None (no cues at all).
  - Test EveryMinute mode with various TargetSecondInMinute values.
  - Test AbsoluteTime mode across minute/hour boundaries.
  - Test different LeadSeconds (0, 1, 5, 10).
  - Test time zone changes (compare clock with OS clock in that zone).
  - Test opacity slider:
    - Cannot go below 0.3.
    - Visual feedback remains clear.
  - Test audio:
    - Mute on/off.
    - Volume slider extremes (0.0, 1.0).
    - Pitch increases as delta -> 0.
  - Test always-on-top behavior with various foreground apps (browser, IDE, games in windowed mode).

roadmap_extensions (optional):
  - Option to lock position (prevent accidental move).
  - Hotkey to show/hide window.
  - Multiple target profiles (e.g. different target seconds).
  - Minimal tray icon with quick settings access.

