@echo off
echo ========================================
echo Finding and Running Application
echo ========================================
echo.

REM Try different possible paths
set EXE1=apps\PrinterManager.UI\bin\Debug\net8.0-windows10.0.22621.0\PrinterManager.UI.exe
set EXE2=apps\PrinterManager.UI\bin\x64\Debug\net8.0-windows10.0.22621.0\PrinterManager.UI.exe
set EXE3=apps\PrinterManager.UI\bin\Debug\net8.0-windows\PrinterManager.UI.exe

echo Checking path 1: %EXE1%
if exist "%EXE1%" (
    echo [FOUND] Running from: %EXE1%
    start "" "%EXE1%"
    goto :success
)

echo Checking path 2: %EXE2%
if exist "%EXE2%" (
    echo [FOUND] Running from: %EXE2%
    start "" "%EXE2%"
    goto :success
)

echo Checking path 3: %EXE3%
if exist "%EXE3%" (
    echo [FOUND] Running from: %EXE3%
    start "" "%EXE3%"
    goto :success
)

echo.
echo [ERROR] Cannot find EXE in any expected location
echo.
echo Searching for PrinterManager.UI.exe...
for /r apps\PrinterManager.UI\bin %%f in (PrinterManager.UI.exe) do (
    if exist "%%f" (
        echo [FOUND] %%f
        start "" "%%f"
        goto :success
    )
)

echo.
echo [ERROR] EXE not found anywhere!
echo Please run FINAL_BUILD_NOW.bat first
pause
exit /b 1

:success
echo.
echo ========================================
echo Application started successfully!
echo ========================================
echo.
echo TEST:
echo 1. Health Check - Button first, then scan
echo 2. About - NO popups
echo.
pause
