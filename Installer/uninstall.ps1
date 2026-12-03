# Removes the program, its shortcuts and the settings it saved for the current user.
$ErrorActionPreference = 'Stop'
$name   = 'BulgariaVirtualMuseum'
$target = Join-Path $env:LOCALAPPDATA "Programs\$name"

foreach ($folder in @([Environment]::GetFolderPath('Desktop'), [Environment]::GetFolderPath('Programs'))) {
    $link = Join-Path $folder "$name.lnk"
    if (Test-Path $link) { Remove-Item $link -Force }
}

# Saved settings (Unity PlayerPrefs and logs), including those of earlier versions.
$products = @(
    @('VirtualMuseumTeam', 'Bulgaria Virtual History Museum'),
    @('DefaultCompany', 'bulgaria museum the virtual experience')
)
foreach ($p in $products) {
    $prefs = "HKCU:\Software\$($p[0])\$($p[1])"
    if (Test-Path $prefs) { Remove-Item $prefs -Recurse -Force }
    $data = Join-Path $env:USERPROFILE "AppData\LocalLow\$($p[0])\$($p[1])"
    if (Test-Path $data) { Remove-Item $data -Recurse -Force }
}

$key = "HKCU:\Software\Microsoft\Windows\CurrentVersion\Uninstall\$name"
if (Test-Path $key) { Remove-Item $key -Recurse -Force }

if (Test-Path $target) {
    # Delete after this window releases the files.
    Start-Process cmd.exe -WindowStyle Hidden -WorkingDirectory $env:TEMP `
        -ArgumentList "/c timeout /t 5 /nobreak >nul & rmdir /s /q `"$target`""
}

Write-Host 'Програмата е премахната.'
