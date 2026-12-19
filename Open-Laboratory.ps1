param([switch]$Editor,[switch]$ReferenceB1,[switch]$ReferenceB12,[switch]$ReferenceB11)
$projectPath=$PSScriptRoot
$binary=Join-Path $projectPath 'Builds\Desktop\SmallWonders.exe'
$b12=Join-Path $projectPath 'Builds\B12-Desktop\SmallWonders.exe'
if(!$ReferenceB1 -and (Test-Path -LiteralPath $b12)){$binary=$b12}
$b11=Join-Path $projectPath 'Builds\B11-Desktop\SmallWonders.exe'
if(!$ReferenceB1 -and !$ReferenceB12 -and (Test-Path -LiteralPath $b11)){$binary=$b11}
$b2=Join-Path $projectPath 'Builds\B2-Desktop\SmallWonders.exe'
if(!$ReferenceB1 -and !$ReferenceB12 -and !$ReferenceB11 -and (Test-Path -LiteralPath $b2)){$binary=$b2}
if(-not $Editor -and (Test-Path -LiteralPath $binary)) {
    Start-Process -FilePath $binary -WorkingDirectory (Split-Path $binary) -ArgumentList '-screen-width','1280','-screen-height','720','-screen-fullscreen','0'
} else {
    . (Join-Path (Split-Path $projectPath) 'Enter-SpaceProgram.ps1')
    unity open $projectPath --editor-version 6000.6.12f1 --build-target StandaloneWindows64
}
