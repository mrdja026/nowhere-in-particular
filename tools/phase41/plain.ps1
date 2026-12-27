param([Parameter(Mandatory)][ValidateSet('Moraine','FellCopy')][string]$Build,
 [Parameter(Mandatory)][ValidatePattern('^plain[A-Za-z0-9]+$')][string]$Run)
# Ordinary interactive entry. No seed, pilot, trial, replay or saved journey.
$ErrorActionPreference='Stop'
$root=Split-Path (Split-Path $PSScriptRoot)
$folder=Join-Path $root "evidence/phase41/$Run"
$bin=Join-Path $root "Builds/Test/Phase41/$Build"
$exe=Join-Path $bin 'Nowhere.exe'
New-Item -ItemType Directory -Path $folder | Out-Null
$start=[DateTime]::UtcNow
$log=Join-Path $folder 'player.log'
$alm=Join-Path $folder 'prints'
$arguments=@('-screen-fullscreen','0','-screen-width','1600','-screen-height','900','-logFile',('"{0}"' -f $log),'-nipOut',('"{0}"' -f $folder),'-nipAlbum',('"{0}"' -f $alm))
$player=Start-Process -FilePath $exe -WorkingDirectory $bin -ArgumentList $arguments -PassThru -WindowStyle Hidden
$ready=$false
do{
 Start-Sleep -Milliseconds 500
 $player.Refresh()
 if($player.HasExited){break}
 if((Test-Path $log) -and (Select-String -Quiet -Path $log -SimpleMatch 'FieldBeds loaded 30/30')){$ready=$true;break}
}while(([DateTime]::UtcNow-$start).TotalSeconds -lt 60)
Start-Sleep -Seconds 7
$player.Refresh()
$open=(-not $player.HasExited) -and ($player.Path -eq $exe)
$alive=$open -and $player.Responding
. "$PSScriptRoot/window.ps1"
$message=$open -and (Request-FellWindowClose $player.Id $Build $Run)
$end=$player.WaitForExit(20000)
$code=if($end){$player.ExitCode}else{$null}
@{pid=$player.Id;build=$Build;started=$start.ToString("o");observed=[DateTime]::UtcNow.ToString("o");ready=$ready;responding=$alive;closed=$message;exited=$end;exitCode=$code;parameters=$arguments} | ConvertTo-Json | Tee-Object -FilePath "$folder/startup.json"
if(!$end -or !$alive -or !$ready -or $code -ne 0){throw "Check $Run, PID $($player.Id)"}
foreach($line in 'Silva loaded. 11 meshes','Cutbank: 15 road maps loaded','FieldBeds loaded 30/30','Engine41 loaded idle, pull and lift','Input System module state changed to: Shutdown.'){
 if(!(Select-String -Path $log -Quiet -SimpleMatch $line)){throw "Missing $line"}
}
if(Select-String -Path $log -Pattern 'Exception:|Fatal error|Assertion failed|CollisionMeshData|Shader error'){throw 'Player log errors'}
Write-Output "PASS $Run"
