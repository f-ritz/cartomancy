$ErrorActionPreference = 'Stop'
$framework = "$env:windir\Microsoft.NET\Framework64\v4.0.30319"
$wpf = "$framework\WPF"
& "$framework\csc.exe" /nologo /win32icon:Cartomancy.ico /target:winexe /codepage:65001 /out:Cartomancy.exe "/r:$wpf\PresentationCore.dll" "/r:$wpf\PresentationFramework.dll" "/r:$wpf\WindowsBase.dll" /r:System.Xaml.dll Cartomancy.cs
if ($LASTEXITCODE) { throw 'Compilation failed' }
$test = Start-Process .\Cartomancy.exe -ArgumentList '--test' -Wait -PassThru
if ($test.ExitCode) { throw 'Smoke test failed' }
& "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe" setup.iss
if ($LASTEXITCODE) { throw 'Packaging failed' }
