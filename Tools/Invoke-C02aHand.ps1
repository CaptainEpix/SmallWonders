# Emulator test-server client only. The application receives PICO joint samples.
param(
    [ValidateRange(0,1)][double]$ResidentX=.440,
    [ValidateRange(0,1)][double]$ResidentY=.672,
    [ValidateRange(0,1)][double]$ObjectX=.480,
    [ValidateRange(0,1)][double]$ObjectY=.678
)
$ErrorActionPreference='Stop'
$client="$env:PICO_HOME/6.3/emulator/skills/emulator-test-server-client/client.py"
$state=python -B $client state | ConvertFrom-Json
$caps=$state.data.capabilities.spatial_hand_input_v1
if ($LASTEXITCODE -or !$state.data.uiControlEnabled -or $state.data.interaction.mode -ne 'eye_hand' -or
    !$caps.supported -or $caps.version -ne 1) {
    throw 'Use PICO OS 6 eye_hand mode with test server UI control and spatial hand input v1.'
}
function New-C02aFrame($Time,$X,$Y,$Gesture) {
    @{atMs=$Time;x=$X;y=$Y;depthMeters=.5;gesture=$Gesture}
}
$frames=@(
    New-C02aFrame 0 $ResidentX $ResidentY open
    New-C02aFrame 850 $ResidentX $ResidentY pinch
    New-C02aFrame 1300 $ResidentX $ResidentY open
    New-C02aFrame 1900 $ObjectX $ObjectY open
    New-C02aFrame 2550 $ObjectX $ObjectY pinch
    New-C02aFrame 3000 $ObjectX $ObjectY open
    New-C02aFrame 3600 $ObjectX $ObjectY release
)
$request=@{op='inject_hand_sequence';coordinateSpace='normalized';tracks=@(@{hand='right';keyframes=$frames})}
$path=[System.IO.Path]::GetTempFileName()
try {
    $request | ConvertTo-Json -Depth 6 |Set-Content -LiteralPath $path -Encoding ascii
    $response=python -B $client call "@$path" | ConvertFrom-Json
    if ($LASTEXITCODE -or !$response.data.accepted) {throw 'PICO did not accept the hand sequence.'}
    Start-Sleep -Milliseconds 4100
    Write-Output "Host sequence $($response.data.actionId) sent. Check the guest preview and exported trace."
} finally {
    Remove-Item -LiteralPath $path
}
