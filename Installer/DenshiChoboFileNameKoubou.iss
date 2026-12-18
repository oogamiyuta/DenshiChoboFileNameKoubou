; 電子帳簿ファイル名工房(無料版) Inno Setup スクリプト
; 先に Installer\build.ps1 で publish\ を作ってからコンパイルする。.NET 10 Desktop Runtime (x64) が必要。
#define MyAppName "電子帳簿ファイル名工房(無料版)"
#define MyAppVersion "1.0.0"
#define MyAppExeName "DenshiChoboFileNameKoubou.exe"
#define MyAppPublisher "oogamiyuta"
[Setup]
AppId={{354D893F-395B-4A10-B021-3D938DC1F546}}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
DefaultDirName={autopf}\DenshiChoboFileNameKoubou
DefaultGroupName={#MyAppName}
OutputBaseFilename=DenshiChoboFileNameKoubou-Setup
Compression=lzma
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
[Languages]
Name: "japanese"; MessagesFile: "compiler:Languages\Japanese.isl"
[Tasks]
Name: "desktopicon"; Description: "デスクトップにアイコンを作成する"; GroupDescription: "追加タスク:"
[Files]
Source: "..\publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs
Source: "..\LICENSE"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\THIRD_PARTY_NOTICES.md"; DestDir: "{app}"; Flags: ignoreversion
[Icons]
Name: "{group}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon
[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "{#MyAppName} を起動する"; Flags: nowait postinstall skipifsilent
