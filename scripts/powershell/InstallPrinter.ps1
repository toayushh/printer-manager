# ============================================================================
# InstallPrinter.ps1
# 
# Purpose: Complete printer installation workflow
# - Stages driver into Driver Store
# - Creates TCP/IP port
# - Adds printer driver
# - Creates printer queue
#
# This script is IDEMPOTENT - safe to run multiple times
# ============================================================================

param(
    [Parameter(Mandatory=$true)]
    [string]$PortName,          # e.g., "IP_192.168.1.100"
    
    [Parameter(Mandatory=$true)]
    [string]$PrinterIP,         # e.g., "192.168.1.100"
    
    [Parameter(Mandatory=$true)]
    [string]$PrinterName,       # e.g., "Office HP Printer"
    
    [Parameter(Mandatory=$true)]
    [string]$DriverName,        # e.g., "Microsoft IPP Class Driver"
    
    [Parameter(Mandatory=$false)]
    [string]$INFPath = ""       # Optional: Path to OEM INF file
)

# Error handling
$ErrorActionPreference = "Stop"
$ProgressPreference = "SilentlyContinue"

# Log function
function Write-Log {
    param([string]$Message, [string]$Level = "INFO")
    $timestamp = Get-Date -Format "yyyy-MM-dd HH:mm:ss"
    Write-Output "[$timestamp] [$Level] $Message"
}

try {
    Write-Log "=== Starting Printer Installation ==="
    Write-Log "Printer Name: $PrinterName"
    Write-Log "IP Address: $PrinterIP"
    Write-Log "Driver: $DriverName"
    Write-Log "Port: $PortName"

    # ========================================
    # STEP 1: Stage Driver (if INF provided)
    # ========================================
    if ($INFPath -and (Test-Path $INFPath)) {
        Write-Log "Staging driver from INF: $INFPath"
        
        $pnpResult = & pnputil.exe /add-driver "$INFPath" /install
        
        if ($LASTEXITCODE -eq 0) {
            Write-Log "Driver staged successfully" "SUCCESS"
        } else {
            Write-Log "Driver staging failed (exit code: $LASTEXITCODE)" "WARNING"
            Write-Log "Output: $pnpResult" "WARNING"
        }
    } elseif ($INFPath) {
        Write-Log "INF path specified but file not found: $INFPath" "WARNING"
    }

    # ========================================
    # STEP 2: Create TCP/IP Port
    # ========================================
    Write-Log "Checking if port exists: $PortName"
    
    $existingPort = Get-PrinterPort -Name $PortName -ErrorAction SilentlyContinue
    
    if ($existingPort) {
        Write-Log "Port already exists, skipping creation" "INFO"
    } else {
        Write-Log "Creating TCP/IP port: $PortName -> $PrinterIP"
        
        Add-PrinterPort -Name $PortName -PrinterHostAddress $PrinterIP -ErrorAction Stop
        
        Write-Log "Port created successfully" "SUCCESS"
    }

    # ========================================
    # STEP 3: Add Printer Driver
    # ========================================
    Write-Log "Checking if driver exists: $DriverName"
    
    $existingDriver = Get-PrinterDriver -Name $DriverName -ErrorAction SilentlyContinue
    
    if ($existingDriver) {
        Write-Log "Driver already installed, skipping" "INFO"
    } else {
        Write-Log "Adding printer driver: $DriverName"
        
        Add-PrinterDriver -Name $DriverName -ErrorAction Stop
        
        Write-Log "Driver added successfully" "SUCCESS"
    }

    # ========================================
    # STEP 4: Create Printer Queue
    # ========================================
    Write-Log "Checking if printer exists: $PrinterName"
    
    $existingPrinter = Get-Printer -Name $PrinterName -ErrorAction SilentlyContinue
    
    if ($existingPrinter) {
        Write-Log "Printer already exists, skipping creation" "INFO"
        Write-Log "Existing printer status: $($existingPrinter.PrinterStatus)" "INFO"
    } else {
        Write-Log "Creating printer: $PrinterName"
        
        Add-Printer -Name $PrinterName `
                    -DriverName $DriverName `
                    -PortName $PortName `
                    -ErrorAction Stop
        
        Write-Log "Printer created successfully" "SUCCESS"
    }

    # ========================================
    # STEP 5: Verify Installation
    # ========================================
    Write-Log "Verifying installation..."
    
    $printer = Get-Printer -Name $PrinterName -ErrorAction Stop
    
    Write-Log "Printer Status: $($printer.PrinterStatus)"
    Write-Log "Driver Name: $($printer.DriverName)"
    Write-Log "Port Name: $($printer.PortName)"
    
    Write-Log "=== Installation Completed Successfully ===" "SUCCESS"
    
    # Return success result as JSON
    $result = @{
        Success = $true
        Message = "Printer installed successfully"
        PrinterName = $PrinterName
        Status = $printer.PrinterStatus.ToString()
    }
    
    return ($result | ConvertTo-Json -Compress)

} catch {
    Write-Log "ERROR: $($_.Exception.Message)" "ERROR"
    Write-Log "Stack Trace: $($_.ScriptStackTrace)" "ERROR"
    
    # Return error result as JSON
    $result = @{
        Success = $false
        Message = $_.Exception.Message
        ErrorDetails = $_.ScriptStackTrace
    }
    
    return ($result | ConvertTo-Json -Compress)
    
    exit 1
}
