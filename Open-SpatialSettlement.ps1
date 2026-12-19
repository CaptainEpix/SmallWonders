param([string]$Device='emulator-5554',[switch]$SkipInstall,[switch]$ReferenceB12,[switch]$ReferenceB11)
$ErrorActionPreference='Stop'
. (Join-Path $PSScriptRoot '..\Enter-SpaceProgram.ps1')
$apk=Join-Path $PSScriptRoot 'Builds\PicoB11\SmallWonders-B11.apk'
$package='com.spaceprogram.smallwonders.b11'
if(!$ReferenceB11){$apk=Join-Path $PSScriptRoot 'Builds\PicoB2\SmallWonders-B2.apk';$package='com.spaceprogram.smallwonders.b2'}
if($ReferenceB12){$apk=Join-Path $PSScriptRoot 'Builds\PicoB12\SmallWonders-B12.apk';$package='com.spaceprogram.smallwonders'}
if(!(Test-Path -LiteralPath $apk)){throw "Build the selected reference first: $apk"}
$status=pico-cli emulator status --adb-device $Device --format json | ConvertFrom-Json
if(!$status.data.adbOnline){
    pico-cli emulator start --avd SpaceProgramCupToss_OS6 --location (Join-Path $PSScriptRoot '..\tools\pico\6.3\emulator') --format json
    if($LASTEXITCODE){throw 'Emulator startup failed; inspect its status before retrying.'}
    $status=pico-cli emulator status --adb-device $Device --format json | ConvertFrom-Json
}
if(!$status.data.adbOnline){throw 'Emulator is not online. Do not install against an unresolved device.'}
if(!$SkipInstall){
    pico-cli app install $apk --replace --device $Device --format json
    if($LASTEXITCODE){throw 'APK installation failed.'}
}
pico-cli app launch $package --device $Device --format json
if($LASTEXITCODE){throw 'Launch failed.'}
Write-Host 'Use the emulator camera pan/pitch/rotation controls to inspect the fixed settlement. No webcam or hand input is needed.'
