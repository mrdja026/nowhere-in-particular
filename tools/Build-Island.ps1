param([Parameter(Mandatory)][ValidatePattern('^[A-Za-z0-9_-]+$')][string]$Run,[switch]$Tests)
$ErrorActionPreference='Stop'
$root=Split-Path $PSScriptRoot
Push-Location $root
try {
 $editor='C:/Program Files/Unity/Hub/Editor/6000.3.20f1/Editor/Unity.exe'
 $folder=Join-Path $root "evidence/phase1/$Run"
 if(Test-Path $folder){throw 'Choose an unused build log directory'}
 New-Item -ItemType Directory $folder | Out-Null
 if(Test-Path "Builds/Test/Phase1/Nowhere.exe"){throw "Delivered player protected"}
 python tools/revision.py
 if($LASTEXITCODE){throw 'Source identification failed'}
 unity run Test --timeout 1800 -- -executeMethod IslandBuild.Build -logFile "$folder/build.log"
 if($LASTEXITCODE){throw "Build failed, inspect $folder/build.log"}
 if($Tests){
  foreach($test in 'EditMode','PlayMode'){
   & $editor -batchmode -projectPath "$root/Test" -runTests -testPlatform $test -testResults "$folder/$test.xml" -logFile "$folder/$test.log" | Out-Host
   "$test exit code $LASTEXITCODE"
   Get-Content "$folder/$test.xml" -TotalCount 2
   if($LASTEXITCODE -ne 0){throw "$test failed"}
  }
 }
} finally {python tools/sanitize_logs.py $Run phase1; Pop-Location}
