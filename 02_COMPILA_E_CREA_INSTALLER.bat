@echo off
chcp 65001 >nul
title NovaPlay - Compilazione e Creazione Installer
cd /d "%~dp0"

echo ============================================================
echo   NovaPlay - COMPILAZIONE E CREAZIONE INSTALLER WINDOWS
echo ============================================================
echo.

where dotnet >nul 2>&1
if errorlevel 1 goto :err_dotnet

for /f "usebackq delims=" %%v in (`powershell -NoProfile -Command "([xml](Get-Content 'src\NovaPlay\NovaPlay.csproj')).Project.PropertyGroup.Version | Where-Object { $_ } | Select-Object -First 1"`) do set "APPVER=%%v"
if "%APPVER%"=="" set "APPVER=1.0.0"

echo Versione rilevata da NovaPlay.csproj: %APPVER%
echo.

if not exist "Tools\yt-dlp.exe" call "01_SCARICA_MOTORI.bat"
if not exist "Tools\ffmpeg.exe" call "01_SCARICA_MOTORI.bat"
if not exist "Tools\deno.exe" call "01_SCARICA_MOTORI.bat"

if not exist "Tools\yt-dlp.exe" goto :err_tools
if not exist "Tools\ffmpeg.exe" goto :err_tools
if not exist "Tools\deno.exe" goto :err_tools

echo [1/3] Pulizia e compilazione di NovaPlay %APPVER% self-contained win-x64...
if exist "publish" rmdir /s /q "publish"

dotnet publish "src\NovaPlay\NovaPlay.csproj" -c Release -r win-x64 --self-contained true -o "publish"
if errorlevel 1 goto :err_build

echo.
echo [2/3] Copia dei motori yt-dlp.exe, ffmpeg.exe e deno.exe nel pacchetto...
if not exist "publish\Tools" mkdir "publish\Tools"
copy /y "Tools\yt-dlp.exe" "publish\Tools\yt-dlp.exe" >nul
copy /y "Tools\ffmpeg.exe" "publish\Tools\ffmpeg.exe" >nul
copy /y "Tools\deno.exe" "publish\Tools\deno.exe" >nul

echo.
echo [3/3] Creazione di Setup_NovaPlay_%APPVER%.exe con Inno Setup...
set "ISCC="
if exist "%ProgramFiles(x86)%\Inno Setup 6\ISCC.exe" set "ISCC=%ProgramFiles(x86)%\Inno Setup 6\ISCC.exe"
if exist "%ProgramFiles%\Inno Setup 6\ISCC.exe" set "ISCC=%ProgramFiles%\Inno Setup 6\ISCC.exe"
if exist "%LOCALAPPDATA%\Programs\Inno Setup 6\ISCC.exe" set "ISCC=%LOCALAPPDATA%\Programs\Inno Setup 6\ISCC.exe"

if "%ISCC%"=="" goto :no_inno

"%ISCC%" /DMyAppVersion=%APPVER% "Installer\NovaPlay.iss"
if errorlevel 1 goto :err_inno

echo.
echo ============================================================
echo   COMPLETATO CON SUCCESSO!
echo   - Versione compilata: %APPVER%
echo   - Programma pronto:   publish\NovaPlay.exe
echo   - Installer finale:   Output\Setup_NovaPlay_%APPVER%.exe
echo ============================================================
explorer "Output"
pause
exit /b 0

:no_inno
echo [AVVISO] Inno Setup 6 non trovato.
echo L'app portabile e' comunque pronta in: publish\NovaPlay.exe
pause
exit /b 0

:err_dotnet
echo [ERRORE] .NET 8 SDK non trovato.
pause
exit /b 1

:err_tools
echo [ERRORE] Uno o piu motori mancano nella cartella Tools\. Esegui prima 01_SCARICA_MOTORI.bat.
pause
exit /b 1

:err_build
echo [ERRORE] Compilazione C# fallita. Controlla gli errori sopra.
pause
exit /b 1

:err_inno
echo [ERRORE] Creazione installer Inno Setup fallita.
pause
exit /b 1
