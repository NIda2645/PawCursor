param(
    [Parameter(Mandatory=$true)][string]$Reference,
    [string]$Runtime='',
    [string]$ManagedRuntime='',
    [string]$Output=[IO.Path]::GetTempPath()
)
$ErrorActionPreference='Stop'
$compiler="$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if(!(Test-Path -LiteralPath $compiler -PathType Leaf)){throw 'The x64 .NET Framework compiler is required.'}

function Build-StudioReference([string]$Folder,[string]$Destination) {
    # Same options and input set as v2.3.0 build.ps1, writing to a private directory.
    Push-Location -LiteralPath $Folder
    try {
        $units=@('src\*.cs','src\Pocket\*.cs','tools\animals\*.cs','tools\animals\generated\AnimalBook.g.cs')
        $assets=@('sounds\*.wav','tools\animals\sounds\pal-*.wav','assets\Shelf.png','assets\Parts.bin',
                  'assets\brand\pawcursor-horizontal*.png','src\cat.ico','assets\cat*.png')
        $resources=@(Get-ChildItem -Path $assets -File | Sort-Object Name | ForEach-Object {"/resource:$($_.FullName),$($_.Name)"})
        & $compiler /nologo /unsafe /codepage:65001 /optimize+ /platform:x64 /target:winexe /win32icon:src\cat.ico /define:PAW_ANIMALS "/out:$Destination\PawCursor.exe" @resources @units
        if($LASTEXITCODE){throw 'Reference compilation failed.'}
    } finally {Pop-Location}
}

function Copy-StudioBuild([string]$Source,[string]$Destination,[bool]$WithContent) {
    $item=Get-Item -LiteralPath $Source
    if($item.PSIsContainer){
        $binary=Join-Path $item.FullName 'PawCursor.exe'
        if(!$WithContent -and !(Test-Path -LiteralPath $binary -PathType Leaf)){
            Build-StudioReference $item.FullName $Destination
            return
        }
    } else {$binary=$item.FullName}
    Copy-Item -LiteralPath $binary -Destination "$Destination\PawCursor.exe"
    if($WithContent){
        $folder=Split-Path -LiteralPath $binary
        Copy-Item -LiteralPath "$folder\paw_packs.dll" -Destination $Destination
        if($Destination -ne $gallery){Copy-Item -LiteralPath "$folder\paw_raster.dll" -Destination $Destination}
        [void][IO.Directory]::CreateDirectory("$Destination\Content")
        Get-ChildItem -LiteralPath "$folder\Content" -File -Filter '*.pawbase' |
            Copy-Item -Destination "$Destination\Content"
    }
}

$outRoot=$ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($Output)
$run=Join-Path $outRoot ('studio-baseline-'+[Guid]::NewGuid().ToString('N'))
$old=Join-Path $run 'reference'
$gallery=Join-Path $run 'gallery'
$new=Join-Path $run 'runtime'
[void][IO.Directory]::CreateDirectory($old)
[void][IO.Directory]::CreateDirectory($gallery)
[void][IO.Directory]::CreateDirectory($new)
Write-Output "Output $run"
Copy-StudioBuild $Reference $old $false
# Compare the new album-aware art with an independent managed build.
# Continue capturing v2.3.0 on the same thread for the historical report.
if($ManagedRuntime){Copy-StudioBuild $ManagedRuntime $gallery $true}
else {& "$PSScriptRoot\..\build.ps1" -Output $gallery -ReferenceRaster -Offline}
if($Runtime){Copy-StudioBuild $Runtime $new $true}
else {& "$PSScriptRoot\..\build.ps1" -Output $new -Offline}

& $compiler /nologo /target:exe /platform:x64 /codepage:65001 /optimize+ "/out:$run\StudioBaseline.exe" "$PSScriptRoot\StudioBaseline.cs"
if($LASTEXITCODE){throw 'Studio capture helper compilation failed.'}
# Keep both captures on one STA thread and one GDI+ instance. A new process
# per suite prevents font cache history from crossing languages or scales.
foreach($suite in 0..9){
    & "$run\StudioBaseline.exe" $old $new $suite $gallery
    if($LASTEXITCODE){throw "Paired capture failed in suite $suite."}
}
$before=@(Get-ChildItem -LiteralPath "$gallery\frames" -Filter '*.png' -File | Sort-Object Name)
$after=@(Get-ChildItem -LiteralPath "$new\frames" -Filter '*.png' -File | Sort-Object Name)
if($before.Count -ne 50 -or $after.Count -ne 50 -or (Compare-Object $before.Name $after.Name)){
    throw 'Incomplete frame set. Expected the same 50 named PNGs in each directory.'
}
$report=foreach($image in $before){
    $a=(Get-FileHash -LiteralPath $image.FullName -Algorithm SHA256).Hash
    $b=(Get-FileHash -LiteralPath "$new\frames\$($image.Name)" -Algorithm SHA256).Hash
    $legacy=(Get-FileHash -LiteralPath "$old\frames\$($image.Name)" -Algorithm SHA256).Hash
    [PSCustomObject]@{Frame=$image.Name;LegacySHA256=$legacy;LegacyMatch=($legacy -eq $b);ReferenceSHA256=$a;RuntimeSHA256=$b;Identical=($a -eq $b)}
}
$csvOptions=@{}
if($PSVersionTable.PSVersion.Major -lt 6){$csvOptions.NoTypeInformation=$true}
$report | Export-Csv -LiteralPath "$run\comparison.csv" -Encoding UTF8 @csvOptions
$failed=@($report | Where-Object { !$_.Identical })
if($failed.Count){
    $diff=Join-Path $run 'diff'
    [void][IO.Directory]::CreateDirectory($diff)
    foreach($frame in $failed.Frame){
        $source=$gallery
        Copy-Item -LiteralPath "$source\frames\$frame" -Destination "$diff\old-$frame"
        Copy-Item -LiteralPath "$new\frames\$frame" -Destination "$diff\new-$frame"
    }
    Write-Output ($failed.Frame -join ', ')
    throw "$($failed.Count) of 50 PNGs differ. See $run\comparison.csv"
}
Write-Output 'PASS 50/50 identical Studio PNGs, 5 locales, 2 theme/DPI combinations, 5 pages.'
