#define SourceDir "D:\GitHub\MOKO\MOKO_ClickServer\"
#define AppName "MOKO Clicker"
#define MOKOClickerLinkName "MOKO Clicker"
#define MOKOClickerExeName "MOKO Clicker"
#define AppPublisher "MOKO"
#define AppVersion "2.10.18.1"

[Setup]
; NOTE: The value of AppId uniquely identifies this application.
; Do not use the same Am nppId value in installers for other applications.
; (To generate a new GUID, click Tools | Generate GUID inside the IDE.)
AppId={{7828406a-2003-4872-8a5b-fe3adb4ed7c4}
AppName={#AppName}
AppVersion={#AppVersion}
AppVerName={#AppName} {#AppVersion}
AppPublisher={#AppPublisher}
DefaultDirName=C:\MOKO SE\Plugins\MOKO Clicker\
DisableDirPage=auto
DefaultGroupName={#AppPublisher}
DisableProgramGroupPage=auto
LicenseFile="iss\license.txt" 
OutputDir="installer"
OutputBaseFilename=Setup_MOKO_Clicker_AutoStart_FW4_{#AppVersion}
SetupIconFile="iss\MOKO CLICK IN.ico" 
Compression=lzma2/ultra64
SolidCompression=yes
DisableFinishedPage=no
DisableWelcomePage=no

// pictures
WizardImageFile= MokoRobot.bmp
WizardSmallImageFile= MokoPyramids.bmp

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"
;Name: "russian"; MessagesFile: "compiler:Languages\Russian.isl"
           

[Files]
Source: "ClickServer\bin\Debug\*"; Excludes: "App\*.log"; DestDir: "{app}\" ;  Flags: ignoreversion  uninsremovereadonly

[Icons]
Name: "{commondesktop}\{#MOKOClickerExeName}"; Filename: "{app}\MOKO Clicker.exe";
Name: "{group}\{#MOKOClickerExeName}"; Filename: "{app}\MOKO Clicker.exe";
Name: "{commonstartup}\{#MOKOClickerExeName}"; Filename: "{app}\MOKO Clicker.exe";


[Code]

[Run]

Filename: "{app}\MOKO Clicker.exe"; Description: "Run MOKO Clicker"; Flags: postinstall nowait skipifsilent












