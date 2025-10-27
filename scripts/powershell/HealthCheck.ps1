# ============================================================================
# HealthCheck.ps1
# 
# Purpose: Comprehensive printer health diagnostics
# - Network connectivity test
# - Print spooler service status
# - Queue status and errors
# - Driver version check
# ============================================================================

param(
    [Parameter(Mandatory=$true)]
    [string]$PrinterName
)

$ErrorActionPreference = "Continue"

function Write-Log {
    param([string]$Message, [string]$Level = "INFO")
    $timestamp = Get-Date -Format "yyyy-MM-dd HH:mm:ss"
    Write-Output "[$timestamp] [$Level] $Message"
}

try {
    Write-Log "=== Health Check for: $PrinterName ==="
    
    $issues = @()
    $checks = @()
    
    # Check 1: Printer exists
    $printer = Get-Printer -Name $PrinterName -ErrorAction SilentlyContinue
    if (-not $printer) {
        $issues += "Printer not found"
        $result = @{
            Success = $false
            Message = "Printer not found: $PrinterName"
            Issues = $issues
        }
        return ($result | ConvertTo-Json -Compress)
    }
    
    # Check 2: Print Spooler Service
    $spooler = Get-Service -Name Spooler
    if ($spooler.Status -ne "Running") {
        $issues += "Print Spooler service not running"
    }
    $checks += @{ Name = "Spooler Service"; Status = $spooler.Status.ToString() }
    
    # Check 3: Printer Status
    $printerStatus = $printer.PrinterStatus.ToString()
    if ($printerStatus -ne "Normal") {
        $issues += "Printer status: $printerStatus"
    }
    $checks += @{ Name = "Printer Status"; Status = $printerStatus }
    
    # Check 4: Queue Status
    if ($printer.JobCount -gt 0) {
        $checks += @{ Name = "Jobs in Queue"; Status = $printer.JobCount.ToString() }
    }
    
    # Check 5: Network connectivity (if IP available)
    if ($printer.PortName -match "IP_(.+)") {
        $ip = $Matches[1]
        $pingResult = Test-Connection -ComputerName $ip -Count 1 -Quiet
        if (-not $pingResult) {
            $issues += "Cannot ping printer at $ip"
        }
        $checks += @{ Name = "Network Ping"; Status = if($pingResult){"Success"}else{"Failed"} }
    }
    
    # Check 6: Driver info
    $driver = Get-PrinterDriver -Name $printer.DriverName -ErrorAction SilentlyContinue
    if ($driver) {
        $checks += @{ Name = "Driver"; Status = $driver.Name }
    }
    
    $result = @{
        Success = $true
        IsHealthy = ($issues.Count -eq 0)
        PrinterName = $PrinterName
        Issues = $issues
        Checks = $checks
    }
    
    return ($result | ConvertTo-Json -Compress)
    
} catch {
    $result = @{
        Success = $false
        Message = $_.Exception.Message
    }
    return ($result | ConvertTo-Json -Compress)
}
