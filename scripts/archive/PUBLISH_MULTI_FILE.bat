@echo off
echo ========================================
echo Self-Contained Publish (Multi-File)
echo Faster and More Reliable!
echo ========================================
echo.

REM Add dotnet to PATH
set PATH=%PATH%;C:\Program Files\dotnet

REM Clean previous publish
if exist "publish\multi_file_sc" (
    echo Cleaning previous publish...
    rmdir /s /q "publish\multi_file_sc"
)

echo.
echo Publishing as self-contained (multiple files)...
echo This will be MUCH faster (30-60 seconds)
echo.

REM Publish WITHOUT single file (much faster, no hanging)
dotnet publish apps\PrinterManager.UI\PrinterManager.UI.csproj ^
    -c Release ^
    -r win-x64 ^
    --self-contained true ^
    -o "publish\multi_file_sc" ^
    /p:DebugType=None ^
    /p:DebugSymbols=false

if errorlevel 1 (
    echo.
    echo ERROR: Publish failed!
    pause
    exit /b 1
)

echo.
echo ========================================
echo SUCCESS! Publish Complete!
echo ========================================
echo.
echo Location: publish\multi_file_sc\
echo.
echo Main EXE: publish\multi_file_sc\PrinterManager.UI.exe
echo.
echo NOTE: This folder contains multiple files (~200 files)
echo You need to distribute the ENTIRE folder to users.
echo.
echo The .exe will NOT work without the other files in the folder!
echo.
echo Checking output...
dir "publish\multi_file_sc\PrinterManager.UI.exe"
echo.
echo Total folder size:
powershell -Command "'{0:N2} MB' -f ((Get-ChildItem 'publish\multi_file_sc' -Recurse | Measure-Object -Property Length -Sum).Sum / 1MB)"
echo.
echo ========================================
echo NEXT STEP: Run CREATE_DISTRIBUTION_MULTI.bat
echo ========================================
pause
