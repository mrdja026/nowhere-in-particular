param([Parameter(Mandatory)][ValidatePattern('^[A-Za-z0-9_-]+$')][string]$Run,[switch]$Tests,[switch]$OnlyTests)
$ErrorActionPreference='Stop'
$root=Split-Path (Split-Path $PSScriptRoot)
Push-Location $root
$folder=Join-Path $root "evidence/phase41/$Run"
try {
 if((Test-Path $folder) -or (Test-Path "Builds/Test/Phase41/$Run")){throw 'Use a new run name'}
 New-Item -ItemType Directory $folder | Out-Null
 $created=$true
 $env:NIP_BUILD=$Run
 git rev-parse HEAD | Set-Content "$folder/head.txt"
 git status --short | Set-Content "$folder/changes.txt"
 if(!$OnlyTests){
   python tools/phase41/revision.py | Tee-Object "$folder/fingerprint.txt"
   if($LASTEXITCODE){throw 'Fingerprint failed'}
   unity run Test --timeout 1500 -- -executeMethod AtlasBuild.Build -logFile "$folder/build.log"
   if($LASTEXITCODE -or !(Test-Path "Builds/Test/Phase41/$Run/Nowhere.exe")){throw "Build failed, inspect $folder/build.log"}
 }
 if($Tests -or $OnlyTests){
   foreach($test in 'EditMode','PlayMode'){
     unity test Test --mode $test --output "$folder/$test.xml" --timeout 500 -- -logFile "$folder/$test.log"
     if(!(Test-Path "$folder/$test.xml")){throw "$test produced no verdict"}
     Get-Content "$folder/$test.xml" -TotalCount 2
     if($LASTEXITCODE -or ([xml](Get-Content "$folder/$test.xml" -Raw)).'test-run'.result -ne 'Passed'){$failed=$true}
   }
   if($failed){throw "Tests failed"}
 }
} finally {
 if($created){python tools/phase41/sanitize_logs.py $Run phase41}
 Pop-Location
}
