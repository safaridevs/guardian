# Restart GuardianDNS Service
# Run as Administrator

Write-Host "Restarting GuardianDNS..." -ForegroundColor Cyan

# Stop service
Write-Host "Stopping service..." -ForegroundColor Yellow
sc.exe stop GuardianDNS
Start-Sleep -Seconds 3

# Kill any remaining processes
Write-Host "Cleaning up processes..." -ForegroundColor Yellow
Get-Process -Name "Guardian.Service" -ErrorAction SilentlyContinue | Stop-Process -Force

Start-Sleep -Seconds 2

# Start service
Write-Host "Starting service..." -ForegroundColor Green
sc.exe start GuardianDNS

Start-Sleep -Seconds 3

# Verify
$service = Get-Service -Name "GuardianDNS"
if ($service.Status -eq "Running") {
    Write-Host "`nService restarted successfully!" -ForegroundColor Green
} else {
    Write-Host "`nService failed to start!" -ForegroundColor Red
}

Write-Host "`nPress any key to exit..."
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
