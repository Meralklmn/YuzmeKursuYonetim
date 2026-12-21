; AquaMind - Yüzme Kursu Yönetim ve Gelişim Takip Sistemi
; Inno Setup 6 kurulum betiği. Derlemek için proje klasöründeki _yayinla.bat dosyasını çalıştırın.

#define UygulamaAdi "AquaMind"
#define UygulamaTamAdi "AquaMind - Yüzme Kursu Yönetim Sistemi"
#define Surum "1.0.0"
#define Exe "YuzmeKursuYonetim.exe"

[Setup]
AppId={{B5F3A1C2-7D4E-4F6A-9C21-3E8B5D7A9F10}
AppName={#UygulamaTamAdi}
AppVersion={#Surum}
AppPublisher=Meral Kölemen
AppComments=Yapay zekâ destekli yüzme kursu yönetim ve gelişim takip sistemi
DefaultDirName={autopf}\{#UygulamaAdi}
DefaultGroupName={#UygulamaAdi}
UninstallDisplayIcon={app}\{#Exe}
OutputDir=cikti
OutputBaseFilename=AquaMind_Kurulum_{#Surum}
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
DisableProgramGroupPage=yes

[Languages]
Name: "turkish"; MessagesFile: "compiler:Languages\Turkish.isl"

[Tasks]
Name: "masaustu"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"

[Files]
; Yayınlanan uygulama dosyaları. API anahtarı içerebilecek appsettings.json kuruluma KONULMAZ.
Source: "..\yayin\*"; DestDir: "{app}"; Excludes: "appsettings.json"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\{#UygulamaAdi}"; Filename: "{app}\{#Exe}"
Name: "{group}\{cm:UninstallProgram,{#UygulamaAdi}}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#UygulamaAdi}"; Filename: "{app}\{#Exe}"; Tasks: masaustu

[Run]
Filename: "{app}\{#Exe}"; Description: "{cm:LaunchProgram,{#UygulamaAdi}}"; Flags: nowait postinstall skipifsilent

[Code]
var
  AnahtarSayfasi: TInputQueryWizardPage;

procedure InitializeWizard;
begin
  AnahtarSayfasi := CreateInputQueryPage(wpSelectTasks,
    'Yapay Zekâ Ayarı',
    'Google Gemini API anahtarı (isteğe bağlı)',
    'AquaMind''ın yapay zekâ asistanı ve gelişim analizi Google Gemini ile çalışır. ' +
    'aistudio.google.com adresinden ücretsiz aldığınız API anahtarını aşağıya girin. ' +
    'Boş bırakırsanız uygulama yapay zekâ olmadan çalışır; anahtarı daha sonra da ekleyebilirsiniz.');
  AnahtarSayfasi.Add('API anahtarı:', True);
end;

procedure CurStepChanged(CurStep: TSetupStep);
var
  Klasor, Anahtar: string;
begin
  if CurStep = ssPostInstall then
  begin
    Anahtar := Trim(AnahtarSayfasi.Values[0]);
    if Anahtar <> '' then
    begin
      Klasor := ExpandConstant('{localappdata}\AquaMind');
      ForceDirectories(Klasor);
      SaveStringToFile(Klasor + '\appsettings.json',
        '{ "Gemini": { "ApiKey": "' + Anahtar + '", "Model": "gemini-3.6-flash" } }', False);
    end;
  end;
end;
