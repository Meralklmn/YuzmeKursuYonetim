@echo off
cd /d "%~dp0.."
call :ana > kurulum\yayinla_log.txt 2>&1
exit /b

:ana
echo === YAYINLA ===
if exist yayin rmdir /s /q yayin
dotnet publish YuzmeKursu.UI\YuzmeKursu.UI.csproj -c Release -r win-x64 --self-contained true -o yayin
echo === KURULUM ===
set "ISCC=%ProgramFiles(x86)%\Inno Setup 6\ISCC.exe"
if not exist "%ISCC%" set "ISCC=%LOCALAPPDATA%\Programs\Inno Setup 6\ISCC.exe"
if not exist "%ISCC%" set "ISCC=%ProgramFiles%\Inno Setup 6\ISCC.exe"
if exist "%ISCC%" (
  "%ISCC%" kurulum\AquaMind.iss
) else (
  echo INNO_SETUP_BULUNAMADI
)
echo === BITTI ===
exit /b
