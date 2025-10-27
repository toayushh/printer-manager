@echo off
echo ========================================
echo Creating Distribution Package
echo Using existing build from publish\fast_sc
echo ========================================
echo.

REM Check if publish exists
if not exist "publish\fast_sc\PrinterManager.UI.exe" (
    echo ERROR: Application not found!
    echo Expected: publish\fast_sc\PrinterManager.UI.exe
    echo.
    pause
    exit /b 1
)

REM Create distribution folder
set DIST_FOLDER=PrinterManager_ReadyToShare
if exist "%DIST_FOLDER%" (
    echo Cleaning previous distribution...
    rmdir /s /q "%DIST_FOLDER%"
)

mkdir "%DIST_FOLDER%"

echo.
echo Copying files...
echo.

REM Copy main application
copy "publish\fast_sc\PrinterManager.UI.exe" "%DIST_FOLDER%\" >nul
echo [OK] PrinterManager.UI.exe (113 MB - includes .NET runtime)

REM Copy service installation scripts if they exist
if exist "INSTALL_SERVICE.bat" (
    copy "INSTALL_SERVICE.bat" "%DIST_FOLDER%\" >nul
    echo [OK] INSTALL_SERVICE.bat
)
if exist "START_SERVICE.bat" (
    copy "START_SERVICE.bat" "%DIST_FOLDER%\" >nul
    echo [OK] START_SERVICE.bat
)
if exist "UNINSTALL_SERVICE.bat" (
    copy "UNINSTALL_SERVICE.bat" "%DIST_FOLDER%\" >nul
    echo [OK] UNINSTALL_SERVICE.bat
)

REM Create README
echo Creating README...
(
echo PrinterManager - Professional Printer Management Solution
echo ========================================================
echo.
echo WHAT'S INCLUDED:
echo - PrinterManager.UI.exe ^(Main Application - Self-Contained^)
echo - Service installation scripts ^(optional^)
echo.
echo HOW TO USE:
echo 1. Double-click "PrinterManager.UI.exe" to run the application
echo 2. Navigate through the tabs: Auto Install, Manual Install, Health Check, Hardware Info, About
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
echo - Application: 113 MB ^(includes .NET 8.0 runtime^)
echo - This is normal for self-contained applications
echo.
echo ADVANTAGES:
echo - Works on any Windows 10/11 PC without additional software
echo - No need to download or install .NET Framework
echo - Portable - can run from USB drive or network share
echo - Enterprise-ready deployment
echo.
echo HOW IT WORKS:
echo - The .exe file contains the entire .NET 8.0 runtime
echo - Users can run it immediately without installing anything
echo - No "Download .NET" prompts!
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
    echo You can manually create a ZIP from the folder.
) else (
    echo [OK] %DIST_FOLDER%.zip created
    echo.
    echo ZIP file size:
    powershell -Command "'{0:N2} MB' -f ((Get-Item '%DIST_FOLDER%.zip').Length / 1MB)"
)

echo.
echo ========================================
echo Distribution Package Created Successfully!
echo ========================================
echo.
echo Folder: %DIST_FOLDER%\
echo ZIP File: %DIST_FOLDER%.zip
echo.
echo Main Application: %DIST_FOLDER%\PrinterManager.UI.exe
echo File Size: 113 MB (includes .NET runtime)
echo.
echo ========================================
echo READY TO SHARE!
echo ========================================
echo.
echo Share the ZIP file with users:
echo - They extract it
echo - They double-click PrinterManager.UI.exe
echo - App runs WITHOUT needing to install .NET!
echo.
echo ========================================
echo.

REM Open folder
explorer "%DIST_FOLDER%"

pause
