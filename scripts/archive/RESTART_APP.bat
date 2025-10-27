@echo off
echo ========================================
echo Restarting PrinterManager Application
echo ========================================
echo.

echo Closing existing application...
taskkill /F /IM PrinterManager.UI.exe 2>nul

echo Waiting for cleanup...
timeout /t 2 /nobreak >nul

echo Starting application...
start "" "apps\PrinterManager.UI\bin\x64\Debug\net8.0-windows10.0.22621.0\PrinterManager.UI.exe"

echo.
echo Application restarted!
echo Check the bottom-left corner for service status.
echo You should see a GREEN dot saying "Service Connected"
echo.
pause

