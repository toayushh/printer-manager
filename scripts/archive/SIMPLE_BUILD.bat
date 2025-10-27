@echo off
echo ========================================
echo Simple Build and Run
echo ========================================
echo.

REM Add dotnet to PATH
set PATH=%PATH%;C:\Program Files\dotnet

echo Step 1: Building UI project only...
dotnet build apps\PrinterManager.UI\PrinterManager.UI.csproj --configuration Debug

if errorlevel 1 (
    echo.
    echo ========================================
    echo BUILD FAILED - See errors above
    echo ========================================
    pause
    exit /b 1
)

echo.
echo Step 2: Checking if EXE exists...
set EXE_PATH=apps\PrinterManager.UI\bin\Debug\net8.0-windows10.0.22621.0\PrinterManager.UI.exe

if not exist "%EXE_PATH%" (
    echo [ERROR] EXE not found at: %EXE_PATH%
    echo.
    echo Checking what's in the bin folder...
    dir /s /b apps\PrinterManager.UI\bin\*.exe
    pause
    exit /b 1
)

echo [OK] EXE found: %EXE_PATH%
echo.
echo Step 3: Running application...
start "" "%EXE_PATH%"

echo.
echo ========================================
echo Application started!
echo ========================================
echo.
echo If app doesn't open, check for errors above.
pause
