# Run in the project PowerShell after Enter-SpaceProgram.ps1. Applies a complete profile.
param(
    [switch]$Paused,
    [switch]$Controller,
    [switch]$Velunu,
    [switch]$Population,
    [switch]$Locomotion,
    [switch]$Expressive,
    [switch]$HideMarks,
    [switch]$Inspect,
    [ValidateRange(0,6000)][int]$AdvanceTo=0,
    [ValidateRange(1,16)][int]$Speed=1,
    [string]$Device='emulator-5554'
)
$ErrorActionPreference='Stop'
if ($AdvanceTo -and !$Paused) { throw 'Use -Paused with -AdvanceTo.' }
$status=pico-cli emulator status --adb-device $Device --format json | ConvertFrom-Json
if ($LASTEXITCODE -or !$status.data.adbOnline) { throw 'Selected emulator is offline.' }
$profile=@{
    x=0; y=.85; z=2.6; yaw=0; metresPerCell=.085
    controller=$Controller.IsPresent; activitySpeed=$Speed; paused=$Paused.IsPresent; advanceTo=$AdvanceTo
    diagnostics=$Inspect.IsPresent; labels=$Inspect.IsPresent; frame=$false; marks=!$HideMarks
}
$local=[System.IO.Path]::GetTempFileName()
try {
    $profile | ConvertTo-Json | Set-Content -LiteralPath $local -Encoding ascii
    $package = if ($Expressive) { 'com.spaceprogram.smallwonders.v04' } elseif ($Locomotion) { 'com.spaceprogram.smallwonders.v03' } elseif ($Population) { 'com.spaceprogram.smallwonders.v02' } elseif ($Velunu) { 'com.spaceprogram.smallwonders.v01' } else { 'com.spaceprogram.smallwonders.c02a' }
    pico-cli files push $local "/sdcard/Android/data/$package/files/B21/calibration.json" --device $Device --format json
    if ($LASTEXITCODE) { throw 'Configuration push failed. Launch the selected player once first.' }
} finally {
    Remove-Item -LiteralPath $local
}
