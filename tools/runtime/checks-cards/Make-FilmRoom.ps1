[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$Source,
    [Parameter(Mandatory)][string]$Manifest,
    [Parameter(Mandatory)][string]$Output,
    [string]$FFmpeg = 'ffmpeg'
)
# The manifest contains one row per local MP4. Only the output leaf name
# and the public captions go into the HTML. No external media is fetched.
$ErrorActionPreference='Stop'
$src=[IO.Path]::GetFullPath($Source)
$dest=[IO.Path]::GetFullPath($Output)
$utf8=[Text.UTF8Encoding]::new($false)
$films=[IO.File]::ReadAllText($Manifest,$utf8)|ConvertFrom-Json
$movieDir=Join-Path $dest '影片'
$imgDir=Join-Path $movieDir '封面'
[void][IO.Directory]::CreateDirectory($imgDir)
$seen=@{}
$items=@()
$i=0
foreach($row in $films){
    $i++
    $path=[IO.Path]::GetFullPath((Join-Path $src $row.path))
    if(!$path.StartsWith($src.TrimEnd('\','/')+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase) -or
       ![IO.File]::Exists($path) -or [IO.Path]::GetExtension($path) -ne '.mp4'){throw "Invalid source at row $i."}
    $file=[string]$row.file
    if(!$file -or $file.IndexOfAny([IO.Path]::GetInvalidFileNameChars()) -ge 0 -or $seen[$file]){throw "Invalid output name at row $i."}
    $seen[$file]=$true
    $out=Join-Path $movieDir ($file+'.mp4')
    $cover=Join-Path $imgDir ($file+'.webp')
    $info=& $FFmpeg -nostdin -hide_banner -i $path -map 0:v:0 -t 0.1 -f null NUL 2>&1|Out-String
    if($LASTEXITCODE -or $info -notmatch 'Duration: (\d+):(\d+):(\d+[.]\d+)'){throw "Duration unavailable at row $i."}
    $duration=[int]$Matches[1]*3600+[int]$Matches[2]*60+[double]::Parse($Matches[3],[CultureInfo]::InvariantCulture)
    $at=[double]$row.ss
    if($at -lt 0 -or $at -ge $duration){throw "Poster outside video at row $i."}
    $seek=$at.ToString('0.###',[CultureInfo]::InvariantCulture)
    $hash=(Get-FileHash -Algorithm SHA256 -LiteralPath $path).Hash
    if(!(Test-Path -LiteralPath $out)-or (Get-FileHash -Algorithm SHA256 -LiteralPath $out).Hash -ne $hash){
        Copy-Item -LiteralPath $path -Destination $out
        if((Get-FileHash -Algorithm SHA256 -LiteralPath $out).Hash -ne $hash){throw "Copy mismatch at row $i."}
    }
    & $FFmpeg -hide_banner -v error -nostdin -y -ss $seek -i $out -frames:v 1 -vf 'scale=1440:-2:flags=lanczos' -c:v libwebp -quality 86 $cover
    if($LASTEXITCODE -or !(Test-Path -LiteralPath $cover -PathType Leaf)){throw "Poster export at row $i failed."}
    $items+=[ordered]@{title=$row.title;group=$row.group;description=$row.description;audio=$info.Contains('Audio:');seconds=$duration;
        file=('影片/'+$file+'.mp4');cover=('影片/封面/'+$file+'.webp')}
}
if($items.Count -eq 0){throw 'No videos.'}
$template=[IO.File]::ReadAllText((Join-Path $PSScriptRoot 'films.template.html'),$utf8)
$json=(ConvertTo-Json -InputObject $items -Compress -Depth 4).Replace('<','\u003C')
if(!$template.Contains('__FILM_LIST__')){throw 'Missing film list.'}
$room=Join-Path $dest '伙伴放映室.html'
[IO.File]::WriteAllText($room,$template.Replace('__FILM_LIST__',$json),$utf8)
"Exported $($items.Count) videos to $room"
