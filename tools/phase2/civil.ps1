param([Parameter(Mandatory)][ValidatePattern('^[A-Za-z0-9_-]+$')][string]$Run)
$ErrorActionPreference='Stop'
$root=Split-Path (Split-Path $PSScriptRoot)
$base='C:/Program Files/Unity/Hub/Editor/6000.3.20f1/Editor/Data'
$mono="$base/MonoBleedingEdge"
$lib="$mono/lib/mono/4.5"
$dir=Join-Path $root "evidence/phase2/civil-$Run"
New-Item -ItemType Directory $dir | Out-Null
$former=$env:MONO_PATH
Push-Location $dir
try {
 $env:MONO_PATH="$base/Managed/UnityEngine"
 $inputs=@("$PSScriptRoot/civil.cs","$root/Test/Assets/Lab/Atlas.cs","$root/Test/Assets/Lab/Strait.cs","$root/Test/Assets/Lab/StraitSurvey.cs")
 Get-FileHash $inputs | ConvertTo-Json | Set-Content inputs.json
 dotnet "$base/DotNetSdkRoslyn/csc.dll" -nologo -noconfig -nostdlib -r:"$lib/mscorlib.dll" -r:"$lib/System.dll" -r:"$lib/System.Core.dll" -r:"$lib/Facades/netstandard.dll" -r:"$env:MONO_PATH/UnityEngine.CoreModule.dll" -out:survey.exe @inputs
 if($LASTEXITCODE){throw 'Civil audit failed compilation'}
 & "$mono/bin/mono.exe" survey.exe
 if($LASTEXITCODE){throw 'Civil audit failed'}
 Import-Csv stress.csv | Group-Object variant | ForEach-Object {
  $group=$_.Group
  $_.Name
  foreach($field in 'peak_grade','min_radius_m','min_join_angle','max_join_angle','peak_join_gap_m','max_bridge_error_m','landmark_road_gap_min_m','max_branch_pad_delta_m'){
   $metric=$group|Measure-Object $field -Minimum -Maximum
   "$field  $($metric.Minimum)..$($metric.Maximum)"
  }
 }
} finally {
 $env:MONO_PATH=$former
 Pop-Location
}
