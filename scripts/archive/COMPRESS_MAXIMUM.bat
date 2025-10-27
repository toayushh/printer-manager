@echo off
echo ========================================
echo Maximum Compression for Distribution
echo ========================================
echo.

if not exist "PrinterManager_ReadyToShare\PrinterManager.UI.exe" (
    echo ERROR: Distribution folder not found!
    echo Please run CREATE_DISTRIBUTION_READY.bat first.
    pause
    exit /b 1
)

echo Creating highly compressed ZIP file...
echo This may take 1-2 minutes...
echo.

REM Delete old ZIP if exists
if exist "PrinterManager_ReadyToShare_Compressed.zip" (
    del "PrinterManager_ReadyToShare_Compressed.zip"
)

REM Create ZIP with maximum compression using PowerShell
powershell -Command "Compress-Archive -Path 'PrinterManager_ReadyToShare\*' -DestinationPath 'PrinterManager_ReadyToShare_Compressed.zip' -CompressionLevel Optimal -Force"

if errorlevel 1 (
    echo ERROR: Compression failed!
    pause
    exit /b 1
)

echo.
echo ========================================
echo Compression Complete!
echo ========================================
echo.

echo Original ZIP: PrinterManager_ReadyToShare.zip
powershell -Command "if (Test-Path 'PrinterManager_ReadyToShare.zip') { '{0:N2} MB' -f ((Get-Item 'PrinterManager_ReadyToShare.zip').Length / 1MB) }"

echo.
echo Compressed ZIP: PrinterManager_ReadyToShare_Compressed.zip
powershell -Command "'{0:N2} MB' -f ((Get-Item 'PrinterManager_ReadyToShare_Compressed.zip').Length / 1MB)"

echo.
echo ========================================
echo Recommendation: Use cloud storage instead!
echo ========================================
echo.
echo WhatsApp is not ideal for 100+ MB files.
echo.
echo Better options:
echo 1. Google Drive - Upload and share link
echo 2. WeTransfer - https://wetransfer.com
echo 3. OneDrive - Upload and share link
echo.
pause
