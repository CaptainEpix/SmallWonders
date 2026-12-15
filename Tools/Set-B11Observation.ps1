param([bool]$Labels=$false,[bool]$Footprint=$false,[bool]$Diagnostics=$false,[ValidateRange(1,16)][int]$Speed=1,[string]$Device='emulator-5554')
$ErrorActionPreference='Stop'
$project=Split-Path $PSScriptRoot
. (Join-Path $project '..\Enter-SpaceProgram.ps1')
$status=pico-cli emulator status --adb-device $Device --format json | ConvertFrom-Json
if(!$status.data.adbOnline){throw 'The selected emulator must be running.'}
$out=Join-Path $project 'Evidence\B11\observation-request.json'
# All booleans are independent. Manual fixed surface calibration remains the accepted default.
@{x=0;y=.85;z=2.6;yaw=0;metresPerCell=.085;activitySpeed=$Speed;labels=$Labels;frame=$Footprint;diagnostics=$Diagnostics}|ConvertTo-Json|Set-Content -LiteralPath $out -Encoding utf8
pico-cli files push $out /sdcard/Android/data/com.spaceprogram.smallwonders.b11/files/B11/calibration.json --device $Device --format json
if($LASTEXITCODE){throw 'Configuration push failed.'}
