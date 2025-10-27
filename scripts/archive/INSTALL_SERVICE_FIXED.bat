@echo off
echo ========================================
echo  Installing PrinterManager Service
echo ========================================
echo.

REM Check for admin rights
net session >nul 2>&1
if %errorLevel% neq 0 (
    echo ERROR: This script requires Administrator privileges.
    echo.
    echo Please right-click this file and select "Run as Administrator"
    echo.
    pause
    exit /b 1
)

echo [1/4] Building the service...
cd /d "%~dp0"
dotnet build services\PrinterManager.Service\PrinterManager.Service.csproj -c Debug

if %errorLevel% neq 0 (
    echo Build failed!
    pause
    exit /b 1
)

echo.
echo [2/4] Checking for existing service...
sc query "PrinterManager Service" >nul 2>&1
if %errorLevel% equ 0 (
    echo Service exists. Stopping and removing...
    sc stop "PrinterManager Service"
    timeout /t 2 /nobreak >nul
    sc delete "PrinterManager Service"
    timeout /t 2 /nobreak >nul
)

echo.
echo [3/4] Installing the service...
set SERVICE_PATH=%~dp0services\PrinterManager.Service\bin\Debug\net8.0-windows10.0.22621.0\PrinterManager.Service.exe
sc create "PrinterManager Service" binPath= "%SERVICE_PATH%" start= auto DisplayName= "PrinterManager Service"

if %errorLevel% neq 0 (
    echo Failed to create service!
    pause
    exit /b 1
)

echo.
echo [4/4] Starting the service...
sc start "PrinterManager Service"

timeout /t 3 /nobreak >nul

echo.
echo ========================================
echo  Service Installed Successfully!
echo ========================================
echo.
echo Service Name: PrinterManager Service
echo Start Type: Automatic
echo.
echo Management Commands:
echo   Check status: sc query "PrinterManager Service"
echo   Stop service: sc stop "PrinterManager Service"
echo   Start service: sc start "PrinterManager Service"
echo.
echo You can now run the UI application!
echo.
pause
