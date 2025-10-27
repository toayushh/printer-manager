@echo off
echo ========================================
echo Creating Distribution Package
echo ========================================
echo.

REM Check if publish exists
if not exist "publish\self_contained\UI\PrinterManager.UI.exe" (
    echo ERROR: Application not published yet!
    echo Please run PUBLISH_SELF_CONTAINED.bat first.
    echo.
    pause
    exit /b 1
)

REM Create distribution folder
set DIST_FOLDER=PrinterManager_SelfContained_Distribution
if exist "%DIST_FOLDER%" (
    echo Cleaning previous distribution...
    rmdir /s /q "%DIST_FOLDER%"
)

mkdir "%DIST_FOLDER%"

echo.
echo Copying files...
echo.

REM Copy main application
copy "publish\self_contained\UI\PrinterManager.UI.exe" "%DIST_FOLDER%\" >nul
echo [OK] PrinterManager.UI.exe

REM Copy service if exists
if exist "publish\self_contained\Service\PrinterManager.Service.exe" (
    copy "publish\self_contained\Service\PrinterManager.Service.exe" "%DIST_FOLDER%\" >nul
    echo [OK] PrinterManager.Service.exe
)

REM Copy service installation scripts
if exist "INSTALL_SERVICE.bat" copy "INSTALL_SERVICE.bat" "%DIST_FOLDER%\" >nul
if exist "START_SERVICE.bat" copy "START_SERVICE.bat" "%DIST_FOLDER%\" >nul
if exist "UNINSTALL_SERVICE.bat" copy "UNINSTALL_SERVICE.bat" "%DIST_FOLDER%\" >nul

REM Create README
echo Creating README...
(
echo PrinterManager - Professional Printer Management Solution
echo ========================================================
echo.
echo WHAT'S INCLUDED:
echo - PrinterManager.UI.exe ^(Main Application - Self-Contained^)
echo - Service installation scripts ^(if background service is needed^)
echo.
echo HOW TO USE:
echo 1. Double-click "PrinterManager.UI.exe" to run the application
echo 2. Navigate through the tabs: Auto Install, Manual Install, Health Check, Hardware Info, About
echo 3. The "Open Support Center" button in the About page provides contact information
echo.
echo FEATURES:
echo - Automatic network printer discovery
echo - Smart driver installation and management  
echo - Real-time health monitoring and diagnostics
echo - Comprehensive hardware information display
echo - Professional printer management solution
echo.
echo SERVICE SETUP ^(Optional^):
echo If you need the background Windows Service for advanced features:
echo 1. Run "INSTALL_SERVICE.bat" as Administrator
echo 2. Run "START_SERVICE.bat" as Administrator
echo 3. To remove later: Run "UNINSTALL_SERVICE.bat" as Administrator
echo.
echo SUPPORT:
echo - Email: support@doradoimpex.com
echo - Phone: +1 ^(555^) 123-4567
echo - Hours: Mon-Fri 9AM-6PM EST
echo.
echo SYSTEM REQUIREMENTS:
echo - Windows 10/11 ^(64-bit^)
echo - NO .NET INSTALLATION REQUIRED!
echo - This is a self-contained application with all dependencies included
echo.
echo FILE SIZE:
echo - Application: ~80-100 MB ^(includes .NET 8.0 runtime^)
echo - This is normal for self-contained applications
echo.
echo ADVANTAGES:
echo - Works on any Windows 10/11 PC without additional software
echo - No need to download or install .NET Framework
echo - Portable - can run from USB drive or network share
echo - Enterprise-ready deployment
echo.
echo ^© 2025 DoradoImpex. All rights reserved.
) > "%DIST_FOLDER%\README.txt"

echo [OK] README.txt

echo.
echo Creating ZIP archive...
echo.

REM Create ZIP using PowerShell
powershell -Command "Compress-Archive -Path '%DIST_FOLDER%\*' -DestinationPath '%DIST_FOLDER%.zip' -Force"

if errorlevel 1 (
    echo WARNING: Could not create ZIP file
) else (
    echo [OK] %DIST_FOLDER%.zip created
)

echo.
echo ========================================
echo Distribution Package Created!
echo ========================================
echo.
echo Folder: %DIST_FOLDER%\
echo ZIP File: %DIST_FOLDER%.zip
echo.
echo Main Application: %DIST_FOLDER%\PrinterManager.UI.exe
echo.
echo You can now share this folder or ZIP file with users.
echo Users do NOT need to install .NET Runtime!
echo ========================================
echo.

REM Open folder
explorer "%DIST_FOLDER%"

pause
