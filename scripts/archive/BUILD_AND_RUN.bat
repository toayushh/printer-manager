@echo off
echo ========================================
echo PrinterManager - Build and Run
echo ========================================
echo.

REM Add dotnet to PATH
set PATH=%PATH%;C:\Program Files\dotnet

REM Close any existing instances
echo Closing any existing instances...
taskkill /F /IM PrinterManager.UI.exe 2>nul
timeout /t 1 /nobreak >nul

REM Build the solution
echo [1/2] Building solution...
dotnet build PrinterManager.sln --configuration Debug

if %ERRORLEVEL% NEQ 0 (
    echo.
    echo ========================================
    echo BUILD FAILED!
    echo ========================================
    pause
    exit /b 1
)

echo.
echo [2/2] Starting application...
echo.

REM Run the application
start "" "apps\PrinterManager.UI\bin\Debug\net8.0-windows10.0.22621.0\PrinterManager.UI.exe"

echo.
echo ========================================
echo Application Started Successfully!
echo ========================================
echo.
echo The application window should appear shortly.
echo You can close this window now.
timeout /t 5
