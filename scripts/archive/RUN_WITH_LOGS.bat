@echo off
echo ========================================
echo Running Application with Error Logging
echo ========================================
echo.

set EXE_PATH=apps\PrinterManager.UI\bin\Debug\net8.0-windows10.0.22621.0\PrinterManager.UI.exe

if not exist "%EXE_PATH%" (
    echo [ERROR] EXE not found at: %EXE_PATH%
    pause
    exit /b 1
)

echo [OK] EXE found
echo.
echo Starting application...
echo If it crashes, you'll see the error below.
echo.

REM Run the application and wait for it
"%EXE_PATH%"

echo.
echo Application closed or crashed.
echo Exit code: %ERRORLEVEL%
echo.
pause
