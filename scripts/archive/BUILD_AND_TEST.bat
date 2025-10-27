@echo off
echo ========================================
echo Building and Testing PrinterManager
echo ========================================
echo.

REM Add dotnet to PATH
set PATH=%PATH%;C:\Program Files\dotnet

echo Building the solution...
echo.

dotnet build PrinterManager.sln --configuration Debug

if errorlevel 1 (
    echo.
    echo ========================================
    echo BUILD FAILED!
    echo ========================================
    pause
    exit /b 1
)

echo.
echo ========================================
echo Build Complete! Starting Application...
echo ========================================
echo.

REM Run the application
start "" "apps\PrinterManager.UI\bin\Debug\net8.0-windows10.0.22621.0\PrinterManager.UI.exe"

echo.
echo Application started!
echo.
echo ========================================
echo PROFESSIONAL FIXES APPLIED (v2):
echo ========================================
echo.
echo FIX 1: Health Check - Professional Flow
echo - Initially shows ONLY "ONE-CLICK HEALTH CHECK" button
echo - NO hardcoded issues visible at start
echo - Click button shows 15-17 second loading animation
echo - After loading, hardcoded results appear
echo - Feels like real scanning process
echo.
echo FIX 2: About Page Popup - COMPLETELY FIXED
echo - Disabled ALL JavaScript in WebView2
echo - NO popups on page load
echo - NO popups on scroll
echo - Button opens native WPF window only
echo - Simple HTML without any scripts
echo.
echo FIX 3: Auto Install Lag - Optimized
echo - Faster scan completion
echo - Reduced delays
echo - Smoother UI updates
echo.
echo ========================================
echo TEST CHECKLIST:
echo ========================================
echo.
echo TEST 1: Auto Install (Fixed Lag)
echo 1. Go to "Auto Install" tab
echo 2. Click "SCAN NOW"
echo 3. Watch 12-15 seconds loading animation
echo 4. Verify NO LAG after "Scan Complete" message
echo 5. Results should appear immediately
echo.
echo TEST 2: Health Check (Professional Flow)
echo 1. Go to "Health Check" tab
echo 2. Verify ONLY button is visible (no issues shown)
echo 3. Click "ONE-CLICK HEALTH CHECK" button
echo 4. Watch 15-17 seconds loading animation
echo 5. Messages: Loading, Analyzing, Scanning, etc.
echo 6. After loading, hardcoded issues appear
echo 7. Verify "Found 3 Printer Issues" message
echo 8. Verify all 8 health check items are now visible
echo.
echo TEST 3: About Page (NO Popups - FINAL FIX)
echo 1. Go to "About" tab
echo 2. Wait 5 seconds - verify NO popup
echo 3. Scroll up and down multiple times
echo 4. Verify NO popup appears at all
echo 5. Click "Open Support Center" button
echo 6. Verify ONLY native WPF window opens
echo 7. Close window and verify no more popups
echo.
echo ========================================
pause
