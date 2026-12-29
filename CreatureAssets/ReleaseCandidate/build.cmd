@echo off
cd /d "%~dp0"
set "fw=%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319"
set "refs=/r:%fw%\WPF\WindowsBase.dll /r:%fw%\WPF\PresentationCore.dll /r:%fw%\WPF\PresentationFramework.dll /r:%fw%\System.Xaml.dll"
set "icon="
set "refs=%refs% /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:Accessibility.dll"
if exist src\app.ico set "icon=/win32icon:src\app.ico"
"%fw%\csc.exe" /nologo /optimize+ /win32manifest:src\app.manifest /codepage:65001 /target:winexe /out:PocketLagoon3.exe /resource:src\art\nature.png,nature.png /resource:src\art\relics.png,relics.png /resource:src\art\ground.png,ground.png /resource:src\art\extra.png,extra.png /resource:src\art\ornaments.png,ornaments.png @creature_resources.rsp %refs% %icon% src\*.cs
if errorlevel 1 exit /b 1
if /i "%1"=="test" start "" /wait PocketLagoon3.exe --test

