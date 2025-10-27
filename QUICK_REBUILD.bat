@echo off
echo ========================================
echo Quick Rebuild
echo ========================================
echo.

REM Add dotnet to PATH
set PATH=%PATH%;C:\Program Files\dotnet

echo Building...
dotnet build apps\PrinterManager.UI\PrinterManager.UI.csproj --configuration Debug --no-incremental

if errorlevel 1 (
    echo BUILD FAILED!
    pause
    exit /b 1
)

echo.
echo Finding and starting application...

for /r apps\PrinterManager.UI\bin %%f in (PrinterManager.UI.exe) do (
    if exist "%%f" (
        echo [FOUND] %%f
        start "" "%%f"
        goto :done
    )
)

:done
echo.
echo ========================================
echo DONE! App should be running.
echo ========================================
echo.
echo NOW YOU CAN:
echo 1. Scroll down in Health Check results
echo 2. See all 8 health check items
echo 3. Test About page - NO popups
echo.
pause
