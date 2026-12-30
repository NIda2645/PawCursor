[CmdletBinding()]
param(
    [Parameter(Mandatory=$true)][string]$Bin,
    [Parameter(Mandatory=$true)][string]$Stage,
    [Parameter(Mandatory=$true)][string]$Output
)
$ErrorActionPreference='Stop'
$Bin=(Resolve-Path -LiteralPath $Bin).Path
$stageRoot=Join-Path ([IO.Path]::GetFullPath($Stage)) ('package-'+[Guid]::NewGuid().ToString('N'))
$zip=[IO.Path]::GetFullPath($Output)
if([IO.Path]::GetExtension($zip) -ine '.zip'){throw 'Output must be a zip path'}
if(Test-Path -LiteralPath $zip){throw "Output exists: $zip"}
[void][IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($zip))
$app=Join-Path $stageRoot 'PawCursor-伙伴卡册'
[void][IO.Directory]::CreateDirectory($app)
foreach($name in @('PawCursor.exe','paw_packs.dll','paw_raster.dll','LICENSE','NOTICE.txt','Rust-THIRD-PARTY.txt')){
    Copy-Item -LiteralPath (Join-Path $Bin $name) -Destination $app
}
$exe=Get-Item -LiteralPath (Join-Path $app 'PawCursor.exe')
if($exe.VersionInfo.ProductVersion -notmatch '-cards-local\.'){throw 'Expected a CardLab build'}
foreach($name in @('Companions','Content')){
    $dest=Join-Path $app $name
    [void][IO.Directory]::CreateDirectory($dest)
    $filter=if($name -eq 'Content'){'*.pawbase'}else{'*.paw'}
    $items=@(Get-ChildItem -LiteralPath (Join-Path $Bin $name) -File -Filter $filter)
    if(($name -eq 'Companions' -and $items.Length -ne 36) -or ($name -eq 'Content' -and $items.Length -ne 5)){
        throw "Unexpected package count: $name $($items.Length)"
    }
    foreach($item in $items){Copy-Item -LiteralPath $item.FullName -Destination $dest}
}
$how=Get-Content -LiteralPath "$PSScriptRoot\怎么玩.txt" -Encoding UTF8 -Raw
[IO.File]::WriteAllText((Join-Path $app '怎么玩.txt'),$how,[Text.UTF8Encoding]::new($true))
$package=Join-Path $stageRoot 'candidate.zip'
Compress-Archive -LiteralPath $app -DestinationPath $package -CompressionLevel Optimal
$unpack=Join-Path $stageRoot '全新解压 ①'
Expand-Archive -LiteralPath $package -DestinationPath $unpack
$copy=Join-Path $unpack (Split-Path -Leaf $app)
if(@(Get-ChildItem -LiteralPath $copy -Recurse -File).Count -ne 48){throw 'Incorrect ZIP file count'}
foreach($src in (Get-ChildItem -LiteralPath $app -Recurse -File)){
    $relative=$src.FullName.Substring($app.Length+1)
    if((Get-FileHash -LiteralPath $src.FullName).Hash -ne (Get-FileHash -LiteralPath (Join-Path $copy $relative)).Hash){
        throw "ZIP altered: $relative"
    }
}
$before=$env:PAWCURSOR_TEST_ERROR
$priorWire=$env:PAW_DISABLE_UPDATES
try{
    $env:PAW_DISABLE_UPDATES=1
    $env:PAWCURSOR_TEST_ERROR=Join-Path $stageRoot 'zip-smoke-error.log'
    # Use a different working directory to catch relative path mistakes.
    $p=Start-Process -FilePath "$copy\PawCursor.exe" -WorkingDirectory $stageRoot -ArgumentList '--test' -WindowStyle Hidden -Wait -PassThru
    if($p.ExitCode -ne 0){throw "Unpacked application test failed. Check $stageRoot"}
    $p.Dispose()
}finally{
    $env:PAWCURSOR_TEST_ERROR=$before
    $env:PAW_DISABLE_UPDATES=$priorWire
}
Copy-Item -LiteralPath $package -Destination $zip
$hash=(Get-FileHash -LiteralPath $zip -Algorithm SHA256).Hash
if($hash -ne (Get-FileHash -LiteralPath $package -Algorithm SHA256).Hash){throw 'Destination copy differs'}
[PSCustomObject]@{Path=$zip;Version=$exe.VersionInfo.ProductVersion;Bytes=(Get-Item -LiteralPath $zip).Length;SHA256=$hash;Files=48;Test='unpacked --test OK';Verification=$stageRoot}
