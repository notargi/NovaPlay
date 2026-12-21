@echo off
chcp 65001 >nul
title NovaPlay - Scaricamento Motori
cd /d "%~dp0"

if not exist "Tools" mkdir "Tools"

echo ============================================================
echo   NovaPlay - SCARICAMENTO AUTOMATICO MOTORI MULTIMEDIALI
echo ============================================================
echo.

echo [1/3] Scaricamento di yt-dlp.exe...
powershell -NoProfile -ExecutionPolicy Bypass -Command "$ProgressPreference='SilentlyContinue'; [Net.ServicePointManager]::SecurityProtocol=[Net.SecurityProtocolType]::Tls12; Invoke-WebRequest -Uri 'https://github.com/yt-dlp/yt-dlp/releases/latest/download/yt-dlp.exe' -OutFile 'Tools\yt-dlp.exe'"
if not exist "Tools\yt-dlp.exe" goto :err_ytdlp
echo     OK - yt-dlp.exe scaricato!
echo.

if exist "Tools\ffmpeg.exe" goto :skip_ffmpeg
echo [2/3] Scaricamento di FFmpeg per Windows 64-bit - attendere...
powershell -NoProfile -ExecutionPolicy Bypass -Command "$ProgressPreference='SilentlyContinue'; [Net.ServicePointManager]::SecurityProtocol=[Net.SecurityProtocolType]::Tls12; $zip='Tools\ffmpeg_temp.zip'; $tmp='Tools\ffmpeg_temp'; Invoke-WebRequest -Uri 'https://www.gyan.dev/ffmpeg/builds/ffmpeg-release-essentials.zip' -OutFile $zip; Expand-Archive -Path $zip -DestinationPath $tmp -Force; $ff=Get-ChildItem -Path $tmp -Filter 'ffmpeg.exe' -Recurse | Select-Object -First 1; if ($ff) { Copy-Item $ff.FullName 'Tools\ffmpeg.exe' -Force }; Remove-Item $zip -Force -ErrorAction SilentlyContinue; Remove-Item $tmp -Recurse -Force -ErrorAction SilentlyContinue"
if not exist "Tools\ffmpeg.exe" goto :err_ffmpeg
echo     OK - ffmpeg.exe pronto!
goto :check_deno

:skip_ffmpeg
echo [2/3] ffmpeg.exe gia presente in Tools\. Salto il download.

:check_deno
echo.
if exist "Tools\deno.exe" goto :skip_deno
echo [3/3] Scaricamento di Deno - runtime JS per yt-dlp...
powershell -NoProfile -ExecutionPolicy Bypass -Command "$ProgressPreference='SilentlyContinue'; [Net.ServicePointManager]::SecurityProtocol=[Net.SecurityProtocolType]::Tls12; $zip='Tools\deno_temp.zip'; Invoke-WebRequest -Uri 'https://github.com/denoland/deno/releases/latest/download/deno-x86_64-pc-windows-msvc.zip' -OutFile $zip; Expand-Archive -Path $zip -DestinationPath 'Tools' -Force; Remove-Item $zip -Force -ErrorAction SilentlyContinue"
if not exist "Tools\deno.exe" goto :err_deno
echo     OK - deno.exe pronto!
goto :done

:skip_deno
echo [3/3] deno.exe gia presente in Tools\. Salto il download.

:done
echo.
echo ============================================================
echo   TUTTI E 3 I MOTORI SONO PRONTI: yt-dlp, ffmpeg e deno!
echo   - Test rapido in VS Code: dotnet run --project src\NovaPlay
echo   - Crea installer finale:  02_COMPILA_E_CREA_INSTALLER.bat
echo ============================================================
pause
exit /b 0

:err_ytdlp
echo [ERRORE] Impossibile scaricare yt-dlp.exe. Controlla la connessione.
pause
exit /b 1

:err_ffmpeg
echo [ERRORE] Impossibile scaricare o estrarre ffmpeg.exe.
pause
exit /b 1

:err_deno
echo [ERRORE] Impossibile scaricare o estrarre deno.exe.
pause
exit /b 1
