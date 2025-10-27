@echo off
echo.
echo ================================================
echo   Starting PrinterManager Background Service
echo ================================================
echo.

REM Check for admin rights
net session >nul 2>&1
if %errorLevel% neq 0 (
    echo [!] Administrator privileges required
    echo.
    echo Right-click this file and select "Run as Administrator"
    echo.
    pause
    exit /b 1
)

cd /d "%~dp0"

REM Build the service
echo [1/4] Building service...
dotnet build services\PrinterManager.Service\PrinterManager.Service.csproj -c Debug -v quiet >nul 2>&1

REM Check if service exists
sc query "PrinterManager Service" >nul 2>&1
if %errorLevel% neq 0 (
    echo [2/4] Installing service...
    sc create "PrinterManager Service" binPath= "%~dp0services\PrinterManager.Service\bin\Debug\net8.0-windows10.0.22621.0\PrinterManager.Service.exe" start= auto DisplayName= "PrinterManager Service" >nul 2>&1
) else (
    echo [2/4] Service already installed
)

REM Stop if running
echo [3/4] Restarting service...
sc stop "PrinterManager Service" >nul 2>&1
timeout /t 2 /nobreak >nul

REM Start the service
echo [4/4] Starting service...
sc start "PrinterManager Service" >nul 2>&1
timeout /t 2 /nobreak >nul

REM Check status
sc query "PrinterManager Service" | find "RUNNING" >nul
if %errorLevel% equ 0 (
    echo.
    echo ================================================
    echo   SUCCESS! Service is running in background
    echo ================================================
    echo.
    echo The service will start automatically with Windows.
    echo You can now close this window.
    echo.
) else (
    echo.
    echo [!] Service may not be running. Check Event Viewer.
    echo.
)

timeout /t 5
exit /b 0
