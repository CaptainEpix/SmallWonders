# Two simulated controller holds through PICO OS. The guest resolves both targets.
param(
    [ValidateRange(0,1)][double]$ResidentX=.420,
    [ValidateRange(0,1)][double]$ResidentY=.672,
    [ValidateRange(0,1)][double]$ObjectX=.459,
    [ValidateRange(0,1)][double]$ObjectY=.678
)
$ErrorActionPreference='Stop'
$state=pico-cli emulator input status --format json | ConvertFrom-Json
if($LASTEXITCODE -or !$state.data.uiControlEnabled -or !$state.data.capabilities.rayDrag -or
   $state.data.mode -ne 'controller_right' -or $state.data.inputActive) {
    throw 'Use an idle PICO emulator in controller_right mode with UI control enabled.'
}
$path=[System.IO.Path]::GetTempFileName()
function Send-C02aHold([double]$X,[double]$Y) {
    @(@{x=$X;y=$Y;atMs=0},@{x=$X;y=$Y;atMs=350}) | ConvertTo-Json | Set-Content -LiteralPath $path -Encoding ascii
    $result=pico-cli emulator input drag $path --source controller --hand right --format json | ConvertFrom-Json
    if($LASTEXITCODE -or $result.tool_status -ne 'SUCCESS') { throw 'PICO ray delivery failed.' }
    $result.summary
}
try {
    Send-C02aHold $ResidentX $ResidentY
    Start-Sleep -Milliseconds 400
    Send-C02aHold $ObjectX $ObjectY
} finally {
    Remove-Item -LiteralPath $path
}
