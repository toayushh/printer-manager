@echo off
echo.
echo ==========================================
echo   DoradoImpex Logo Installation Checker
echo ==========================================
echo.

set LOGO_PATH=apps\PrinterManager.UI\Assets\doradoimpex-logo.png

if exist "%LOGO_PATH%" (
    echo [SUCCESS] Logo file found!
    echo Location: %LOGO_PATH%
    echo.
    dir "%LOGO_PATH%"
    echo.
    echo You can now proceed to build the application.
    echo Run: BUILD.bat
) else (
    echo [MISSING] Logo file NOT found!
    echo.
    echo Expected location:
    echo %CD%\%LOGO_PATH%
    echo.
    echo ==========================================
    echo   How to Save the Logo:
    echo ==========================================
    echo.
    echo 1. Find the DoradoImpex logo image in your chat
    echo 2. Right-click on the image
    echo 3. Select "Save As..." or "Save Image As..."
    echo 4. Navigate to:
    echo    %CD%\apps\PrinterManager.UI\Assets
    echo.
    echo 5. Save the file as: doradoimpex-logo.png
    echo    (all lowercase, exactly this name)
    echo.
    echo 6. Run this script again to verify
    echo.
)

echo.
pause

