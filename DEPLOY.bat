@echo off
echo ========================================
echo  PrinterManager Deployment Script
echo  DoradoImpex - Professional Printer Management
echo ========================================
echo.

cd apps\PrinterManager.UI

echo [1/3] Cleaning previous builds...
dotnet clean -c Release
if exist "bin\Release\net8.0-windows\win-x64\publish" rmdir /s /q "bin\Release\net8.0-windows\win-x64\publish"

echo.
echo [2/3] Building Release version...
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:PublishReadyToRun=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true

echo.
echo [3/3] Creating deployment package...
if not exist "..\..\Deploy" mkdir "..\..\Deploy"
copy "bin\Release\net8.0-windows\win-x64\publish\PrinterManager.UI.exe" "..\..\Deploy\PrinterManager.exe"

echo.
echo ========================================
echo  DEPLOYMENT COMPLETE!
echo ========================================
echo.
echo Your executable is ready at:
echo %CD%\..\..\Deploy\PrinterManager.exe
echo.
echo File size: 
dir "..\..\Deploy\PrinterManager.exe" | find "PrinterManager.exe"
echo.
echo You can now distribute this single EXE file!
echo.
pause
