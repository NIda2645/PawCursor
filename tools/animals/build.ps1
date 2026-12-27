param([string]$OutputDir='', [string]$Recipes='', [switch]$Check, [switch]$Samples, [switch]$Film, [switch]$Audio, [switch]$Motion, [switch]$Reel)
$ErrorActionPreference='Stop'
$repo=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
if(!$OutputDir){$OutputDir=Join-Path $repo 'bin\animals'}
if(!$Recipes){$Recipes=Join-Path $PSScriptRoot 'recipes'}
$dest=[IO.Path]::GetFullPath($OutputDir)
$lab=$dest
$generated=Join-Path $lab 'AnimalBook.g.cs'
$dir=Join-Path $lab 'review'
foreach($p in @($dest,$lab,$dir)){[void][IO.Directory]::CreateDirectory($p)}
$timer=[Diagnostics.Stopwatch]::StartNew()
$python=Get-Command python.exe -ErrorAction SilentlyContinue
if($python -and ($env:GITHUB_ACTIONS -eq 'true' -or !(Get-Command py.exe -ErrorAction SilentlyContinue))){
    & $python.Source (Join-Path $PSScriptRoot 'catalog.py') $generated --recipes $Recipes
}else{
    & py -3.12 (Join-Path $PSScriptRoot 'catalog.py') $generated --recipes $Recipes
}
if($LASTEXITCODE){throw 'Please check the recipes.'}
$compiler="$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$resources=@(Get-ChildItem -Path "$repo/sounds/*.wav","$PSScriptRoot/sounds/pal-*.wav","$repo/assets/Shelf.png","$repo/assets/Parts.bin","$repo/assets/cat*.png","$repo/assets/brand/pawcursor-horizontal*.png","$repo/src/cat.ico" -File |
    Sort-Object Name | ForEach-Object {"/resource:$($_.FullName),$($_.Name)"})
$opts=@('/nologo','/unsafe','/codepage:65001','/optimize+','/platform:x64','/define:PAW_ANIMALS;PAW_ANIMAL_LAB',"/win32icon:$repo\src\cat.ico")
$files=@("$repo\src\*.cs","$repo\src\Pocket\*.cs","$PSScriptRoot\*.cs",$generated)
$exe=Join-Path $dest 'PawCursor-Animals.exe'
& $compiler @opts /target:winexe /main:DesktopCat "/out:$exe" @resources @files
if($LASTEXITCODE){throw 'Animal build failed. Close the local test copy if it is running.'}
Write-Output ("Created {0} in {1:N2} s" -f $exe,$timer.Elapsed.TotalSeconds)
if($Check -or $Samples -or $Film -or $Audio -or $Motion -or $Reel) {
    $tests=Join-Path $lab 'Samples.exe'
    & $compiler @opts /target:exe /main:AnimalAudit "/out:$tests" @resources @files "$PSScriptRoot\tests\*.cs"
    if($LASTEXITCODE){throw 'Sample build failed'}
    $what=@($dir)
    if($Audio -and !$Check){$what+='--audio'}
    if($Samples){$what+='--samples'}
    if($Motion){$what+='--motion'}
    if($Film -or $Reel){
        $env:PAW_REVIEW_ENCODER=(Get-Command ffmpeg.exe -ErrorAction SilentlyContinue | Select-Object -First 1 -ExpandProperty Source)
        if(!$env:PAW_REVIEW_ENCODER){$env:PAW_REVIEW_ENCODER=(& py -3.12 -c "import imageio_ffmpeg; print(imageio_ffmpeg.get_ffmpeg_exe())")}
        if(!$env:PAW_REVIEW_ENCODER){throw 'Film requires ffmpeg.exe or imageio_ffmpeg'}
        if($Film){$what+='--film'}
        if($Reel){$what+='--reel'}
    }
    if($Check){$what+='--check'}
    & $tests @what
    if($LASTEXITCODE){throw 'Review failed'}
}
Write-Output ('Completed in {0:N2} s' -f $timer.Elapsed.TotalSeconds)
