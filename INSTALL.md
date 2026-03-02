# GuardianDNS Installation Guide

## Prerequisites
- Windows 10/11
- Administrator privileges
- .NET 9.0 Runtime

## Installation Steps

### 1. Build the Projects
```powershell
cd src\Guardian.Service
dotnet publish -c Release -o ..\..\publish\service

cd ..\Guardian.Tray
dotnet publish -c Release -o ..\..\publish\tray
```

### 2. Install the Windows Service (Run as Administrator)
```powershell
# Navigate to published service folder
cd publish\service

# Install the service
sc.exe create GuardianDNS binPath="C:\Users\jkosgei\Documents\GuardianDNS\publish\service\Guardian.Service.exe" start=auto

# Start the service
sc.exe start GuardianDNS
```

### 3. Run the Tray Application
- Navigate to `publish\tray\Guardian.Tray.exe`
- Create a shortcut in your Startup folder:
  - Press `Win+R`, type `shell:startup`, press Enter
  - Create shortcut to `Guardian.Tray.exe` in this folder

### 4. Verify Installation
```powershell
# Check service status
sc.exe query GuardianDNS

# Check DNS settings (should show 127.0.0.1)
Get-DnsClientServerAddress
```

## Configuration
- Policy file: `C:\ProgramData\GuardianDNS\policy.json`
- Activity log: `C:\ProgramData\GuardianDNS\activity.log`
- Right-click tray icon to manage settings

## Uninstallation
```powershell
# Stop and remove service (Run as Administrator)
sc.exe stop GuardianDNS
sc.exe delete GuardianDNS

# Restore DNS settings
Get-NetAdapter | Where-Object {$_.Status -eq 'Up'} | Set-DnsClientServerAddress -ResetServerAddresses
```

## Troubleshooting
- **Service won't start**: Check Event Viewer → Windows Logs → Application
- **DNS not working**: Verify service is running and DNS is set to 127.0.0.1
- **Can't access internet**: Check upstream DNS in policy.json (default: 1.1.1.1)
