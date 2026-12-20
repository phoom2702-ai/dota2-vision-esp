; Inno Setup script for dota2-vision-esp
#define MyAppName "Dota2 Vision ESP"
#define MyAppVersion "0.7.3"
#define MyAppPublisher "dota2-vision-esp contributors"
#define MyAppExeName "dota2-vision-esp.exe"

[Setup]
AppId={{7A9B3C21-4D8E-4B11-9F2A-6C1D5E7A0B3F}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
DefaultDirName={autopf}\Dota2VisionESP
DefaultGroupName={#MyAppName}
OutputBaseFilename=dota2-vision-esp-{#MyAppVersion}-setup
Compression=lzma2
SolidCompression=yes
ArchitecturesAllowed=x64compatible

[Files]
Source: "..\artifacts\publish\*"; DestDir: "{app}"; Flags: recursesubdirs
Source: "..\plugins\dist\*"; DestDir: "{app}\plugins"; Flags: recursesubdirs
Source: "..\config\*"; DestDir: "{app}\config"; Flags: recursesubdirs

[Icons]
Name: "{group}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"