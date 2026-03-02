# GuardianDNS Uninstallation Script
# Run this as Administrator

$ErrorActionPreference = "Stop"

Write-Host "=== GuardianDNS Uninstallation ===" -ForegroundColor Cyan

# Check if running as admin
$isAdmin = ([Security.Principal.WindowsPrincipal] [Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
if (-not $isAdmin) {
    Write-Host "ERROR: This script must be run as Administrator!" -ForegroundColor Red
    exit 1
}

# Stop and remove service
$service = Get-Service -Name "GuardianDNS" -ErrorAction SilentlyContinue
if ($service) {
    Write-Host "Stopping GuardianDNS service..." -ForegroundColor Yellow
    Stop-Service -Name "GuardianDNS" -Force -ErrorAction SilentlyContinue
    
    Write-Host "Removing GuardianDNS service..." -ForegroundColor Yellow
    sc.exe delete GuardianDNS
    
    Start-Sleep -Seconds 2
    Write-Host "✓ Service removed" -ForegroundColor Green
} else {
    Write-Host "Service not found (already removed)" -ForegroundColor Gray
}

# Restore DNS settings
Write-Host "`nRestoring DNS settings to automatic..." -ForegroundColor Yellow
Get-NetAdapter | Where-Object {$_.Status -eq 'Up'} | ForEach-Object {
    Set-DnsClientServerAddress -InterfaceIndex $_.InterfaceIndex -ResetServerAddresses
}
Write-Host "✓ DNS settings restored" -ForegroundColor Green

Write-Host "`nGuardianDNS has been uninstalled." -ForegroundColor Green
Write-Host "Configuration files remain at: C:\ProgramData\GuardianDNS\" -ForegroundColor Gray
Write-Host "(Delete manually if desired)" -ForegroundColor Gray

Write-Host "`nPress any key to exit..."
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
