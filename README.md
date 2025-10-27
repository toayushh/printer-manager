# PrinterManager - Windows Printer Management Solution

A modern Windows desktop application for discovering, installing, updating, and managing network printers with enterprise-grade reliability.

## 🏗️ Project Structure

```
PrinterManager/
│
├── 📄 PrinterManager.sln              # Main solution file
├── 📄 Directory.Build.props           # Shared build configuration
├── 📄 Directory.Packages.props        # Centralized NuGet package versions
│
├── 📁 apps/                           # User-facing applications
│   └── PrinterManager.UI/             # WinUI 3 Desktop App (main interface)
│
├── 📁 services/                       # Background services
│   └── PrinterManager.Service/        # Elevated Windows Service for privileged operations
│
├── 📁 modules/                        # Reusable business logic modules
│   ├── Discovery/                     # Network printer discovery (WSD/IPP)
│   ├── Drivers/                       # Driver staging and management
│   ├── Spooler/                       # Print spooler operations
│   ├── Health/                        # Printer health monitoring
│   └── Logging/                       # Centralized logging infrastructure
│
├── 📁 scripts/                        # Automation scripts
│   └── powershell/                    # PowerShell scripts for printer operations
│
├── 📁 install/                        # Packaging and deployment
│   └── msix/                          # MSIX packaging configuration
│
└── 📁 tests/                          # Unit and integration tests
```

## 🎯 Key Features

### 1. **Discovery** (modules/Discovery)
- Automatically finds network printers using Windows Device Enumeration
- Supports WSD (Web Services for Devices) and IPP (Internet Printing Protocol)
- Displays Brand, Model, IP address, and Protocol
- Real-time device watcher for plug-and-play detection

### 2. **Installation** (modules/Spooler + modules/Drivers)
- **Smart Driver Selection**: Tries Microsoft IPP Class Driver first, falls back to OEM
- **Automated Workflow**: Port → Driver → Printer queue creation
- **PowerShell Integration**: Leverages proven enterprise cmdlets
- **Idempotent**: Safe to run multiple times without duplicates

### 3. **Driver Management** (modules/Drivers)
- Stage drivers into Windows Driver Store via `pnputil`
- Query installed driver versions
- Check for updates from Windows Update
- Rollback capability for failed updates

### 4. **Health Monitoring** (modules/Health)
- Network connectivity tests (ping/socket)
- Print queue status monitoring
- Driver version tracking
- Known issue detection (IPP edge cases, WSD problems)

### 5. **Elevated Operations** (services/PrinterManager.Service)
- Windows Service runs with SYSTEM privileges
- Named Pipe IPC for secure UI ↔ Service communication
- Executes PowerShell scripts with proper elevation
- Structured error reporting back to UI

## 🚀 Getting Started (On Windows)

### Prerequisites
- Windows 10/11 (Build 19041+)
- Visual Studio 2022 with:
  - .NET Desktop Development workload
  - Universal Windows Platform development
  - Windows application development
- .NET 8.0 SDK
- Administrator privileges (for testing)

### Build Steps
1. Open `PrinterManager.sln` in Visual Studio 2022
2. Restore NuGet packages (automatic)
3. Build solution: `Ctrl+Shift+B`
4. Set `PrinterManager.UI` as startup project
5. Run: `F5`

### First Run
- The UI will attempt to connect to the Service
- If Service not installed, you'll see a connection error
- Install the Service first (see below)

## 🔧 Component Overview

### UI Application (`apps/PrinterManager.UI`)
**Technology**: WinUI 3 Desktop + MVVM pattern

**Main Tabs**:
- **Discover**: Grid of network printers with "Quick Connect" and "Install" actions
- **Install**: Manual installation form for specific printers
- **Update**: Check for driver updates and apply them
- **Health**: Dashboard showing printer status and issues

**Architecture**:
- `Views/` - XAML pages for each tab
- `ViewModels/` - Business logic and data binding (MVVM)
- `Services/ServiceBridge.cs` - IPC client to communicate with Service

### Windows Service (`services/PrinterManager.Service`)
**Purpose**: Execute privileged operations that UI cannot perform

**Responsibilities**:
- Host Named Pipe server (`\\.\pipe\PrinterManagerService`)
- Receive commands from UI (InstallPrinter, UpdateDriver, etc.)
- Execute PowerShell scripts with admin rights
- Return structured results (success/failure + details)

**Installation**:
```powershell
# Build the service first, then:
sc.exe create PrinterManagerService binPath="C:\Path\To\PrinterManager.Service.exe"
sc.exe start PrinterManagerService
```

### Modules (Reusable Libraries)

#### **Discovery** (`modules/Discovery`)
```csharp
// Example usage:
var discovery = new NetworkPrinterDiscovery();
var printers = await discovery.FindAllAsync();

foreach (var printer in printers)
{
    Console.WriteLine($"{printer.Brand} {printer.Model} at {printer.IpAddress}");
}
```

#### **Drivers** (`modules/Drivers`)
```csharp
// Example usage:
var driverManager = new DriverStoreManager();

// Try IPP Class Driver first
if (!await driverManager.TryMicrosoftIppClass())
{
    // Fall back to OEM INF
    await driverManager.StageDriver(@"C:\Drivers\HP\hpprint.inf");
}
```

#### **Spooler** (`modules/Spooler`)
```csharp
// Example usage:
var installer = new PrinterInstaller();
var result = await installer.InstallAsync(new PrinterConfig
{
    Name = "Office HP Printer",
    IpAddress = "192.168.1.100",
    DriverName = "Microsoft IPP Class Driver",
    PortName = "IP_192.168.1.100"
});
```

#### **Health** (`modules/Health`)
```csharp
// Example usage:
var healthChecker = new PrinterHealthChecker();
var status = await healthChecker.CheckAsync("Office HP Printer");

if (!status.IsHealthy)
{
    Console.WriteLine($"Issues: {string.Join(", ", status.Issues)}");
}
```

#### **Logging** (`modules/Logging`)
```csharp
// Example usage:
var logger = LoggerFactory.CreateLogger("PrinterInstall");
logger.Information("Installing printer {Name} at {IP}", name, ip);
```

## 📜 PowerShell Scripts (`scripts/powershell`)

### `InstallPrinter.ps1`
**Purpose**: Complete printer installation workflow

**Parameters**:
- `PortName` - TCP/IP port name (e.g., "IP_192.168.1.100")
- `PrinterIP` - Printer IP address
- `PrinterName` - Display name for the printer
- `DriverName` - Driver to use (e.g., "Microsoft IPP Class Driver")
- `INFPath` - (Optional) Path to OEM INF file

**Workflow**:
1. Stage driver via `pnputil -a` (if INF provided)
2. Create TCP/IP port via `Add-PrinterPort`
3. Add driver via `Add-PrinterDriver`
4. Create printer queue via `Add-Printer`

**Idempotent**: Checks if each component exists before creating

### `UpdateDriver.ps1`
**Purpose**: Update printer driver to newer version

**Workflow**:
1. Check Windows Update for newer driver
2. Stage new driver
3. Rebind printer queue to new driver
4. Preserve printer settings

### `HealthCheck.ps1`
**Purpose**: Comprehensive printer diagnostics

**Checks**:
- Network connectivity (ping)
- Print spooler service status
- Queue status (paused, error, etc.)
- Driver version
- Port configuration

## 🔐 Security & Elevation

### Why Two Processes?
- **UI**: Runs as normal user (no admin rights)
- **Service**: Runs as SYSTEM (full admin rights)

### IPC Security
- Named Pipe with ACL restricting access to:
  - Current user
  - SYSTEM account
- Prevents other users from sending commands

### PowerShell Execution
- Service runs scripts with `-ExecutionPolicy Bypass`
- Scripts are signed (in production)
- All parameters validated before execution

## 📊 Data Flow Example

**User clicks "Install Printer" in UI:**

```
1. UI (DiscoverViewModel)
   └─> Validates input
   └─> Calls ServiceBridge.InstallPrinterAsync()

2. ServiceBridge (IPC Client)
   └─> Serializes command to JSON
   └─> Sends via Named Pipe to Service

3. Service (CommandHandler)
   └─> Receives JSON command
   └─> Validates parameters
   └─> Calls PowerShellExecutor.RunScript("InstallPrinter.ps1")

4. PowerShellExecutor
   └─> Launches PowerShell with admin rights
   └─> Executes InstallPrinter.ps1
   └─> Captures output and errors

5. Service
   └─> Serializes result to JSON
   └─> Sends back via Named Pipe

6. ServiceBridge
   └─> Deserializes result
   └─> Returns to ViewModel

7. UI (DiscoverViewModel)
   └─> Updates ObservableCollection
   └─> Shows success/error message to user
```

## 🧪 Testing

### Unit Tests (`tests/`)
```bash
# Run all tests
dotnet test

# Run specific test
dotnet test --filter "FullyQualifiedName~DiscoveryTests"
```

### Manual Testing Checklist
- [ ] Discovery finds printers on local network
- [ ] IPP Class Driver installs without INF
- [ ] OEM INF staging works
- [ ] Service IPC responds correctly
- [ ] Health checks detect offline printers
- [ ] Logs capture all operations

## 📦 Deployment

### MSIX Package (Recommended)
1. Configure `install/msix/Package.appxmanifest`
2. Build MSIX in Visual Studio: Project → Publish → Create App Packages
3. Sign with certificate
4. Distribute via Microsoft Store or sideloading

### Traditional Installer (WiX)
- Alternative if MSIX too restrictive
- Allows custom install logic
- Better for enterprise deployment

## 🐛 Troubleshooting

### "Service not responding"
- Check if service is running: `sc.exe query PrinterManagerService`
- Check logs: `C:\ProgramData\PrinterManager\Logs\`

### "Access denied" errors
- Ensure service is running as SYSTEM
- Check Named Pipe ACLs

### "Driver not found"
- Verify driver exists: `Get-PrinterDriver`
- Check Driver Store: `pnputil /enum-drivers`

### Discovery finds no printers
- Ensure WSD is enabled on printers
- Check firewall allows WSD discovery
- Verify network connectivity

## 📚 Additional Resources

- [WinUI 3 Docs](https://learn.microsoft.com/en-us/windows/apps/winui/winui3/)
- [Windows.Devices.Enumeration API](https://learn.microsoft.com/en-us/uwp/api/windows.devices.enumeration)
- [PowerShell Print Cmdlets](https://learn.microsoft.com/en-us/powershell/module/printmanagement/)
- [Named Pipes in .NET](https://learn.microsoft.com/en-us/dotnet/standard/io/how-to-use-named-pipes-for-network-interprocess-communication)

## 📝 License

Copyright © 2025 PrinterManager

---

**Built with ❤️ for Windows printer management**
