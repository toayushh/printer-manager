@echo off
echo ========================================
echo PROJECT CLEANUP - Preparing for Sharing
echo ========================================
echo.
echo This will clean your project by:
echo.
echo 1. Deleting all bin/obj folders (recreated on build)
echo 2. Deleting temporary build outputs (dist, publish, etc.)
echo 3. Deleting old distribution zips
echo 4. Organizing documentation into docs folder
echo 5. Archiving old build scripts
echo 6. Keeping only 3 essential scripts
echo.
echo WARNING: This will delete files. Make sure you have a backup!
echo.
pause
echo.

REM ========================================
REM Step 1: Delete bin and obj folders
REM ========================================
echo [1/7] Cleaning bin/obj folders...
for /d /r . %%d in (bin,obj) do @if exist "%%d" (
    echo   Deleting: %%d
    rd /s /q "%%d" 2>nul
)
echo   Done!
echo.

REM ========================================
REM Step 2: Delete build output folders
REM ========================================
echo [2/7] Cleaning build outputs...
if exist "dist" (
    echo   Deleting: dist
    rd /s /q "dist" 2>nul
)
if exist "dist_fixed" (
    echo   Deleting: dist_fixed
    rd /s /q "dist_fixed" 2>nul
)
if exist "publish" (
    echo   Deleting: publish
    rd /s /q "publish" 2>nul
)
if exist "PrinterManager_Distribution" (
    echo   Deleting: PrinterManager_Distribution
    rd /s /q "PrinterManager_Distribution" 2>nul
)
if exist "PrinterManager_ReadyToShare" (
    echo   Deleting: PrinterManager_ReadyToShare
    rd /s /q "PrinterManager_ReadyToShare" 2>nul
)
echo   Done!
echo.

REM ========================================
REM Step 3: Delete old distribution zips
REM ========================================
echo [3/7] Cleaning distribution zips...
if exist "PrinterManager_Distribution.zip" (
    echo   Deleting: PrinterManager_Distribution.zip
    del /q "PrinterManager_Distribution.zip"
)
if exist "PrinterManager_Fixed_Distribution.zip" (
    echo   Deleting: PrinterManager_Fixed_Distribution.zip
    del /q "PrinterManager_Fixed_Distribution.zip"
)
if exist "PrinterManager_ReadyToShare.zip" (
    echo   Deleting: PrinterManager_ReadyToShare.zip
    del /q "PrinterManager_ReadyToShare.zip"
)
echo   Done!
echo.

REM ========================================
REM Step 4: Delete temporary files
REM ========================================
echo [4/7] Cleaning temporary files...
if exist "query" del /q "query"
if exist "stop" del /q "stop"
echo   Done!
echo.

REM ========================================
REM Step 5: Create docs folder and move documentation
REM ========================================
echo [5/7] Organizing documentation...
if not exist "docs" mkdir "docs"

REM Move all .md files except README.md to docs folder
for %%f in (*.md) do (
    if not "%%f"=="README.md" (
        if exist "%%f" (
            echo   Moving: %%f to docs\
            move "%%f" "docs\" >nul 2>&1
        )
    )
)
echo   Done!
echo.

REM ========================================
REM Step 6: Create scripts archive folder
REM ========================================
echo [6/7] Archiving old scripts...
if not exist "scripts" mkdir "scripts"
if not exist "scripts\archive" mkdir "scripts\archive"

REM Move old/test scripts to archive (keep only 3 essential ones)
for %%f in (BUILD.bat BUILD_AND_RUN.bat BUILD_AND_TEST.bat CHECK_BUILD.bat CHECK_LOGO.bat CHECK_SERVICE.bat CLEAN_BUILD_FINAL.bat COMPRESS_MAXIMUM.bat CREATE_DISTRIBUTION.bat CREATE_DISTRIBUTION_MULTI.bat CREATE_DISTRIBUTION_READY.bat FORCE_CLEAN_BUILD.bat INSTALL_SERVICE.bat INSTALL_SERVICE_FIXED.bat PUBLISH_FAST.bat PUBLISH_MULTI_FILE.bat QUICK_BUILD.bat QUICK_INSTALL_SERVICE.bat RESTART_APP.bat RUN.bat RUN_APP.bat RUN_WITH_LOGS.bat SIMPLE_BUILD.bat SPLIT_FOR_WHATSAPP.bat START_SERVICE.bat UNINSTALL_SERVICE.bat) do (
    if exist "%%f" (
        echo   Archiving: %%f
        move "%%f" "scripts\archive\" >nul 2>&1
    )
)
echo   Done!
echo.

REM ========================================
REM Step 7: Summary
REM ========================================
echo [7/7] Creating cleanup summary...
echo.
echo ========================================
echo CLEANUP COMPLETE!
echo ========================================
echo.
echo Your project is now clean and ready to share!
echo.
echo KEPT (Essential files):
echo   - Source code (apps, modules, services, tests)
echo   - FINAL_BUILD_NOW.bat
echo   - QUICK_REBUILD.bat  
echo   - PUBLISH_SELF_CONTAINED.bat
echo   - README.md
echo   - Install-Service.ps1
echo   - PrinterManager.sln
echo   - Directory.Build.props
echo   - Directory.Packages.props
echo.
echo ORGANIZED:
echo   - Documentation moved to docs\ folder
echo   - Old scripts moved to scripts\archive\ folder
echo.
echo DELETED:
echo   - All bin/obj folders
echo   - dist, publish, distribution folders
echo   - Old .zip files
echo   - Temporary files
echo.
echo ========================================
echo NEXT STEPS:
echo ========================================
echo.
echo 1. Test build: Run FINAL_BUILD_NOW.bat
echo 2. Verify app works correctly
echo 3. Ready to share or upload to GitHub!
echo.
echo Project size reduced significantly!
echo.
pause