@echo off
echo ========================================
echo FINAL BUILD - Fixed All Issues
echo ========================================
echo.

REM Add dotnet to PATH
set PATH=%PATH%;C:\Program Files\dotnet

echo Building UI project...
dotnet build apps\PrinterManager.UI\PrinterManager.UI.csproj --configuration Debug

if errorlevel 1 (
    echo.
    echo BUILD FAILED!
    pause
    exit /b 1
)

echo.
echo ========================================
echo BUILD SUCCESS!
echo ========================================
echo.
echo Finding and starting application...

REM Try different possible paths
set EXE1=apps\PrinterManager.UI\bin\Debug\net8.0-windows10.0.22621.0\PrinterManager.UI.exe
set EXE2=apps\PrinterManager.UI\bin\x64\Debug\net8.0-windows10.0.22621.0\PrinterManager.UI.exe

if exist "%EXE1%" (
    echo [FOUND] %EXE1%
    start "" "%EXE1%"
    goto :success
)

if exist "%EXE2%" (
    echo [FOUND] %EXE2%
    start "" "%EXE2%"
    goto :success
)

echo [SEARCHING] Looking for EXE...
for /r apps\PrinterManager.UI\bin %%f in (PrinterManager.UI.exe) do (
    if exist "%%f" (
        echo [FOUND] %%f
        start "" "%%f"
        goto :success
    )
)

echo [ERROR] Cannot find EXE!
pause
exit /b 1

:success
echo.
echo Application started!
echo.
echo TEST:
echo 1. Health Check - Shows button FIRST
echo 2. Click button - 15-17 sec scan
echo 3. Then shows results
echo 4. About - NO popups
echo.
pause
