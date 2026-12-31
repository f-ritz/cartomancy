[Setup]
AppName=Cartomancy
AppVersion=1.0.0
AppPublisher=Fritz Wolfram
DefaultDirName={localappdata}\Programs\Cartomancy
PrivilegesRequired=lowest
OutputBaseFilename=Cartomancy-Setup
UninstallDisplayIcon={app}\Cartomancy.exe
WizardStyle=modern
[Files]
Source: "Cartomancy.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "cards.txt"; DestDir: "{app}"; Flags: ignoreversion
[Icons]
Name: "{userprograms}\Cartomancy"; Filename: "{app}\Cartomancy.exe"
