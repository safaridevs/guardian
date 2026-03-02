# Update GuardianDNS Service
# Run as Administrator

Write-Host "=== Updating GuardianDNS ===" -ForegroundColor Cyan

# Stop service
Write-Host "`n[1/4] Stopping service..." -ForegroundColor Yellow
sc.exe stop GuardianDNS
Start-Sleep -Seconds 3

# Rebuild
Write-Host "`n[2/4] Rebuilding..." -ForegroundColor Yellow
Set-Location "$PSScriptRoot\src\Guardian.Service"
dotnet publish -c Release -o "$PSScriptRoot\publish\service"
Set-Location $PSScriptRoot

if ($LASTEXITCODE -ne 0) {
    Write-Host "`nBuild failed!" -ForegroundColor Red
    exit 1
}

# Start service
Write-Host "`n[3/4] Starting service..." -ForegroundColor Green
sc.exe start GuardianDNS
Start-Sleep -Seconds 3

# Test
Write-Host "`n[4/4] Testing..." -ForegroundColor Yellow
$service = Get-Service -Name "GuardianDNS"
if ($service.Status -eq "Running") {
    Write-Host "Service running!" -ForegroundColor Green
    
    # Test DNS
    Write-Host "`nTesting DNS blocking..." -ForegroundColor Cyan
    try {
        Resolve-DnsName -Name "tiktok.com" -Server "127.0.0.1" -ErrorAction Stop | Out-Null
        Write-Host "  FAIL - tiktok.com NOT blocked" -ForegroundColor Red
    } catch {
        Write-Host "  OK - tiktok.com is blocked" -ForegroundColor Green
    }
    
    # Check log
    Start-Sleep -Seconds 2
    if (Test-Path "C:\ProgramData\GuardianDNS\activity.log") {
        Write-Host "`nActivity log created!" -ForegroundColor Green
        Get-Content "C:\ProgramData\GuardianDNS\activity.log" -Tail 5
    } else {
        Write-Host "`nNo activity log yet" -ForegroundColor Yellow
    }
} else {
    Write-Host "Service failed to start!" -ForegroundColor Red
}

Write-Host "`nPress any key to exit..."
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
