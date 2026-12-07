; Inno-Setup-Skript für HS-HEIC2JPG (Inno Setup 6).
; Wird von build.ps1 aufgerufen, das Version und Quellordner übergibt:
;   ISCC.exe /DAppVersion=1.1.0 /DSourceDir=<Paketordner> /DOutputDir=<dist> HS-HEIC2JPG.iss

#ifndef AppVersion
  #error AppVersion fehlt – bitte über build.ps1 bauen.
#endif
#ifndef SourceDir
  #error SourceDir fehlt – bitte über build.ps1 bauen.
#endif
#ifndef OutputDir
  #define OutputDir "..\dist"
#endif

#define AppName "HS-HEIC2JPG"
#define AppExe  "HS-HEIC2JPG.exe"

[Setup]
; Die AppId darf sich nie ändern – sie verbindet Updates und Deinstallation mit früheren Versionen.
AppId={{DEFD18D0-6179-4F92-8A20-2F34F1C6B5B8}
AppName={#AppName}
AppVersion={#AppVersion}
AppVerName={#AppName} {#AppVersion}
AppPublisher=HubeSoft
AppCopyright=Copyright © 2026 HubeSoft – MIT-Lizenz
AppComments=Wandelt HEIC/HEIF-Fotos inkl. EXIF-Daten in JPG um.
VersionInfoVersion={#AppVersion}
VersionInfoCompany=HubeSoft
VersionInfoDescription={#AppName} Setup
VersionInfoProductName={#AppName}

; Ohne Administratorrechte für den aktuellen Benutzer installieren;
; im Dialog kann man stattdessen „für alle Benutzer“ wählen (dann mit Adminrechten).
PrivilegesRequired=lowest
PrivilegesRequiredOverridesAllowed=dialog
DefaultDirName={autopf}\HubeSoft\{#AppName}
DisableProgramGroupPage=yes
UninstallDisplayIcon={app}\{#AppExe}
UninstallDisplayName={#AppName}

; Mitgeliefertes ImageMagick ist 64-Bit
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
MinVersion=10.0

LicenseFile=..\LICENSE.txt
SetupIconFile=..\src\HEIC2JPG\app.ico
WizardStyle=modern
OutputDir={#OutputDir}
OutputBaseFilename={#AppName}_Setup
Compression=lzma2/max
SolidCompression=yes
; Läuft die App beim Update noch, wird sie zum Schließen aufgefordert
CloseApplications=yes

[Languages]
Name: "de"; MessagesFile: "compiler:Languages\German.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Files]
Source: "{#SourceDir}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{autoprograms}\{#AppName}"; Filename: "{app}\{#AppExe}"; Comment: "HEIC-Fotos in JPG umwandeln"
Name: "{autodesktop}\{#AppName}"; Filename: "{app}\{#AppExe}"; Comment: "HEIC-Fotos in JPG umwandeln"; Tasks: desktopicon

[Run]
Filename: "{app}\{#AppExe}"; Description: "{cm:LaunchProgram,{#AppName}}"; Flags: nowait postinstall skipifsilent
