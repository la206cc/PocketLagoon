@echo off
setlocal
cd /d "%~dp0.."

rem 先编译最新程序，除非传入 nobuild。
if /i not "%~1"=="nobuild" (
  call build.cmd
  if errorlevel 1 exit /b 1
)

set "iscc="
if defined INNO_SETUP_ISCC if exist "%INNO_SETUP_ISCC%" set "iscc=%INNO_SETUP_ISCC%"
if not defined iscc if exist "check\tools\InnoSetup6\ISCC.exe" set "iscc=check\tools\InnoSetup6\ISCC.exe"
if not defined iscc if exist "%ProgramFiles(x86)%\Inno Setup 6\ISCC.exe" set "iscc=%ProgramFiles(x86)%\Inno Setup 6\ISCC.exe"
if not defined iscc if exist "%ProgramFiles%\Inno Setup 6\ISCC.exe" set "iscc=%ProgramFiles%\Inno Setup 6\ISCC.exe"
if not defined iscc if exist "%LOCALAPPDATA%\Programs\Inno Setup 6\ISCC.exe" set "iscc=%LOCALAPPDATA%\Programs\Inno Setup 6\ISCC.exe"
if not defined iscc (
  echo Inno Setup 6 was not found. Install it with: winget install JRSoftware.InnoSetup
  echo Or set INNO_SETUP_ISCC to the full path of ISCC.exe.
  exit /b 1
)

"%iscc%" /Qp "installer\PocketLagoon.iss"
if errorlevel 1 exit /b 1

echo Built PocketLagoon-Setup-3.42.2.exe
