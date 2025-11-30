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

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Files]
; Published single-file self-contained output folder (adjust if you publish to a different path)
Source: "artifacts\SecondClock\win-x64\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs
; Include the repository sound asset as a fallback (script placed at repository root)
Source: "{#SourcePath}\sound.wav"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
; Shortcut - adjust the Filename to the actual published exe name if different (e.g. SecondClock.Wpf.exe)
Name: "{group}\SecondClock"; Filename: "{app}\SecondClock.Wpf.exe"; WorkingDir: "{app}"
Name: "{commonprograms}\SecondClock"; Filename: "{app}\SecondClock.Wpf.exe"; WorkingDir: "{app}"
Name: "{group}\Uninstall SecondClock"; Filename: "{uninstallexe}"

[Run]
; Offer to launch the app after installation
Filename: "{app}\SecondClock.Wpf.exe"; Description: "Launch SecondClock"; Flags: nowait postinstall skipifsilent

; Notes:
; - Compile with Inno Setup Compiler (ISCC) or use the Inno Setup GUI/wizard.
; - If your published EXE is named differently, replace "SecondClock.exe" with the actual filename in the Icons and Run sections.
; - This script assumes you published to: artifacts\SecondClock\win-x64
