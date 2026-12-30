# Builds a self-contained HTML copy of the on-device catalogue.
# The C# renderer and its run-time packs are built by build.ps1 -Tests -CardLab.
param(
    [Parameter(Mandatory=$true)][string]$Atlas,
    [Parameter(Mandatory=$true)][string]$Output,
    [string]$FFmpeg='ffmpeg',
    [switch]$UseExistingWebp
)
$ErrorActionPreference='Stop'
$dir=(Resolve-Path -LiteralPath $Atlas).Path
$dest=[IO.Path]::GetFullPath($Output)
if([IO.Path]::GetExtension($dest) -ne '.html'){throw 'Expected an .html path.'}
[void][IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($dest))
$format=[Text.UTF8Encoding]::new($false)
$entries=[IO.File]::ReadAllLines((Join-Path $dir 'index.tsv'),$format)
if($entries.Length -lt 1){throw 'The illustrated index is empty.'}
if(!$UseExistingWebp){
    [void][IO.Directory]::CreateDirectory("$dir\web")
    & $FFmpeg -hide_banner -loglevel error -y -start_number 1 -i "$dir\cards\%03d.png" -frames:v $entries.Length -c:v libwebp -pix_fmt bgra -quality 89 -compression_level 4 -fps_mode passthrough -start_number 1 "$dir\web\%03d.webp"
    if($LASTEXITCODE){throw 'WebP export failed.'}
}
$template=[IO.File]::ReadAllText((Join-Path $PSScriptRoot 'atlas.template.html'),$format)
$chunks=$template -split '__PAW_DATA__'
if($chunks.Length -ne 2){throw 'Invalid HTML template.'}
$temp=Join-Path ([IO.Path]::GetDirectoryName($dest)) ([IO.Path]::GetRandomFileName())
try{
    $writer=[IO.StreamWriter]::new($temp,$false,$format)
    try{
        $writer.Write($chunks[0]+'[')
        $k=0
        foreach($row in $entries){
            $t=$row.Split([char]9)
            $k++
            if($t.Length -ne 12 -or [int]$t[0] -ne $k){throw "Unexpected entry $k"}
            $p=Join-Path $dir ('web\{0:000}.webp' -f $k)
            $pic=[Convert]::ToBase64String([IO.File]::ReadAllBytes($p))
            $fields=@($k,$t[4],$t[2],$t[5],[int]$t[6],$t[7],$t[8],$t[9],$t[10],$t[11],$pic)
            if($k -gt 1){$writer.Write(',')}
            $json=(ConvertTo-Json -InputObject $fields -Compress).Replace('<','\u003c').Replace('>','\u003e')
            $writer.WriteLine($json)
        }
        $writer.Write(']'+$chunks[1])
    }finally{$writer.Dispose()}
    if([IO.File]::Exists($dest)){[IO.File]::Replace($temp,$dest,[NullString]::Value)}
    else{[IO.File]::Move($temp,$dest)}
}finally{if([IO.File]::Exists($temp)){[IO.File]::Delete($temp)}}
Get-Item -LiteralPath $dest|Select-Object FullName,Length
