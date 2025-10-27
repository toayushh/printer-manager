@echo off
echo ========================================
echo Fast Self-Contained Publish
echo ========================================
echo.

REM Add dotnet to PATH
set PATH=%PATH%;C:\Program Files\dotnet

REM Clean previous publish
if exist "publish\fast_sc" (
    echo Cleaning previous publish...
    rmdir /s /q "publish\fast_sc"
)

echo.
echo Publishing with optimized settings...
echo This should be faster (1-3 minutes)
echo.

REM Publish with simpler settings (faster)
dotnet publish apps\PrinterManager.UI\PrinterManager.UI.csproj ^
    -c Release ^
    -r win-x64 ^
    --self-contained true ^
    -o "publish\fast_sc" ^
    /p:PublishSingleFile=true ^
    /p:IncludeNativeLibrariesForSelfExtract=true ^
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
echo Location: publish\fast_sc\PrinterManager.UI.exe
echo.
echo File should be ~80-100 MB
echo.
dir "publish\fast_sc\PrinterManager.UI.exe"
echo.
echo This .exe includes .NET runtime - no installation needed!
echo ========================================
pause
