@echo off
echo ========================================
echo Running PrinterManager Application
echo ========================================
echo.

REM Add dotnet to PATH
set PATH=%PATH%;C:\Program Files\dotnet

REM Close any existing instances
echo Closing any existing instances...
taskkill /F /IM PrinterManager.UI.exe 2>nul
timeout /t 1 /nobreak >nul

REM Build first (quick check)
echo Building project...
dotnet build apps\PrinterManager.UI\PrinterManager.UI.csproj --configuration Debug --no-restore

echo.
echo Starting application...
echo.

REM Run the application
start "" "apps\PrinterManager.UI\bin\Debug\net8.0-windows10.0.22621.0\PrinterManager.UI.exe"

echo Application started!
echo You can close this window.
timeout /t 3
