@echo off
echo ========================================
echo Uninstalling PrinterManager Service
echo ========================================
echo.

REM Check for admin rights
net session >nul 2>&1
if %errorLevel% neq 0 (
    echo ERROR: This script requires Administrator privileges.
    echo Please right-click and select "Run as administrator"
    pause
    exit /b 1
)

echo Stopping service...
sc.exe stop PrinterManagerService

timeout /t 2 /nobreak >nul

echo Deleting service...
sc.exe delete PrinterManagerService

if %ERRORLEVEL% equ 0 (
    echo.
    echo ========================================
    echo Service Uninstalled Successfully!
    echo ========================================
) else (
    echo.
    echo Failed to uninstall service or service not found.
)

echo.
pause
