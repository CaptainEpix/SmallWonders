param(
    [string]$Device='emulator-5554',
    [double]$X=0,[double]$Y=0.85,[double]$Z=2.6,[double]$Yaw=0,
    [ValidateRange(0.025,0.15)][double]$MetresPerCell=0.085,
    [ValidateRange(1,16)][int]$Speed=1,
    [bool]$Labels=$true,[bool]$Frame=$true
)
$ErrorActionPreference='Stop'
. (Join-Path $PSScriptRoot '..\Enter-SpaceProgram.ps1')
$status=pico-cli emulator status --adb-device $Device --format json | ConvertFrom-Json
if(!$status.data.adbOnline){throw 'Selected emulator is not online.'}
$outDir=Join-Path $PSScriptRoot 'Evidence\B12\Calibration'
New-Item -ItemType Directory -Force -Path $outDir | Out-Null
$stamp=Get-Date -Format 'yyyyMMdd-HHmmss-fff'
$prior=Join-Path $outDir "$stamp-before.json"
$remote='/sdcard/Android/data/com.spaceprogram.smallwonders/files/B12/calibration.json'
pico-cli files pull $remote $prior --device $Device --format json
if($LASTEXITCODE){throw 'Could not preserve current calibration; launch the app first.'}
$next=Join-Path $outDir "$stamp-after.json"
@{x=$X;y=$Y;z=$Z;yaw=$Yaw;metresPerCell=$MetresPerCell;activitySpeed=$Speed;labels=$Labels;frame=$Frame} |
    ConvertTo-Json | Set-Content -Encoding ascii -LiteralPath $next
pico-cli files push $next $remote --device $Device --format json
if($LASTEXITCODE){throw 'Calibration push failed.'}
Write-Host 'Presentation calibration submitted. Verify the actual habitat and runtime.json; this does not edit simulation rules or decisions.'
