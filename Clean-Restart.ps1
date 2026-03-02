# Clean Restart GuardianDNS
# Run as Administrator

Write-Host "=== Clean Restart ===" -ForegroundColor Cyan

# Stop service
Write-Host "`nStopping service..." -ForegroundColor Yellow
sc.exe stop GuardianDNS
Start-Sleep -Seconds 3

# Kill ALL Guardian.Service processes
Write-Host "Killing all Guardian.Service processes..." -ForegroundColor Yellow
Get-Process -Name "Guardian.Service" -ErrorAction SilentlyContinue | ForEach-Object {
    Write-Host "  Killing PID $($_.Id)" -ForegroundColor Gray
    Stop-Process -Id $_.Id -Force
}

Start-Sleep -Seconds 2

# Verify port 53 is free
Write-Host "`nChecking port 53..." -ForegroundColor Yellow
$port53 = netstat -ano | findstr ":53 " | findstr LISTENING
if ($port53) {
    Write-Host "WARNING: Port 53 still in use:" -ForegroundColor Yellow
    Write-Host $port53 -ForegroundColor Gray
} else {
    Write-Host "  Port 53 is free" -ForegroundColor Green
}

# Start service
Write-Host "`nStarting service..." -ForegroundColor Green
sc.exe start GuardianDNS
Start-Sleep -Seconds 3

# Test
Write-Host "`nTesting..." -ForegroundColor Cyan
ipconfig /flushdns | Out-Null

try {
    Resolve-DnsName -Name "tiktok.com" -Server "127.0.0.1" -DnsOnly -ErrorAction Stop | Out-Null
    Write-Host "  FAIL - tiktok.com NOT blocked" -ForegroundColor Red
} catch {
    Write-Host "  OK - tiktok.com is BLOCKED!" -ForegroundColor Green
}

# Show log
Write-Host "`nActivity log:" -ForegroundColor Cyan
Get-Content "C:\ProgramData\GuardianDNS\activity.log" -Tail 5

Write-Host "`nPress any key..."
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
