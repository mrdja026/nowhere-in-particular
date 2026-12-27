param([ValidatePattern('^[a-zA-Z0-9_-]+$')][string]$Run='smoke',[ValidatePattern('^[a-zA-Z0-9_-]+$')][string]$Group='smoke',[string]$Replay='', [int]$Width=2560, [int]$Height=1440)
$ErrorActionPreference='Stop'
$root=Split-Path $PSScriptRoot
$exe=Join-Path $root 'Builds/Test/Nowhere.exe'
$dir=Join-Path $root "evidence/phase0/$Run"
if(Test-Path $dir){throw "Use a new run ID to preserve $dir"}
New-Item -ItemType Directory -Path $dir | Out-Null
if($Replay){
 $path=(Resolve-Path -LiteralPath $Replay).Path
 $mode="-nipReplay `"$path`""
}else{$mode="-nipRun $Group"}
$argsLine="-screen-width $Width -screen-height $Height -screen-fullscreen 0 -popupwindow -logFile `"$dir/player.log`" -nipOut `"$dir`" $mode"
$files=Get-FileHash -LiteralPath $exe,(Join-Path $root 'Builds/Test/Nowhere_Data/Managed/NIP.dll')
$files | ConvertTo-Json | Set-Content "$dir/hashes.json"
# The player needs a real graphics surface. Windows suppresses Unity rendering in a hidden window.
$action=if($Replay){@('-nipReplay',$path)}else{@('-nipRun',$Group)}
& $exe -screen-width $Width -screen-height $Height -screen-fullscreen 0 -popupwindow -logFile "$dir/player.log" -nipOut $dir @action | Out-Host
$code=$LASTEXITCODE
"Exit $code" | Tee-Object "$dir/process.log"
if(Test-Path "$dir/results.ndjson"){Get-Content "$dir/results.ndjson" | ForEach-Object { $r=ConvertFrom-Json $_; "$($r.config.name) $($r.verdict) $($r.observed) $($r.metrics.samples) frames $([math]::Round($r.metrics.fps,1)) fps" }}
exit $code

