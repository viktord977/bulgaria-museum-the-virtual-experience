@echo off
setlocal
cd /d "%~dp0"
set "UNITY=C:\Program Files\Unity\Hub\Editor\6000.2.14f1\Editor\Unity.exe"
if not "%~1"=="" set "UNITY=%~1"
if not exist "%UNITY%" (
  echo Unity 6000.2.14f1 was not found. Pass the full path to Unity.exe as the first argument.
  pause
  exit /b 1
)
echo Building. This can take a long time...
"%UNITY%" -batchmode -quit -projectPath "%CD%" -buildTarget Win64 -executeMethod BuildWindows.Build -logFile build.log
if errorlevel 1 (
  echo Build failed. See build.log
  pause
  exit /b 1
)
powershell -NoProfile -Command "Compress-Archive -Path 'Build\Windows\*' -DestinationPath 'Build\BulgariaVirtualMuseum-Windows.zip' -Force"
echo Done: Build\BulgariaVirtualMuseum-Windows.zip
pause
