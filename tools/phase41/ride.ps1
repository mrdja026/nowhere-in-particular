param([Parameter(Mandatory)][ValidatePattern('^[A-Za-z0-9_-]+$')][string]$Build,
 [Parameter(Mandatory)][ValidatePattern('^[A-Za-z0-9_-]+$')][string]$Run,
 [ValidatePattern('^[A-Za-z0-9_-]+$')][string]$Trial='survey',
 [int]$Width=2560,[int]$Height=1440,[int]$Seed=711,
 [ValidatePattern('^[A-Za-z0-9_-]+$')][string]$PrintSource,
 [ValidatePattern('^[A-Za-z0-9_-]+$')][string]$Replay,[switch]$Scaled,[switch]$Sync,[switch]$Dry,[switch]$OldMix,[switch]$Atomic,[switch]$OldWater,[switch]$LayerSky,[switch]$Settle,[switch]$PilotOnly,[switch]$ShortQueue,[switch]$OldMotor,[switch]$Simple,[switch]$Stock,[switch]$FullMirrors,[switch]$NoCounters)
$ErrorActionPreference='Stop'
$root=Split-Path (Split-Path $PSScriptRoot)
$bin=Join-Path $root "Builds/Test/Phase41/$Build"
$exe=Join-Path $bin 'Nowhere.exe'
$dir=Join-Path $root "evidence/phase41/$Run"
if(Test-Path $dir){throw 'Use a new run name'}
if($Replay){
 $spec=Get-Content "$root/evidence/phase41/$Replay/scenario.json" -Raw | ConvertFrom-Json
 $Trial=$spec.trial; $Seed=$spec.seed; $Width=$spec.width; $Height=$spec.height
 if(!$PSBoundParameters.ContainsKey("NoCounters") -and $spec.noCounters){$NoCounters=$true}
 if(!$PrintSource -and $spec.printSource){$PrintSource=$spec.printSource}
 $ShortQueue=[bool]$spec.shortQueue;$OldMotor=[bool]$spec.oldMotor;$Simple=[bool]$spec.simple; $Stock=[bool]$spec.stock; $FullMirrors=[bool]$spec.fullMirrors; $PilotOnly=[bool]$spec.pilotOnly; $Settle=[bool]$spec.settle; $OldWater=$spec.oldWater; $LayerSky=$spec.layerSky; $Scaled=$spec.scaled; $Sync=$spec.sync; $Dry=$spec.dry; $OldMix=$spec.oldMix; $Atomic=$spec.atomic
}
if($Trial -cnotin 'winter','garage','alder','nostalgia','footing','wear','listenbank','squall','ramble','passage','stride','contact','survey4','sabotage','repair','film','listen','depth','wild','sky','soak','body','ab','glass','park','survey','views','fault','video','brake','restart','field','cross','sound','upload','passes','backroads','loop','repeat','reverse'){throw 'Unknown scenario'}
if($Trial -eq 'restart' -and !$PrintSource){throw 'Provide -PrintSource or replay a restart with a recorded source'}
if($PrintSource -and $PrintSource -notmatch '^[A-Za-z0-9_-]+$'){throw 'Invalid print source'}
New-Item -ItemType Directory $dir | Out-Null
Get-FileHash $exe,"$bin/Nowhere_Data/Managed/NIP.dll" | ConvertTo-Json | Set-Content "$dir/hashes.json"
$prints="$dir/prints"
if($PrintSource){
 if($Trial -ne 'restart'){throw 'Restart only'}
 Copy-Item -LiteralPath "$root/evidence/phase41/$PrintSource/prints" -Destination $prints -Recurse
}
@{shortQueue=[bool]$ShortQueue;oldMotor=[bool]$OldMotor;simple=[bool]$Simple;stock=[bool]$Stock;fullMirrors=[bool]$FullMirrors;seed=$Seed;pilotOnly=[bool]$PilotOnly;settle=[bool]$Settle;layerSky=[bool]$LayerSky;oldWater=[bool]$OldWater;noCounters=[bool]$NoCounters;printSource=$PrintSource;replay=$Replay;trial=$Trial;width=$Width;height=$Height;scaled=[bool]$Scaled;sync=[bool]$Sync;dry=[bool]$Dry;oldMix=[bool]$OldMix;atomic=[bool]$Atomic;build=$Build;startUTC=[DateTime]::UtcNow.ToString('o')} | ConvertTo-Json | Set-Content "$dir/scenario.json"
$sample=$null
if(!$NoCounters -and $Trial -in 'alder','upload','cross','loop','repeat','reverse','passes','backroads'){
 $sample=Start-Job -FilePath "$PSScriptRoot/memory.ps1" -ArgumentList $dir,$exe
}
$watch=[Diagnostics.Stopwatch]::StartNew()
& $exe -screen-width $Width -screen-height $Height -screen-fullscreen 0 -popupwindow -logFile "$dir/player.log" -nipOut $dir -nipAlbum $prints -nipSeed $Seed -nipTrial $Trial -leadFrames $(if($ShortQueue){1}else{-1}) -motor $(if($OldMotor){'original'}else{'engine41'}) -finish $(if($Simple){'plain'}else{'coated'}) -nipCab $(if($Stock){'stock'}else{'artisan'}) -mirrors $(if($FullMirrors){'full'}else{'lean'}) -pilotOnly ([int][bool]$PilotOnly) -settle ([int][bool]$Settle) -runoff $(if($OldWater){"old"}else{"new"}) -skylight $(if($LayerSky){"layer"}else{"volume"}) -nipAtomic ([int][bool]$Atomic) -nipMix $(if($OldMix){"old"}else{"new"}) -nipDry ([int][bool]$Dry) -nipScale ([int][bool]$Scaled) -nipSync ([int][bool]$Sync) | Out-Null
$code=$LASTEXITCODE
"Exit $code after $($watch.Elapsed.TotalSeconds) s" | Tee-Object "$dir/process.log"
if($sample){
 Wait-Job $sample -Timeout 4 | Out-Null
 Receive-Job $sample -ErrorAction Continue | Set-Content "$dir/sampler.log"
 Remove-Job $sample -Force
}
if(!(Test-Path "$dir/checks.tsv")){throw 'No assertions'}
Get-Content "$dir/checks.tsv" | Select-Object -Last 5
if(Select-String -Path "$dir/player.log" -Pattern "Exception:|CollisionMeshData|Fatal error|Assertion failed"){throw "Review player log"}
if($code -or (Select-String -Path "$dir/checks.tsv" -Pattern '^FAIL')){throw 'Player regression'}
