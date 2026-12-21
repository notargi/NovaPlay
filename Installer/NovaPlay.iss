; Script Inno Setup per NovaPlay — NovAusili Tecnologie Assistive
#define MyAppName "NovaPlay"
#ifndef MyAppVersion
  #define MyAppVersion "1.0.0"
#endif
#define MyAppPublisher "NovAusili - Tecnologie Assistive"
#define MyAppExeName "NovaPlay.exe"

[Setup]
AppId={{8D6B4F29-7C4E-4B15-9A3C-3E92D6F1A4B7}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppVerName={#MyAppName} versione {#MyAppVersion}
AppPublisher={#MyAppPublisher}
AppMutex=NovaPlay_SingleInstance_Mutex
CloseApplications=yes
CloseApplicationsFilter=*.exe
RestartApplications=no
DefaultDirName={localappdata}\Programs\{#MyAppName}
DefaultGroupName={#MyAppName}
DisableProgramGroupPage=yes
LicenseFile=Licenza_NovaPlay.txt
PrivilegesRequired=lowest
OutputDir=..\Output
OutputBaseFilename=Setup_NovaPlay_{#MyAppVersion}
SetupIconFile=..\src\NovaPlay\Assets\novaplay.ico
UninstallDisplayIcon={app}\{#MyAppExeName}
WizardStyle=modern
WizardSmallImageFile=wizard_small.bmp
WizardImageFile=wizard_large.bmp
Compression=lzma2
SolidCompression=yes
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible

[Languages]
Name: "italian"; MessagesFile: "compiler:Languages\Italian.isl"

[Tasks]
Name: "desktopicon"; Description: "Crea l'icona di {#MyAppName} sul Desktop"; GroupDescription: "Icone aggiuntive:"; Flags: checkedonce

[Files]
Source: "..\publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{autoprograms}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; IconFilename: "{app}\Assets\novaplay.ico"
Name: "{userdesktop}\NovaPlay"; Filename: "{app}\{#MyAppExeName}"; IconFilename: "{app}\Assets\novaplay.ico"; Tasks: desktopicon

[Run]
; Rimosso skipifsilent cosi negli aggiornamenti automatici silenziosi NovaPlay si riapre da solo al termine!
Filename: "{app}\{#MyAppExeName}"; Description: "Avvia {#MyAppName}"; Flags: nowait postinstall

[Code]
procedure CreateStyledDesktopFolder(const FolderName, IconRelPath, InfoTip: string);
var
  DesktopDir, FullFolder, IniFile, IconFullPath, IniContent: string;
  ResultCode: Integer;
begin
  DesktopDir := ExpandConstant('{userdesktop}');
  FullFolder := AddBackslash(DesktopDir) + FolderName;
  IconFullPath := ExpandConstant('{app}\' + IconRelPath);

  if not DirExists(FullFolder) then
    ForceDirectories(FullFolder);

  IniFile := AddBackslash(FullFolder) + 'desktop.ini';
  IniContent :=
    '[.ShellClassInfo]' + #13#10 +
    'IconResource=' + IconFullPath + ',0' + #13#10 +
    'InfoTip=' + InfoTip + #13#10;

  SaveStringToFile(IniFile, IniContent, False);

  Exec(ExpandConstant('{sys}\attrib.exe'), '+h +s "' + IniFile + '"', '', SW_HIDE, ewWaitUntilTerminated, ResultCode);
  Exec(ExpandConstant('{sys}\attrib.exe'), '+r "' + FullFolder + '"', '', SW_HIDE, ewWaitUntilTerminated, ResultCode);
end;

procedure CurStepChanged(CurStep: TSetupStep);
begin
  if CurStep = ssPostInstall then
  begin
    CreateStyledDesktopFolder('MUSICA SCARICATA', 'Assets\folder_musica.ico', 'Musica scaricata con NovaPlay');
    CreateStyledDesktopFolder('VIDEO SCARICATI', 'Assets\folder_video.ico', 'Video scaricati con NovaPlay');
  end;
end;
