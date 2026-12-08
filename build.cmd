@echo off
rem Filemon'u derler: publish\Filemon.exe (tek dosya, .NET 10 Desktop Runtime gerektirir)
setlocal
cd /d "%~dp0"
rem Calisan Filemon exe'yi kilitler; yenisini yazabilmek icin once kapat
tasklist /fi "imagename eq Filemon.exe" | find /i "Filemon.exe" >nul && (
  echo Calisan Filemon kapatiliyor...
  taskkill /im Filemon.exe /f >nul
  timeout /t 1 /nobreak >nul
)
dotnet publish src\Filemon\Filemon.csproj -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true -o publish
if errorlevel 1 (
  echo.
  echo Derleme basarisiz.
  pause
  exit /b 1
)
echo.
echo Hazir: %CD%\publish\Filemon.exe
echo Calistirmak icin: start "" "%CD%\publish\Filemon.exe"
pause
