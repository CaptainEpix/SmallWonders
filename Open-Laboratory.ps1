param([switch]$Editor)
$projectPath=$PSScriptRoot
$binary=Join-Path $projectPath 'Builds\Desktop\SmallWonders.exe'
if(-not $Editor -and (Test-Path -LiteralPath $binary)) {
    Start-Process -FilePath $binary -WorkingDirectory (Split-Path $binary) -ArgumentList '-screen-width','1280','-screen-height','720','-screen-fullscreen','0'
} else {
    . (Join-Path (Split-Path $projectPath) 'Enter-SpaceProgram.ps1')
    unity open $projectPath --editor-version 6000.6.12f1
}
