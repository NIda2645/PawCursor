param([string]$Suite='')
$ErrorActionPreference='Stop'
Push-Location $PSScriptRoot
try {
    $compiler = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
    New-Item -ItemType Directory -Path bin -Force | Out-Null
    $resources = @(Get-ChildItem .\tools\animals\sounds\pal-*.wav,.\sounds\*.wav,.\assets\*.png,.\assets\*.bin -File | ForEach-Object { "/resource:$($_.FullName),$($_.Name)" })
    $resources += Get-ChildItem -Path .\assets\brand\pawcursor-horizontal*.png,.\src\cat.ico -File | ForEach-Object { "/resource:$($_.FullName),$($_.Name)" }
    & $compiler /nologo /define:PAW_ANIMALS /unsafe /codepage:65001 /optimize+ /platform:x64 /target:exe /main:Pocket.Verify /win32icon:src\cat.ico "/out:bin\Checks.exe" @resources 'src\*.cs' 'src\Pocket\*.cs' 'checks\*.cs' 'tools\animals\*.cs' 'tools\animals\generated\AnimalBook.g.cs'
    if ($LASTEXITCODE) {throw 'Build failed'}
    if ($Suite) { & .\bin\Checks.exe $Suite } else { & .\bin\Checks.exe }
    if ($LASTEXITCODE) { throw 'Validation failed' }
} finally { Pop-Location }
