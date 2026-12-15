param([switch]$Measurements)
$ErrorActionPreference='Stop'
Push-Location (Split-Path $PSScriptRoot)
try {
    . ../Enter-SpaceProgram.ps1
    $env:SMALL_WONDERS_EVIDENCE='Evidence/B11/Regression'
    foreach($mode in @('all','b11','bench')){dotnet run --project Headless/SmallWonders.Headless.csproj -c Release -- $mode;if($LASTEXITCODE){throw "Failed $mode"}}
    foreach($ticks in @(1200,6000)){dotnet run --project Headless/SmallWonders.Headless.csproj -c Release -- replay "Evidence/B11/Reference/replay-$ticks.json";if($LASTEXITCODE){throw "Replay $ticks failed"}}
    if($Measurements){
        dotnet run --project Measurements/Baseline/SmallWonders.Baseline.csproj -c Release -- Historical/B12/Assets/SmallWonders/Content/Resources/actions.txt Evidence/B11/Before 20 10;if($LASTEXITCODE){throw 'Baseline measurement failed'}
        dotnet run --project Measurements/Current/SmallWonders.Measurements.csproj -c Release -- Assets/SmallWonders/Content/Resources/actions.txt Evidence/B11/After 20 10;if($LASTEXITCODE){throw 'Current measurement failed'}
        python Tools/SummarizeB11.py;if($LASTEXITCODE){throw 'Summary failed'}
    }
} finally {Remove-Item Env:SMALL_WONDERS_EVIDENCE -ErrorAction SilentlyContinue;Pop-Location}
