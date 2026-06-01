; Instalador Inno Setup para CSVSplitter v2
; Compilar desde la carpeta installer/ (rutas relativas a este archivo).
; Requisito previo: generar la build portable en ..\dist\portable
;   (p. ej. dotnet publish del proyecto ..\src\CSVSplitter.csproj)

[Setup]
AppName=CSVSplitter
AppVersion=2.0
AppPublisher=pipemalz
DefaultDirName={autopf}\CSVSplitter
DefaultGroupName=CSVSplitter
OutputDir=..\dist\setup
OutputBaseFilename=CSVSplitter_v2_CSharp_Setup
SetupIconFile=..\assets\icon.ico
Compression=lzma2
SolidCompression=yes
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible

[Files]
Source: "..\dist\portable\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs
Source: "..\assets\icon.ico"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{group}\CSVSplitter v2"; Filename: "{app}\CSVSplitter.exe"; IconFilename: "{app}\icon.ico"
Name: "{userdesktop}\CSVSplitter v2"; Filename: "{app}\CSVSplitter.exe"; IconFilename: "{app}\icon.ico"; Tasks: desktopicon

[Tasks]
Name: "desktopicon"; Description: "Crear acceso directo en el escritorio"; GroupDescription: "Iconos adicionales:"

[Run]
Filename: "{app}\CSVSplitter.exe"; Description: "Ejecutar CSVSplitter v2"; Flags: postinstall nowait skipifsilent shellexec
