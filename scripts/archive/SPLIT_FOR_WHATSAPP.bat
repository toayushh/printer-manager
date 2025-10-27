@echo off
echo ========================================
echo Split File for WhatsApp
echo Creating 50 MB parts
echo ========================================
echo.

if not exist "PrinterManager_ReadyToShare.zip" (
    echo ERROR: ZIP file not found!
    pause
    exit /b 1
)

echo Installing 7-Zip if needed...
echo (You may need to install 7-Zip manually if this fails)
echo.

REM Check if 7-Zip is installed
where 7z >nul 2>&1
if errorlevel 1 (
    echo ERROR: 7-Zip not found!
    echo.
    echo Please install 7-Zip from: https://www.7-zip.org/
    echo Or use cloud storage instead (recommended)
    echo.
    pause
    exit /b 1
)

REM Create output folder
if not exist "WhatsApp_Parts" mkdir "WhatsApp_Parts"

echo Splitting file into 50 MB parts...
echo.

7z a -v50m "WhatsApp_Parts\PrinterManager.7z" "PrinterManager_ReadyToShare\*"

echo.
echo ========================================
echo File Split Complete!
echo ========================================
echo.
echo Location: WhatsApp_Parts\
echo.
echo Send ALL parts to the user via WhatsApp:
echo - PrinterManager.7z.001
echo - PrinterManager.7z.002
echo - PrinterManager.7z.003
echo - etc.
echo.
echo User needs to:
echo 1. Download ALL parts to same folder
echo 2. Install 7-Zip
echo 3. Right-click PrinterManager.7z.001
echo 4. Extract
echo.
echo NOTE: This is complicated for users!
echo Cloud storage is much easier!
echo ========================================
pause
