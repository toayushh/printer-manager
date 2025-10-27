@echo off
echo ========================================
echo Creating Distribution Package (Multi-File)
echo ========================================
echo.

REM Check if publish exists
if not exist "publish\multi_file_sc\PrinterManager.UI.exe" (
    echo ERROR: Application not published yet!
    echo Please run PUBLISH_MULTI_FILE.bat first.
    echo.
    pause
    exit /b 1
)

REM Create distribution folder
set DIST_FOLDER=PrinterManager_Distribution_Final
if exist "%DIST_FOLDER%" (
    echo Cleaning previous distribution...
    rmdir /s /q "%DIST_FOLDER%"
)

mkdir "%DIST_FOLDER%"

echo.
echo Copying all files (this includes .NET runtime)...
echo.

REM Copy entire publish folder
xcopy "publish\multi_file_sc\*" "%DIST_FOLDER%\" /E /I /Y >nul

echo [OK] All files copied (~200 files)

REM Create README
echo Creating README...
(
echo PrinterManager - Professional Printer Management Solution
echo ========================================================
echo.
echo WHAT'S INCLUDED:
echo - PrinterManager.UI.exe ^(Main Application^)
echo - .NET 8.0 Runtime files ^(~200 files in this folder^)
echo - All dependencies included
echo.
echo HOW TO USE:
echo 1. Keep ALL files in this folder together
echo 2. Double-click "PrinterManager.UI.exe" to run
echo 3. DO NOT move the .exe file alone - it needs the other files!
echo.
echo IMPORTANT:
echo - This is a SELF-CONTAINED application
echo - Users do NOT need to install .NET
echo - All files in this folder are required
echo - Distribute the entire folder or ZIP file
echo.
echo DISTRIBUTION OPTIONS:
echo Option 1: Share the entire folder
echo Option 2: Create a ZIP file and share it
echo Option 3: Copy to network share or USB drive
echo.
echo FEATURES:
echo - Automatic network printer discovery
echo - Smart driver installation and management  
echo - Real-time health monitoring and diagnostics
echo - Comprehensive hardware information display
echo.
echo SYSTEM REQUIREMENTS:
echo - Windows 10/11 ^(64-bit^)
echo - NO .NET INSTALLATION REQUIRED!
echo - ~100-120 MB disk space
echo.
echo SUPPORT:
echo - Email: support@doradoimpex.com
echo - Phone: +1 ^(555^) 123-4567
echo.
echo ^© 2025 DoradoImpex. All rights reserved.
) > "%DIST_FOLDER%\README.txt"

echo [OK] README.txt created

echo.
echo Creating ZIP archive...
echo This may take 1-2 minutes...
echo.

REM Create ZIP using PowerShell
powershell -Command "Compress-Archive -Path '%DIST_FOLDER%\*' -DestinationPath '%DIST_FOLDER%.zip' -Force"

if errorlevel 1 (
    echo WARNING: Could not create ZIP file
    echo You can manually ZIP the folder instead.
) else (
    echo [OK] %DIST_FOLDER%.zip created
    
    REM Show ZIP size
    echo.
    echo ZIP file size:
    powershell -Command "'{0:N2} MB' -f ((Get-Item '%DIST_FOLDER%.zip').Length / 1MB)"
)

echo.
echo ========================================
echo Distribution Package Created!
echo ========================================
echo.
echo Folder: %DIST_FOLDER%\
echo ZIP File: %DIST_FOLDER%.zip
echo.
echo IMPORTANT: Users must extract the ENTIRE ZIP
echo The .exe needs all the files in the folder!
echo.
echo ========================================
echo.

REM Open folder
explorer "%DIST_FOLDER%"

pause
