# Launch only to unused evidence paths, in one serial Windows queue.
param([Parameter(Mandatory)][ValidateSet('safety','journeys','profiles','extra','external')][string[]]$Groups)
$ErrorActionPreference='Stop'
$series=Get-Content -LiteralPath (Join-Path $PSScriptRoot 'series.json') -Raw | ConvertFrom-Json
$evidence=Join-Path (Split-Path (Split-Path $PSScriptRoot)) 'evidence/phase41'
$seen=@{}
$failed=@()
foreach($g in $Groups){
  foreach($definition in $series.$g){
    $name=($definition -split ' ')[0]
    if($seen.ContainsKey($name) -or (Test-Path -LiteralPath (Join-Path $evidence $name))){throw "Existing run $name"}
    $seen[$name]=$true
  }
}
foreach($g in $Groups){
  $build=if($g -eq 'external'){'RidgeCopy'}else{'Talus'}
  foreach($definition in $series.$g){
    $tokens=$definition -split ' '
    $spec=@{Build=$build;Run=$tokens[0]}
    if($tokens[1] -eq '-Replay'){
      $spec['Replay']=$tokens[2]
      $at=3
    }else{
      $spec['Trial']=$tokens[1]
      $spec['Width']=[int]$tokens[2]
      $spec['Height']=[int]$tokens[3]
      $spec['Seed']=[int]$tokens[4]
      $at=5
    }
    while($at -lt $tokens.Length){
      $key=$tokens[$at++].TrimStart('-')
      if($key -eq 'PrintSource'){$spec[$key]=$tokens[$at++]}
      elseif($key -in 'NoCounters','Settle','Scaled','Simple','Stock','OldMotor'){$spec[$key]=$true}
      else{throw "Unknown parameter $key"}
    }
    Write-Output "$build $definition"
    try{ & "$PSScriptRoot/ride.ps1" @spec }
    catch{
      $failed+=$tokens[0]
      Write-Output $_.Exception.Message
      if(!(Test-Path -LiteralPath "$evidence/$($tokens[0])/process.log")){throw}
    }
  }
}
if($failed.Length){throw "Player failures $failed"}