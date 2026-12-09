#ifndef PublishDir
  #error Set PublishDir to the self-contained win-x64 publish directory.
#endif
#ifndef OutputDir
  #error Set OutputDir to the installer output directory.
#endif
#ifndef AppVersion
  #define AppVersion "2.0.0"
#endif

[Setup]
AppId={{C9ADB8B9-1FD9-4954-ACF2-68CE26AD8FAD}
AppName=CV Analyser
AppVersion={#AppVersion}
AppPublisher=Beydah Sağlam
AppPublisherURL=https://github.com/beydah/CV-Analyser
AppSupportURL=https://github.com/beydah/CV-Analyser/issues
DefaultDirName={localappdata}\Programs\CV Analyser
DefaultGroupName=CV Analyser
DisableProgramGroupPage=yes
UninstallDisplayIcon={app}\CV_Analyser.exe
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
OutputDir={#OutputDir}
OutputBaseFilename=CV-Analyser-{#AppVersion}-win-x64-setup
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
SetupIconFile=..\Asset\Icon\cv_colorful_active.ico
ShowLanguageDialog=auto

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"
Name: "turkish"; MessagesFile: "compiler:Languages\Turkish.isl"

[CustomMessages]
english.Launch=Open CV Analyser
turkish.Launch=CV Analyser’ı aç

[Files]
Source: "{#PublishDir}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\CV Analyser"; Filename: "{app}\CV_Analyser.exe"

[Run]
Filename: "{app}\CV_Analyser.exe"; Description: "{cm:Launch}"; Flags: nowait postinstall skipifsilent
