@echo off
echo ========================================
echo Installing PrinterManager Service
echo ========================================
echo.
echo This script must be run as Administrator!
echo.

REM Check for admin rights
net session >nul 2>&1
if %errorLevel% neq 0 (
    echo ERROR: This script requires Administrator privileges.
    echo Please right-click and select "Run as administrator"
    pause
    exit /b 1
)

REM Add dotnet to PATH
set PATH=%PATH%;C:\Program Files\dotnet

REM Build the service first
echo [1/3] Building service...
dotnet build services\PrinterManager.Service\PrinterManager.Service.csproj --configuration Debug

if %ERRORLEVEL% NEQ 0 (
    echo Build failed!
    pause
    exit /b 1
)

REM Get the service executable path
set SERVICE_PATH=%CD%\services\PrinterManager.Service\bin\x64\Debug\net8.0-windows10.0.22621.0\PrinterManager.Service.exe

echo.
echo [2/3] Installing Windows Service...
echo Service Path: %SERVICE_PATH%

REM Stop and delete existing service if it exists
sc.exe query PrinterManagerService >nul 2>&1
if %errorLevel% equ 0 (
    echo Stopping existing service...
    sc.exe stop PrinterManagerService
    timeout /t 2 /nobreak >nul
    echo Deleting existing service...
    sc.exe delete PrinterManagerService
    timeout /t 2 /nobreak >nul
)

REM Create the service
sc.exe create PrinterManagerService binPath="%SERVICE_PATH%" start=auto DisplayName="PrinterManager Service"

if %ERRORLEVEL% NEQ 0 (
    echo Failed to create service!
    pause
    exit /b 1
)

echo.
echo [3/3] Starting service...
sc.exe start PrinterManagerService

if %ERRORLEVEL% NEQ 0 (
    echo Failed to start service!
    echo Check Windows Event Viewer for details.
    pause
    exit /b 1
)

echo.
echo ========================================
echo Service Installed Successfully!
echo ========================================
echo.
echo Service Name: PrinterManagerService
echo Status: Running
echo.
echo To check status: sc.exe query PrinterManagerService
echo To stop: sc.exe stop PrinterManagerService
echo To uninstall: sc.exe delete PrinterManagerService
echo.
pause
