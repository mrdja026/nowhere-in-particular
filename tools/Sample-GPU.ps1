param([Parameter(Mandatory)][ValidatePattern('^[a-zA-Z0-9_-]+$')][string]$Run)
$root=Split-Path $PSScriptRoot
$folder=Join-Path $root "evidence/phase0/$Run"
$exe=Join-Path $root 'Builds/Test/Nowhere.exe'
$deadline=(Get-Date).AddMinutes(2)
do {
 Start-Sleep -Milliseconds 200
 $player=Get-Process Nowhere -ErrorAction SilentlyContinue | Where-Object {$_.Path -eq $exe} | Select-Object -First 1
}until (($player -and (Test-Path "$folder/player.log")) -or (Get-Date) -gt $deadline)
if(!$player){throw 'No lab player'}
$targetId=$player.Id
$csv=Join-Path $folder 'process-memory.csv'
if(Test-Path $csv){throw 'Already sampled'}
do{
 $s=Get-Counter -Counter '\GPU Process Memory(*)\Dedicated Usage','\GPU Process Memory(*)\Shared Usage' -ErrorAction SilentlyContinue
 $rows=$s.CounterSamples | Where-Object {$_.InstanceName -like "pid_${targetId}_*" -and $_.Status -eq 0}
 $player.Refresh()
 if($rows -and !$player.HasExited){
  $d=$rows | Where-Object {$_.Path -like '*dedicated usage'} | Measure-Object -Property CookedValue -Sum
  $shared=$rows | Where-Object {$_.Path -like '*shared usage'} | Measure-Object -Property CookedValue -Sum
  $case=Get-Content "$folder/player.log" -Tail 12 | Where-Object {$_ -match '^Field Lab starts '} | Select-Object -Last 1
  [pscustomobject]@{utc=[datetime]::UtcNow.ToString("o");pid=$targetId;dedicated_bytes=$d.Sum;shared_bytes=$shared.Sum;working_set=$player.WorkingSet64;private_bytes=$player.PrivateMemorySize64;cpu_seconds=$player.TotalProcessorTime.TotalSeconds;last_label=$case} | Export-Csv -LiteralPath $csv -Append
 }
 Start-Sleep -Milliseconds 300
}until ($player.HasExited -or (Get-Date) -gt $deadline)
if(Test-Path $csv){Get-Content $csv -Tail 2}
