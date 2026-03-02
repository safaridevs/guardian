# GuardianDNS Quick Test Script
# Run after installing the service

Write-Host "`n=== GuardianDNS Quick Test ===" -ForegroundColor Cyan

# Test 1: Service Status
Write-Host "`n[1/6] Checking service status..." -ForegroundColor Yellow
$service = Get-Service -Name "GuardianDNS" -ErrorAction SilentlyContinue
if ($service -and $service.Status -eq "Running") {
    Write-Host "  OK - Service is running" -ForegroundColor Green
} else {
    Write-Host "  FAIL - Service is NOT running!" -ForegroundColor Red
    exit 1
}

# Test 2: DNS Configuration
Write-Host "`n[2/6] Checking DNS settings..." -ForegroundColor Yellow
$dnsServers = Get-DnsClientServerAddress | Where-Object {$_.ServerAddresses -contains "127.0.0.1"}
if ($dnsServers) {
    Write-Host "  OK - DNS set to 127.0.0.1" -ForegroundColor Green
} else {
    Write-Host "  WARN - DNS not set to 127.0.0.1 (may take up to 20 seconds)" -ForegroundColor Yellow
}

# Test 3: Policy File
Write-Host "`n[3/6] Checking policy file..." -ForegroundColor Yellow
$policyPath = "C:\ProgramData\GuardianDNS\policy.json"
if (Test-Path $policyPath) {
    $policy = Get-Content $policyPath | ConvertFrom-Json
    Write-Host "  OK - Policy file exists" -ForegroundColor Green
    Write-Host "    Mode: $($policy.Mode)" -ForegroundColor Gray
    Write-Host "    Blocked: $($policy.BlockedDomains -join ', ')" -ForegroundColor Gray
} else {
    Write-Host "  FAIL - Policy file not found!" -ForegroundColor Red
}

# Test 4: Test Blocked Domain
Write-Host "`n[4/6] Testing blocked domain (tiktok.com)..." -ForegroundColor Yellow
try {
    $result = Resolve-DnsName -Name "tiktok.com" -Server "127.0.0.1" -ErrorAction Stop
    Write-Host "  FAIL - Domain NOT blocked (should be blocked!)" -ForegroundColor Red
}
catch {
    Write-Host "  OK - Domain is blocked" -ForegroundColor Green
}

# Test 5: Test Allowed Domain
Write-Host "`n[5/6] Testing allowed domain (google.com)..." -ForegroundColor Yellow
try {
    $result = Resolve-DnsName -Name "google.com" -Server "127.0.0.1" -ErrorAction Stop
    Write-Host "  OK - Domain is allowed" -ForegroundColor Green
}
catch {
    Write-Host "  FAIL - Domain blocked (should be allowed!)" -ForegroundColor Red
}

# Test 6: Activity Log
Write-Host "`n[6/6] Checking activity log..." -ForegroundColor Yellow
$logPath = "C:\ProgramData\GuardianDNS\activity.log"
if (Test-Path $logPath) {
    $logLines = Get-Content $logPath
    Write-Host "  OK - Log file exists ($($logLines.Count) entries)" -ForegroundColor Green
    Write-Host "`n  Recent activity:" -ForegroundColor Gray
    $logLines | Select-Object -Last 5 | ForEach-Object {
        Write-Host "    $_" -ForegroundColor DarkGray
    }
} else {
    Write-Host "  WARN - Log file not created yet" -ForegroundColor Yellow
}

# Summary
Write-Host "`n=== Test Complete ===" -ForegroundColor Cyan
Write-Host "`nNext steps:" -ForegroundColor White
Write-Host "  - Run the tray app: publish\tray\Guardian.Tray.exe"
Write-Host "  - Try visiting https://tiktok.com in browser (should be blocked)"
Write-Host "  - Try visiting https://google.com (should work)"
Write-Host "  - View full logs: notepad $logPath"
Write-Host "  - Edit policy: notepad $policyPath"

Write-Host "`nPress any key to exit..."
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
