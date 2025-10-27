# PrinterManager Service Installation Script
# Run this in PowerShell as Administrator

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Installing PrinterManager Service" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Check for admin rights
$isAdmin = ([Security.Principal.WindowsPrincipal] [Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)

if (-not $isAdmin) {
    Write-Host "ERROR: This script requires Administrator privileges." -ForegroundColor Red
    Write-Host ""
    Write-Host "Please run PowerShell as Administrator:" -ForegroundColor Yellow
    Write-Host "1. Press Win + X" -ForegroundColor Yellow
    Write-Host "2. Click 'Windows PowerShell (Admin)'" -ForegroundColor Yellow
    Write-Host "3. Navigate to this directory" -ForegroundColor Yellow
    Write-Host "4. Run: .\Install-Service.ps1" -ForegroundColor Yellow
    Write-Host ""
    Read-Host "Press Enter to exit"
    exit 1
}

# Add dotnet to PATH
$env:Path += ";C:\Program Files\dotnet"

# Build the service
Write-Host "[1/4] Building service..." -ForegroundColor Green
dotnet build services\PrinterManager.Service\PrinterManager.Service.csproj --configuration Debug

if ($LASTEXITCODE -ne 0) {
    Write-Host "Build failed!" -ForegroundColor Red
    Read-Host "Press Enter to exit"
    exit 1
}

# Get service executable path
$servicePath = Join-Path $PSScriptRoot "services\PrinterManager.Service\bin\x64\Debug\net8.0-windows10.0.22621.0\PrinterManager.Service.exe"
$servicePath = Resolve-Path $servicePath

Write-Host ""
Write-Host "[2/4] Service executable: $servicePath" -ForegroundColor Green

# Check if service already exists
$existingService = Get-Service -Name "PrinterManagerService" -ErrorAction SilentlyContinue

if ($existingService) {
    Write-Host ""
    Write-Host "Service already exists. Removing..." -ForegroundColor Yellow
    
    if ($existingService.Status -eq 'Running') {
        Write-Host "Stopping service..." -ForegroundColor Yellow
        Stop-Service -Name "PrinterManagerService" -Force
        Start-Sleep -Seconds 2
    }
    
    sc.exe delete PrinterManagerService
    Start-Sleep -Seconds 2
}

# Create the service
Write-Host ""
Write-Host "[3/4] Creating Windows Service..." -ForegroundColor Green
sc.exe create PrinterManagerService binPath="$servicePath" start=auto DisplayName="PrinterManager Service"

if ($LASTEXITCODE -ne 0) {
    Write-Host "Failed to create service!" -ForegroundColor Red
    Read-Host "Press Enter to exit"
    exit 1
}

# Start the service
Write-Host ""
Write-Host "[4/4] Starting service..." -ForegroundColor Green
sc.exe start PrinterManagerService

if ($LASTEXITCODE -ne 0) {
    Write-Host "Failed to start service!" -ForegroundColor Red
    Write-Host "Check Event Viewer for details." -ForegroundColor Yellow
    Read-Host "Press Enter to exit"
    exit 1
}

# Verify service is running
Start-Sleep -Seconds 2
$service = Get-Service -Name "PrinterManagerService" -ErrorAction SilentlyContinue

Write-Host ""
Write-Host "========================================" -ForegroundColor Green
Write-Host "Service Installed Successfully!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Green
Write-Host ""
Write-Host "Service Name: PrinterManagerService" -ForegroundColor Cyan
Write-Host "Status: $($service.Status)" -ForegroundColor Cyan
Write-Host "Start Type: Automatic" -ForegroundColor Cyan
Write-Host ""
Write-Host "Management Commands:" -ForegroundColor Yellow
Write-Host "  Check status:  sc.exe query PrinterManagerService" -ForegroundColor White
Write-Host "  Stop service:  sc.exe stop PrinterManagerService" -ForegroundColor White
Write-Host "  Start service: sc.exe start PrinterManagerService" -ForegroundColor White
Write-Host "  Uninstall:     sc.exe delete PrinterManagerService" -ForegroundColor White
Write-Host ""
Write-Host "Logs location: C:\ProgramData\PrinterManager\Logs\" -ForegroundColor Cyan
Write-Host ""
Write-Host "You can now run the UI application and test printer installation!" -ForegroundColor Green
Write-Host ""
Read-Host "Press Enter to exit"
