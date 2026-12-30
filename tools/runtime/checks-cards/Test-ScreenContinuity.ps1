[CmdletBinding()]
param(
    [Parameter(Mandatory=$true)][string]$Bin,
    [Parameter(Mandatory=$true)][string]$Output,
    [ValidateSet('all','local','local-mid','main','usual','extra','bend','bend-mid','handoff','offset')]
    [string]$Mode='all'
)
# Build the CardLab runtime first. This test uses a dedicated executable and
# isolated profiles, plus synthetic cursor, monitor and fullscreen samples.
$ErrorActionPreference='Stop'
$repo=(Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '..\..\..')).Path
$Bin=(Resolve-Path -LiteralPath $Bin).Path
$obj=Join-Path $Bin 'obj'
$dest=Join-Path ($ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($Output)) 'screens-final'
if(Test-Path -LiteralPath $dest){throw "Use a fresh output folder. $dest already exists."}
$runtime=@('Content','Companions','paw_raster.dll','paw_packs.dll')
$generated=@('obj\AnimalBook.g.cs','obj\MediaIndex.g.cs','obj\PackRuntime.g.cs')
foreach($item in ($runtime+$generated)){
    $src=Join-Path $Bin $item
    if(!(Test-Path -LiteralPath $src)){throw "Missing $src. Build with -CardLab first."}
    if($dest.StartsWith($src+'\',[StringComparison]::OrdinalIgnoreCase)){throw "Keep the output outside $src"}
}
[void][IO.Directory]::CreateDirectory($dest)
Write-Host $dest
foreach($item in $runtime){
    Copy-Item -LiteralPath (Join-Path $Bin $item) -Destination (Join-Path $dest $item) -Recurse
}
$exe=Join-Path $dest 'CardScreenContinuity.exe'
$compiler="$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$opts=@('/nologo','/utf8output','/unsafe','/platform:x64','/codepage:65001','/optimize+',
    '/define:PAW_ANIMALS;PAW_PACKS;PAW_SPLIT;PAW_ANIMAL_LAB;PAW_CARD_LAB;PAW_RUST')
$sources=@('src\*.cs','src\Pocket\*.cs','tools\animals\*.cs',
    "$obj\AnimalBook.g.cs","$obj\MediaIndex.g.cs","$obj\PackRuntime.g.cs",
    "$PSScriptRoot\CardPerformanceChecks.cs","$PSScriptRoot\CardScreenContinuity.cs")
Push-Location -LiteralPath $repo
try{
    & $compiler @opts /target:exe /main:CardScreenContinuity "/out:$exe" @sources
    if($LASTEXITCODE){throw 'Could not build CardScreenContinuity.'}
}finally{Pop-Location}
$steps=if($Mode -eq 'all'){@('local','local-mid','bend','bend-mid','main','usual','extra')}else{@($Mode.ToLowerInvariant())}
$failed=@()
foreach($step in $steps){
    Write-Host "Running $step"
    & $exe $step | Tee-Object -FilePath (Join-Path $dest ($step+'.log'))
    if($LASTEXITCODE){$failed+=$step}
}
if($failed.Count){throw "Continuity checks failed in $($failed -join ', '). See $dest"}
