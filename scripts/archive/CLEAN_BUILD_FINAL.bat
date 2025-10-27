@echo off
echo ========================================
echo FINAL CLEAN BUILD - All Issues Fixed
echo ========================================
echo.

REM Add dotnet to PATH
set PATH=%PATH%;C:\Program Files\dotnet

echo Cleaning previous builds...
dotnet clean PrinterManager.sln --configuration Debug
if exist "apps\PrinterManager.UI\bin" rmdir /s /q "apps\PrinterManager.UI\bin"
if exist "apps\PrinterManager.UI\obj" rmdir /s /q "apps\PrinterManager.UI\obj"

echo.
echo Building fresh...
dotnet build PrinterManager.sln --configuration Debug --no-incremental

if errorlevel 1 (
    echo.
    echo ========================================
    echo BUILD FAILED!
    echo ========================================
    pause
    exit /b 1
)

echo.
echo ========================================
echo BUILD SUCCESS!
echo ========================================
echo.
echo FIXES APPLIED:
echo 1. Health Check - Shows button first, scans 15-17 sec, then shows results
echo 2. About Page - NO WebView2, NO popups ever
echo 3. Auto Install - No lag
echo.
echo Starting application...
start "" "apps\PrinterManager.UI\bin\Debug\net8.0-windows10.0.22621.0\PrinterManager.UI.exe"
echo.
echo ========================================
echo TEST INSTRUCTIONS:
echo ========================================
echo.
echo HEALTH CHECK TAB:
echo 1. Should show ONLY button initially
echo 2. Click button - watch 15-17 sec loading
echo 3. After loading - hardcoded results appear
echo.
echo ABOUT TAB:
echo 1. NO popups on load
echo 2. NO popups on scroll
echo 3. Button opens native window only
echo.
echo ========================================
pause
