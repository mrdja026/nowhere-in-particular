param([Parameter(Mandatory)][ValidatePattern('^[A-Za-z0-9_-]+$')][string]$Suffix)
$ErrorActionPreference='Stop'
$root=Join-Path (Split-Path (Split-Path $PSScriptRoot)) 'evidence/phase41'
$runner=Join-Path $PSScriptRoot 'ride.ps1'
$first="break$Suffix"
foreach($build in 'Talus','RidgeCopy'){
    $label=if($build -eq 'Talus'){$first}else{"repeatBreak$Suffix"}
    try{
        if($build -eq 'Talus'){& $runner $build $label sabotage 1920 1080 711}
        else{& $runner $build $label -Replay $first}
        throw 'Fault went undetected'
    }catch{
        if($_.Exception.Message -ne 'Player regression'){throw}
    }
    if((Get-Content "$root/$label/process.log") -notmatch '^Exit 2 '){throw "Unexpected exit $build"}
    $fails=@(Get-Content "$root/$label/checks.tsv" | Where-Object {$_ -match '^FAIL'})
    if($fails.Count -ne 2 -or $fails[0] -ne "FAIL`tgravel maps to a recorded gravel clip timber_06" -or $fails[1] -ne "FAIL`tsupporting road visible"){throw "Unexpected fault $build"}
    $positive="restore$build$Suffix"
    & $runner $build $positive -Replay check09
    $rows=Get-Content "$root/$positive/checks.tsv"
    if(!($rows -match 'recorded gravel clip gravel_06') -or !($rows -match 'supporting road visible')){throw 'Missing repairs'}
    Write-Output "PASS detected and restored $build"
}