# One-time preservation of files written by the five identified Play Mode runs.
$ErrorActionPreference='Stop'
$root=(Resolve-Path -LiteralPath (Split-Path (Split-Path $PSScriptRoot))).Path
$dest=Join-Path $root 'evidence\phase4\editorProof'
$plan=Get-Content -LiteralPath "$dest\plan.json" -Raw | ConvertFrom-Json
$profile=(Resolve-Path -LiteralPath "$HOME\AppData\LocalLow\NIPLab\NowherePhaseZeroTest").Path
$notes=Join-Path $profile 'FieldNotes'
$test=Join-Path $profile 'TestResults.xml'
$prior=Join-Path $root 'evidence\phase3\Headland\PlayMode.xml'
$archive=Join-Path $dest 'FieldNotes'
function Confirm-TestHash($file,$hash){
 if((Get-FileHash -LiteralPath $file -Algorithm SHA256).Hash -ne $hash){throw "Unexpected hash $file"}
}
if($plan.original -ne 'b2492ec2fd6f6fb95c4f97130a89c061d6dd2f3c2145378bda48e986e448d13a' -or $plan.result -ne '6cebd85df56b034b98a52b6acb39422a3890a083a71f9f161fd7f5c4026f237a'){throw 'XML identity'}
if((Test-Path "$dest\TestResults.xml") -or (Test-Path $archive)){throw 'Already archived'}
Confirm-TestHash $test $plan.result
Confirm-TestHash $prior $plan.original
foreach($path in $profile,$notes,$dest,$test){if((Get-Item -LiteralPath $path).Attributes -band [IO.FileAttributes]::ReparsePoint){throw 'Link'}}
$groups=$plan.items | Group-Object folder
if($groups.Count -ne 98 -or $plan.items.Count -ne 153){throw 'Wrong number of test artifacts'}
foreach($g in $groups){
 if($g.Name -notmatch '^20261227-[0-9]{6}-[0-9]{3}$'){throw 'Unexpected folder'}
 $src=(Resolve-Path -LiteralPath (Join-Path $notes $g.Name)).Path
 if((Split-Path $src) -ne $notes -or ((Get-Item -LiteralPath $src).Attributes -band [IO.FileAttributes]::ReparsePoint)){throw 'Not a diagnostic directory'}
 $children=@(Get-ChildItem -LiteralPath $src -Force)
 if($children.Count -ne $g.Count){throw 'Unexpected contents'}
 foreach($child in $children){
  if($child.PSIsContainer -or ($child.Attributes -band [IO.FileAttributes]::ReparsePoint) -or $child.Name -notin 'catalogue.json','commands.ndjson'){throw 'Unexpected file'}
  $entry=$g.Group | Where-Object {$_.name -eq $child.Name}
  Confirm-TestHash $child.FullName $entry.sha256
 }
}
New-Item -ItemType Directory -Path $archive | Out-Null
foreach($g in $groups){
 $src=(Resolve-Path -LiteralPath (Join-Path $notes $g.Name)).Path
 $to=Join-Path $archive $g.Name
 if((Split-Path $src) -ne $notes -or (Split-Path $to) -ne $archive -or (Test-Path $to)){throw 'Path check'}
 Move-Item -LiteralPath $src -Destination $to
 foreach($entry in $g.Group){Confirm-TestHash (Join-Path $to $entry.name) $entry.sha256}
}
Confirm-TestHash $test $plan.result
Move-Item -LiteralPath $test -Destination "$dest\TestResults.xml"
Confirm-TestHash "$dest\TestResults.xml" $plan.result
[IO.File]::Copy($prior,$test,$false)
Confirm-TestHash $test $plan.original
Write-Output 'Archived 153 test files and current report intact. Original report bytes restored.'
