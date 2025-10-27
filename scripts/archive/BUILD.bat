@echo off
echo ========================================
echo Building PrinterManager Application
echo ========================================
echo.

REM Add dotnet to PATH
set PATH=%PATH%;C:\Program Files\dotnet

REM Build the solution
dotnet build PrinterManager.sln --configuration Debug

echo.
echo ========================================
echo Build Complete!
echo ========================================
pause
