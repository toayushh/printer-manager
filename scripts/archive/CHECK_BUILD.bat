@echo off
echo ========================================
echo Checking Build Status
echo ========================================
echo.

REM Add dotnet to PATH
set PATH=%PATH%;C:\Program Files\dotnet

echo Checking if EXE exists...
if exist "apps\PrinterManager.UI\bin\Debug\net8.0-windows10.0.22621.0\PrinterManager.UI.exe" (
    echo [OK] EXE file found
    echo Location: apps\PrinterManager.UI\bin\Debug\net8.0-windows10.0.22621.0\PrinterManager.UI.exe
) else (
    echo [ERROR] EXE file NOT found
    echo Expected: apps\PrinterManager.UI\bin\Debug\net8.0-windows10.0.22621.0\PrinterManager.UI.exe
)

echo.
echo Attempting to build...
dotnet build apps\PrinterManager.UI\PrinterManager.UI.csproj --configuration Debug -v detailed

echo.
echo ========================================
echo Build attempt complete
echo ========================================
pause
