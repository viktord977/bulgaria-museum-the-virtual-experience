# Installs the museum for the current Windows user. No administrator rights needed.
$ErrorActionPreference = 'Stop'
$name    = 'BulgariaVirtualMuseum'
$title   = 'Виртуален музей на българската история'
$source  = $PSScriptRoot
$target  = Join-Path $env:LOCALAPPDATA "Programs\$name"
$exe     = Join-Path $target "$name.exe"

if (-not (Test-Path (Join-Path $source "$name.exe"))) {
    throw "$name.exe не е намерен. Разархивирайте целия пакет и стартирайте Install.cmd от него."
}

if ($source.TrimEnd('\') -ne $target) {
    New-Item -ItemType Directory -Force -Path $target | Out-Null
    Copy-Item -Path (Join-Path $source '*') -Destination $target -Recurse -Force
}

$shell = New-Object -ComObject WScript.Shell
foreach ($folder in @([Environment]::GetFolderPath('Desktop'), [Environment]::GetFolderPath('Programs'))) {
    $link = $shell.CreateShortcut((Join-Path $folder "$name.lnk"))
    $link.TargetPath = $exe
    $link.WorkingDirectory = $target
    $link.Description = $title
    $link.Save()
}

# Lists the program in Windows Settings > Apps.
$key = "HKCU:\Software\Microsoft\Windows\CurrentVersion\Uninstall\$name"
New-Item -Path $key -Force | Out-Null
Set-ItemProperty -Path $key -Name DisplayName     -Value $title
Set-ItemProperty -Path $key -Name DisplayIcon     -Value $exe
Set-ItemProperty -Path $key -Name InstallLocation -Value $target
Set-ItemProperty -Path $key -Name UninstallString -Value ('"{0}"' -f (Join-Path $target 'Uninstall.cmd'))

Write-Host "Инсталирано в $target"
