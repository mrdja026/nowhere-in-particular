param([Parameter(Mandatory)][ValidatePattern('^[A-Za-z0-9_-]+$')][string]$Run,
 [ValidateSet('look','full','native','scaled','film','film67','reopen')][string]$Trial='full',
 [int]$Width=2560,[int]$Height=1440,[int]$Seed=711,[ValidatePattern('^[A-Za-z0-9_-]+$')][string]$PrintSource)
$ErrorActionPreference='Stop'
$root=Split-Path (Split-Path $PSScriptRoot)
$exe=Join-Path $root 'Builds/Test/Phase1/Nowhere.exe'
$dir=Join-Path $root "evidence/phase2/$Run"
if(Test-Path $dir){throw "Choose unused run name"}
New-Item -ItemType Directory $dir | Out-Null
Get-FileHash $exe,(Join-Path $root 'Builds/Test/Phase1/Nowhere_Data/Managed/NIP.dll') | ConvertTo-Json | Set-Content "$dir/hashes.json"
$prints=if($Trial -eq 'reopen' -and $PrintSource){Join-Path $root "evidence/phase2/$PrintSource/prints"}else{"$dir/prints"}
& $exe -screen-width $Width -screen-height $Height -screen-fullscreen 0 -popupwindow -logFile "$dir/player.log" -nipOut $dir -nipAlbum "$prints" -nipSeed $Seed -nipTrial $Trial | Out-Host
$code=$LASTEXITCODE
"Exit $code" | Tee-Object "$dir/process.log"
if(Test-Path "$dir/checks.tsv"){Get-Content "$dir/checks.tsv"}
exit $code
