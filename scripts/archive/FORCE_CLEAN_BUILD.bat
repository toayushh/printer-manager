@echo off
echo ========================================
echo FORCE CLEAN BUILD - Removing ALL cache
echo ========================================
echo.

REM Add dotnet to PATH
set PATH=%PATH%;C:\Program Files\dotnet

echo Step 1: Killing any running processes...
taskkill /F /IM PrinterManager.UI.exe 2>nul
timeout /t 2 /nobreak >nul

echo.
echo Step 2: Cleaning solution...
dotnet clean PrinterManager.sln --configuration Debug
dotnet clean PrinterManager.sln --configuration Release

echo.
echo Step 3: Deleting ALL bin and obj folders...
for /d /r . %%d in (bin,obj) do @if exist "%%d" (
    echo Deleting: %%d
    rd /s /q "%%d" 2>nul
)

echo.
echo Step 4: Clearing NuGet cache...
dotnet nuget locals all --clear

echo.
echo Step 5: Restoring packages...
dotnet restore PrinterManager.sln

echo.
echo Step 6: Building fresh...
dotnet build PrinterManager.sln --configuration Debug --no-incremental

if errorlevel 1 (
    echo.
    echo ========================================
    echo BUILD FAILED!
    echo ========================================
    echo.
    echo Check the error above.
    pause
    exit /b 1
)

echo.
echo ========================================
echo BUILD SUCCESS!
echo ========================================
echo.
echo Starting application...
start "" "apps\PrinterManager.UI\bin\Debug\net8.0-windows10.0.22621.0\PrinterManager.UI.exe"

echo.
echo ========================================
echo Application started!
echo.
echo TEST:
echo 1. Health Check - Button first, then scan
echo 2. About - NO popups
echo ========================================
pause
