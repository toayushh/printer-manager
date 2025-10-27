@echo off
echo ========================================
echo Publishing PrinterManager (Self-Contained)
echo No .NET Runtime Required for End Users!
echo ========================================
echo.

REM Add dotnet to PATH
set PATH=%PATH%;C:\Program Files\dotnet

REM Clean previous publish
if exist "publish\self_contained" (
    echo Cleaning previous publish...
    rmdir /s /q "publish\self_contained"
)

echo.
echo Publishing UI Application (Self-Contained Single File)...
echo This will take a few minutes...
echo.

dotnet publish apps\PrinterManager.UI\PrinterManager.UI.csproj ^
    --configuration Release ^
    --runtime win-x64 ^
    --self-contained true ^
    --output "publish\self_contained\UI" ^
    /p:PublishSingleFile=true ^
    /p:IncludeNativeLibrariesForSelfExtract=true ^
    /p:EnableCompressionInSingleFile=true ^
    /p:PublishReadyToRun=true ^
    /p:DebugType=None ^
    /p:DebugSymbols=false

if errorlevel 1 (
    echo.
    echo ========================================
    echo ERROR: Publish failed!
    echo ========================================
    pause
    exit /b 1
)

echo.
echo Publishing Windows Service (Self-Contained)...
echo.

dotnet publish services\PrinterManager.Service\PrinterManager.Service.csproj ^
    --configuration Release ^
    --runtime win-x64 ^
    --self-contained true ^
    --output "publish\self_contained\Service" ^
    /p:PublishSingleFile=true ^
    /p:IncludeNativeLibrariesForSelfExtract=true ^
    /p:EnableCompressionInSingleFile=true ^
    /p:PublishReadyToRun=true ^
    /p:DebugType=None ^
    /p:DebugSymbols=false

if errorlevel 1 (
    echo.
    echo ========================================
    echo WARNING: Service publish failed (may not exist)
    echo ========================================
)

echo.
echo ========================================
echo Publish Complete!
echo ========================================
echo.
echo Output Location: publish\self_contained\
echo.
echo UI Application: publish\self_contained\UI\PrinterManager.UI.exe
echo Windows Service: publish\self_contained\Service\PrinterManager.Service.exe
echo.
echo File Size: ~80-100 MB (includes .NET runtime)
echo.
echo IMPORTANT: Users do NOT need to install .NET!
echo ========================================
pause
