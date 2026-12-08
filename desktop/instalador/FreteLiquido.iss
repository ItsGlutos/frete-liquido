; Instalador do Frete Líquido desktop.
;
; O build chama este arquivo pelo ISCC com:
;   /DVersao=1.0.0 /DPacote=<pasta portátil> /DOutputDir=<pasta> /DOutputBaseFilename=<nome>
;
; A instalação é por usuário (LocalAppData), sem elevação. O desinstalador do
; Inno remove os arquivos instalados e mantém os cenários do usuário.

#ifndef Versao
  #define Versao "1.0.0"
#endif

#ifndef Pacote
  #define Pacote "..\..\artefatos\FreteLiquido"
#endif

#ifndef OutputDir
  #define OutputDir "..\..\artefatos\instalador"
#endif

#ifndef OutputBaseFilename
  #define OutputBaseFilename "FreteLiquido-instalador"
#endif

[Setup]
AppId={{2F6D7C4A-9B3E-4E6A-9D7B-1F0C2A5B8E41}
AppName=Frete Líquido
AppVersion={#Versao}
AppVerName=Frete Líquido {#Versao}
AppPublisher=Frete Líquido
AppPublisherURL=https://github.com/ItsGlutos/frete-liquido
AppSupportURL=https://github.com/ItsGlutos/frete-liquido/issues
AppUpdatesURL=https://github.com/ItsGlutos/frete-liquido/releases
DefaultDirName={localappdata}\Programs\FreteLiquido
DefaultGroupName=Frete Líquido
DisableProgramGroupPage=yes
DisableDirPage=auto
PrivilegesRequired=lowest
PrivilegesRequiredOverridesAllowed=dialog
UsePreviousAppDir=yes
OutputDir={#OutputDir}
OutputBaseFilename={#OutputBaseFilename}
SetupIconFile=..\src\FreteLiquido.Desktop\Assets\frete-liquido.ico
UninstallDisplayIcon={app}\FreteLiquido.exe
UninstallDisplayName=Frete Líquido
Compression=lzma2/max
SolidCompression=yes
WizardStyle=modern
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
CloseApplications=yes
RestartApplications=no
AppMutex=Local\FreteLiquido.Desktop.SingleInstance
LicenseFile=..\..\LICENSE
AllowNoIcons=yes
SetupLogging=yes

[Languages]
Name: "brazilianportuguese"; MessagesFile: "compiler:Languages\BrazilianPortuguese.isl"

[Tasks]
Name: "desktopicon"; Description: "Criar atalho na área de trabalho"; GroupDescription: "Atalhos:"; Flags: unchecked

[Files]
Source: "{#Pacote}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Dirs]
Name: "{app}\logs"

[Icons]
Name: "{autoprograms}\Frete Líquido"; Filename: "{app}\FreteLiquido.exe"; WorkingDir: "{app}"
Name: "{autodesktop}\Frete Líquido"; Filename: "{app}\FreteLiquido.exe"; WorkingDir: "{app}"; Tasks: desktopicon

[Run]
Filename: "{app}\FreteLiquido.exe"; Description: "Abrir o Frete Líquido"; Flags: nowait postinstall skipifsilent

[UninstallDelete]
Type: filesandordirs; Name: "{app}\logs"
