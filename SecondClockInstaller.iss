; SecondClock Inno Setup Installer Script
; Generated: 2025-11-30T10:16:47.782Z
; AppVersion set to 0.1 (first release)

[Setup]
AppName=SecondClock
AppVersion=0.1
AppPublisher=SecondClock Authors
DefaultDirName={pf}\SecondClock
DefaultGroupName=SecondClock
DisableProgramGroupPage=no
OutputBaseFilename=SecondClock-Setup-0.1
Compression=lzma
SolidCompression=yes
ArchitecturesAllowed=x64
ArchitecturesInstallIn64BitMode=x64
PrivilegesRequired=admin
SetupIconFile=SecondClock.Wpf\clock_icon.ico
UninstallDisplayIcon={app}\SecondClock.Wpf.exe

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Files]
; Published single-file self-contained output folder
Source: "Output\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs
; Include the icon explicitly
Source: "SecondClock.Wpf\clock_icon.ico"; DestDir: "{app}"; Flags: ignoreversion
; Include the repository sound asset as a fallback (script placed at repository root)
Source: "{#SourcePath}\sound.wav"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
; Shortcuts with explicit icon reference
Name: "{group}\SecondClock"; Filename: "{app}\SecondClock.Wpf.exe"; WorkingDir: "{app}"; IconFilename: "{app}\clock_icon.ico"
Name: "{commonprograms}\SecondClock"; Filename: "{app}\SecondClock.Wpf.exe"; WorkingDir: "{app}"; IconFilename: "{app}\clock_icon.ico"
Name: "{commondesktop}\SecondClock"; Filename: "{app}\SecondClock.Wpf.exe"; WorkingDir: "{app}"; IconFilename: "{app}\clock_icon.ico"; Tasks: desktopicon
Name: "{group}\Uninstall SecondClock"; Filename: "{uninstallexe}"

[Tasks]
Name: "desktopicon"; Description: "Create a &desktop icon"; GroupDescription: "Additional icons:"

[Run]
; Offer to launch the app after installation
Filename: "{app}\SecondClock.Wpf.exe"; Description: "Launch SecondClock"; Flags: nowait postinstall skipifsilent

; Notes:
; - Compile with Inno Setup Compiler (ISCC) or use the Inno Setup GUI/wizard.
; - Run build-release.bat first to publish to the Output folder
; - The exe icon is embedded in SecondClock.Wpf.exe via ApplicationIcon property
; - Shortcuts explicitly reference clock_icon.ico for proper display
