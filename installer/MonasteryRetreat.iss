; Build with build-setup.bat (needs Inno Setup 6)
#define AppName "Monastery Retreat"
#define AppExe "MonasteryRetreat.Desktop.exe"
#define AppVersion "1.0.0"

[Setup]
; Never change AppId, so that new versions update the old install
AppId={{8F3C2A71-5B4E-4D9A-9C16-2E7A4B0D6F53}
AppName={#AppName}
AppVersion={#AppVersion}
; No admin password: installs for the current Windows user
PrivilegesRequired=lowest
DefaultDirName={autopf}\MonasteryRetreat
DisableProgramGroupPage=yes
; Windows 10 and later
MinVersion=10.0
OutputDir=Output
OutputBaseFilename=MonasteryRetreatSetup
SetupIconFile=..\MonasteryRetreat.Desktop\Assets\logo.ico
UninstallDisplayIcon={app}\{#AppExe}
Compression=lzma2
SolidCompression=yes
WizardStyle=modern

[Files]
Source: "publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Dirs]
; Database folder. It is kept when the app is updated or uninstalled
Name: "{commonappdata}\MonasteryRetreat\Data"; Permissions: users-modify; Flags: uninsneveruninstall

[Icons]
Name: "{autoprograms}\{#AppName}"; Filename: "{app}\{#AppExe}"
Name: "{autodesktop}\{#AppName}"; Filename: "{app}\{#AppExe}"

[Run]
Filename: "{app}\{#AppExe}"; Description: "Open {#AppName}"; Flags: nowait postinstall skipifsilent
