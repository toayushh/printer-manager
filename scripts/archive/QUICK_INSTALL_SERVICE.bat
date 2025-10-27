@echo off
echo.
echo ============================================
echo   Quick Service Installer
echo ============================================
echo.
echo This will install the PrinterManager Service
echo.

REM Check for admin
net session >nul 2>&1
if %errorLevel% neq 0 (
    echo [ERROR] Administrator privileges required!
    echo.
    echo Right-click this file and select "Run as Administrator"
    echo.
    pause
    exit /b 1
)

cd /d "%~dp0"

echo [1/3] Building service...
dotnet build services\PrinterManager.Service\PrinterManager.Service.csproj -c Debug -v quiet

echo [2/3] Removing old service (if exists)...
sc stop "PrinterManager Service" >nul 2>&1
timeout /t 1 /nobreak >nul
sc delete "PrinterManager Service" >nul 2>&1
timeout /t 1 /nobreak >nul

echo [3/3] Installing new service...
sc create "PrinterManager Service" binPath= "%~dp0services\PrinterManager.Service\bin\Debug\net8.0-windows10.0.22621.0\PrinterManager.Service.exe" start= auto DisplayName= "PrinterManager Service" >nul

echo.
echo Starting service...
sc start "PrinterManager Service" >nul

timeout /t 2 /nobreak >nul

sc query "PrinterManager Service" | find "RUNNING" >nul
if %errorLevel% equ 0 (
    echo.
    echo ============================================
    echo   SUCCESS! Service is running
    echo ============================================
    echo.
) else (
    echo.
    echo [WARNING] Service installed but may not be running
    echo Check: sc query "PrinterManager Service"
    echo.
)

pause
