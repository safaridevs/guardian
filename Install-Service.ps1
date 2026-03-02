# GuardianDNS Installation Script
# Run this as Administrator

$ErrorActionPreference = "Stop"

Write-Host "=== GuardianDNS Installation ===" -ForegroundColor Cyan

# Check if running as admin
$isAdmin = ([Security.Principal.WindowsPrincipal] [Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
if (-not $isAdmin) {
    Write-Host "ERROR: This script must be run as Administrator!" -ForegroundColor Red
    Write-Host "Right-click PowerShell and select 'Run as Administrator'" -ForegroundColor Yellow
    exit 1
}

$servicePath = "$PSScriptRoot\publish\service\Guardian.Service.exe"

# Check if service exists
$service = Get-Service -Name "GuardianDNS" -ErrorAction SilentlyContinue

if ($service) {
    Write-Host "Service already exists. Stopping and removing..." -ForegroundColor Yellow
    Stop-Service -Name "GuardianDNS" -Force -ErrorAction SilentlyContinue
    sc.exe delete GuardianDNS
    Start-Sleep -Seconds 2
}

# Install service
Write-Host "Installing GuardianDNS service..." -ForegroundColor Green
sc.exe create GuardianDNS binPath="$servicePath" start=auto DisplayName="GuardianDNS Parental Control"

if ($LASTEXITCODE -ne 0) {
    Write-Host "ERROR: Failed to create service!" -ForegroundColor Red
    exit 1
}

# Start service
Write-Host "Starting GuardianDNS service..." -ForegroundColor Green
sc.exe start GuardianDNS

Start-Sleep -Seconds 3

# Verify service is running
$service = Get-Service -Name "GuardianDNS" -ErrorAction SilentlyContinue
if ($service.Status -eq "Running") {
    Write-Host "`nService installed and running successfully!" -ForegroundColor Green
} else {
    Write-Host "`nService installed but not running. Check Event Viewer for errors." -ForegroundColor Yellow
}

Write-Host "`nConfiguration files:" -ForegroundColor Cyan
Write-Host "  Policy: C:\ProgramData\GuardianDNS\policy.json"
Write-Host "  Logs:   C:\ProgramData\GuardianDNS\activity.log"

Write-Host "`nNext steps:" -ForegroundColor Cyan
Write-Host "  1. Run Guardian.Tray.exe from: $PSScriptRoot\publish\tray\"
Write-Host "  2. Right-click the tray icon to manage settings"
Write-Host "  3. Default PIN is: 1234"

Write-Host "`nPress any key to exit..."
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
