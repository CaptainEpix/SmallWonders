param([string]$Device='emulator-5554',[switch]$SkipInstall)
$ErrorActionPreference='Stop'
. (Join-Path $PSScriptRoot '..\Enter-SpaceProgram.ps1')
$apk=Join-Path $PSScriptRoot 'Builds\PicoB12\SmallWonders-B12.apk'
if(!(Test-Path -LiteralPath $apk)){throw "Build B1.2 first: $apk"}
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
pico-cli app launch com.spaceprogram.smallwonders --device $Device --format json
if($LASTEXITCODE){throw 'Launch failed.'}
Write-Host 'Use the emulator camera pan/pitch/rotation controls to inspect the fixed settlement. No webcam or hand input is needed.'
