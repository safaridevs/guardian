# GuardianDNS Testing Guide

## Quick Test Steps

### 1. Install and Start the Service
```powershell
# Run as Administrator
cd C:\Users\jkosgei\Documents\GuardianDNS
.\Install-Service.ps1
```

### 2. Verify Service is Running
```powershell
# Check service status
sc.exe query GuardianDNS

# Should show: STATE: 4 RUNNING
```

### 3. Check DNS Settings
```powershell
# Verify DNS is set to 127.0.0.1
Get-DnsClientServerAddress | Where-Object {$_.ServerAddresses -contains "127.0.0.1"}
```

### 4. Test Blocked Domains
The default policy blocks `pornhub.com` and `tiktok.com`. Test with:

```powershell
# Should fail (blocked)
nslookup tiktok.com
nslookup www.tiktok.com

# Should work (allowed)
nslookup google.com
nslookup youtube.com
```

**In browser:**
- Try visiting `https://tiktok.com` → Should show "Site can't be reached"
- Try visiting `https://google.com` → Should work normally

### 5. Check Activity Logs
```powershell
# View what's being blocked/allowed
Get-Content C:\ProgramData\GuardianDNS\activity.log -Tail 20
```

### 6. Test the Tray Application
```powershell
# Run the tray app
cd C:\Users\jkosgei\Documents\GuardianDNS\publish\tray
.\Guardian.Tray.exe
```

**Test tray features:**
- Right-click tray icon → "Add Blocked Domain" → Add `facebook.com`
- Try visiting facebook.com → Should be blocked
- Right-click → "Pause 10 minutes" → Enter PIN `1234`
- Try visiting tiktok.com → Should work now (paused)
- Wait 10 minutes or restart service → Blocking resumes

### 7. Test Policy Editing
```powershell
# Open policy file
notepad C:\ProgramData\GuardianDNS\policy.json
```

**Edit and test:**
```json
{
  "Mode": "Blocklist",
  "BlockedDomains": [
    "tiktok.com",
    "pornhub.com",
    "instagram.com"
  ],
  "AllowedDomains": [],
  "ActiveWindows": [
    {
      "Days": ["Mon", "Tue", "Wed", "Thu", "Fri"],
      "Start": "09:00",
      "End": "17:00"
    }
  ],
  "PauseUntil": null,
  "UpstreamDns": "1.1.1.1",
  "ParentPin": "1234"
}
```

Save and test:
- Instagram should now be blocked
- Outside 9am-5pm on weekdays, everything should be allowed

### 8. Test Schedule Windows
```powershell
# Edit policy to block only during specific hours
# Set Start: "00:00", End: "23:59" for always-on
# Set Start: "18:00", End: "22:00" for evening only
```

### 9. Test Allowlist Mode
Edit policy.json:
```json
{
  "Mode": "Allowlist",
  "BlockedDomains": [],
  "AllowedDomains": [
    "google.com",
    "khanacademy.org",
    "wikipedia.org"
  ],
  ...
}
```

Now ONLY those domains work, everything else is blocked.

## Advanced Testing

### Test DNS Enforcement
```powershell
# Try to change DNS manually (as a kid would)
Get-NetAdapter | Where-Object {$_.Status -eq 'Up'} | Set-DnsClientServerAddress -ServerAddresses "8.8.8.8"

# Wait 20 seconds (enforcement interval)
Start-Sleep -Seconds 25

# Check DNS - should be back to 127.0.0.1
Get-DnsClientServerAddress
```

### Test with Different Browsers
- Chrome: Visit blocked site
- Edge: Visit blocked site
- Firefox: Visit blocked site (may need to disable DoH in settings)

### Monitor Real-Time Activity
```powershell
# Watch logs in real-time
Get-Content C:\ProgramData\GuardianDNS\activity.log -Wait
```

Then browse the internet and watch queries appear.

### Test Subdomain Blocking
If `tiktok.com` is blocked, these should also be blocked:
- www.tiktok.com
- m.tiktok.com
- api.tiktok.com

```powershell
nslookup www.tiktok.com
nslookup m.tiktok.com
```

## Troubleshooting Tests

### If blocking doesn't work:
```powershell
# 1. Check service is running
Get-Service GuardianDNS

# 2. Check DNS is 127.0.0.1
ipconfig /all

# 3. Check for errors
Get-EventLog -LogName Application -Source GuardianDNS -Newest 10

# 4. Restart service
Restart-Service GuardianDNS

# 5. Flush DNS cache
ipconfig /flushdns
```

### If internet doesn't work at all:
```powershell
# Check upstream DNS is reachable
Test-NetConnection 1.1.1.1 -Port 53

# Try different upstream DNS in policy.json:
# "UpstreamDns": "8.8.8.8"  (Google)
# "UpstreamDns": "1.1.1.1"  (Cloudflare)
```

## Performance Testing

### Test DNS Response Time
```powershell
# Without GuardianDNS (direct to 1.1.1.1)
Measure-Command { nslookup google.com 1.1.1.1 }

# With GuardianDNS (through 127.0.0.1)
Measure-Command { nslookup google.com }

# Should be similar (< 50ms difference)
```

### Stress Test
```powershell
# Generate lots of DNS queries
1..100 | ForEach-Object {
    nslookup "test$_.google.com"
}

# Check logs for all queries
(Get-Content C:\ProgramData\GuardianDNS\activity.log).Count
```

## Expected Results

✅ **Working correctly if:**
- Blocked domains return "can't be reached"
- Allowed domains work normally
- Logs show all DNS queries
- DNS settings stay at 127.0.0.1
- Pause feature temporarily disables blocking
- Schedule windows work as configured

❌ **Not working if:**
- Can access blocked sites
- No internet access at all
- DNS keeps changing away from 127.0.0.1
- Service stops frequently
- Logs are empty

## Clean Up After Testing
```powershell
# Uninstall
.\Uninstall-Service.ps1

# Or manually:
sc.exe stop GuardianDNS
sc.exe delete GuardianDNS
Get-NetAdapter | Where-Object {$_.Status -eq 'Up'} | Set-DnsClientServerAddress -ResetServerAddresses
```
