[CmdletBinding()]
param(
    [Parameter(Mandatory=$true)][string]$Bin,
    [Parameter(Mandatory=$true)][string]$Output,
    [switch]$Full,
    [switch]$SkipHost
)
$ErrorActionPreference='Stop'
$Bin=(Resolve-Path -LiteralPath $Bin).Path
$dest=Join-Path ([IO.Path]::GetFullPath($Output)) ('checks-'+[Guid]::NewGuid().ToString('N'))
[void][IO.Directory]::CreateDirectory($dest)
$prevWire=$env:PAW_DISABLE_UPDATES
$prevFailure=$env:PAWCURSOR_TEST_ERROR
$env:PAW_DISABLE_UPDATES=1
$env:PAWCURSOR_TEST_ERROR=Join-Path $dest 'desktop-error.log'
$summary=Join-Path $dest 'result.csv'
'check,seconds,exitCode'|Set-Content -LiteralPath $summary -Encoding UTF8
$failed=[System.Collections.Generic.List[string]]::new()

# One dedicated process per check. Use an explicit allowlist: new local
# harnesses can require special arguments or have a different lifetime.
function Invoke-AlbumCheck {
    param([string]$Program,[string]$Name,[string[]]$Options=@(),[string]$Profile='')
    $out=Join-Path $dest $Name
    [void][IO.Directory]::CreateDirectory($out)
    if(!$Profile){$Profile=$out}
    $exe=Join-Path $Bin ($Program+'.exe')
    if(!(Test-Path -LiteralPath $exe -PathType Leaf)){throw "Missing $exe. Build with -CardLab -Tests first."}
    Write-Host "Running $Name"
    $time=[Diagnostics.Stopwatch]::StartNew()
    $stdout=Join-Path $out 'stdout.log'
    $stderr=Join-Path $out 'stderr.log'
    # Pocket.Verify takes a suite selector, never a profile directory.
    # Passing an unknown selector used to run zero checks and print PASS.
    $launch=@{}
    if($Program -eq 'PawCursor'){$launch.ArgumentList=@('--test')}
    elseif($Program -ne 'Pocket.Verify'){$launch.ArgumentList=@('"'+$Profile+'"')+$Options}
    $p=Start-Process -FilePath $exe -WorkingDirectory $Bin @launch -WindowStyle Hidden -Wait -PassThru -RedirectStandardOutput $stdout -RedirectStandardError $stderr
    $time.Stop()
    $t=$time.Elapsed.TotalSeconds.ToString('F2',[Globalization.CultureInfo]::InvariantCulture)
    $status=$p.ExitCode
    if($Program -eq 'Pocket.Verify' -and $status -eq 0 -and
       (!(Select-String -LiteralPath $stdout -Pattern '^[1-9]\d+ switches:' -Quiet) -or
        !(Select-String -LiteralPath $stdout -Pattern '^PASS  fullscreen cursor,' -Quiet) -or
        !(Select-String -LiteralPath $stdout -Pattern '^Duo frames [1-9]\d+,' -Quiet))){
        Write-Warning 'Pocket.Verify did not report desktop switches, fullscreen cursor recovery and duo frames.'
        $status=1
    }
    if($Program -eq 'AnimalAudit' -and $status -eq 0 -and
       !(Select-String -LiteralPath $stdout -Pattern '^Motion: [1-9]\d+ appearances, [1-9]\d+ commands, [1-9]\d+ sampled 3D frames\. Clipped=0\.' -Quiet)){
        Write-Warning 'AnimalAudit did not complete the 3D joint and motion checks.'
        $status=1
    }
    if($Name -eq 'Host-protection' -and $status -eq 0 -and
       (!(Select-String -LiteralPath $stdout -Pattern '^PASS mute an open album from tray' -Quiet) -or
        !(Select-String -LiteralPath $stdout -Pattern '^PASS reopened individual after retry' -Quiet))){
        Write-Warning 'Missing album sound or profile-retry checks.'
        $status=1
    }
    "$Name,$t,$status"|Add-Content -LiteralPath $summary -Encoding UTF8
    if($status -ne 0){
        $failed.Add($Name)
        Get-Content -LiteralPath $stdout -Tail 8
        Get-Content -LiteralPath $stderr -Tail 10
    }
    $p.Dispose()
}
try {
    Write-Host $dest
    foreach($test in @('PawCursor','StudioPackChecks','Pocket.Verify','CardChecks','CardVoiceChecks','CardVoiceActionChecks','CardStartupChecks',
        'CardStudioChecks','CardBalanceChecks','CardDailyChecks','CardJourneyChecks','CardFileLockChecks','CardShelfChecks','CardTideFlightChecks','CardTideSwimChecks','CardTrailChecks','CardTrailWakeChecks',
        'CardFlairChecks','CardFlairSpeciesChecks','CardHomeChecks','CardTideChecks','CardMythChecks','CardGestureChecks',
        'CardKappaChecks','CardJacketChecks','CardSurfaceChecks','CardInputChecks',
        'CardWearChecks','CardSkinChecks','CardWaterChecks','CardToyChecks','CardTideToyChecks','CardPhotoChecks')){
        $opt=@()
        if($Full -and $test -in @('CardWearChecks','CardSkinChecks','CardWaterChecks','CardToyChecks','CardPhotoChecks')){$opt+=@('--all')}
        if($Full -and $test -eq 'CardStudioChecks'){$opt+=@('--survey','--crowns','--catalog')}
        if($Full -and $test -eq 'CardSurfaceChecks'){$opt+=@('--full')}
        if($Full -and $test -eq 'CardTideChecks'){$opt+=@('fit-cards-sweep')}
        Invoke-AlbumCheck $test $test $opt
        if($Full -and $test -eq 'CardTideChecks'){
            # One sweep covers one group. The first pass also checks the
            # moving portraits and wearables of all 42 companions.
            foreach($group in 'sea','coast','fossil','lagoon','micro'){
                Invoke-AlbumCheck $test ('Tide-'+$group) @($group+'-sweep')
            }
        }
    }
    if(!$SkipHost){
        Invoke-AlbumCheck 'CardHostChecks' 'Host-protection' @('protection') (Join-Path $dest ('host-test-'+[Guid]::NewGuid().ToString('N')))
        $profileDir=Join-Path $dest ('host-test-'+[Guid]::NewGuid().ToString('N'))
        $phases=@('apply','reload','wardrobe','edited','restore')
        if($Full){$phases+=@('coverage','motion','screens','costumes','tall','tallstock','talllegacy','stockcaps')}
        foreach($phase in $phases){
            Invoke-AlbumCheck 'CardHostChecks' ('Host-'+$phase) @($phase) $profileDir
            if($failed.Contains(('Host-'+$phase)) -and $phase -in @('apply','reload','wardrobe','edited','restore')){break}
        }
    }
    if($Full){
        $capture=$env:PAW_CAPTURE
        $subset=$env:PAW_SUBSET
        try{
            $env:PAW_CAPTURE=$null
            $env:PAW_SUBSET=$null
            Invoke-AlbumCheck 'AnimalAudit' 'AnimalAudit' @('--grove',('"'+(Join-Path $Bin 'Companions')+'"'),'--check','--motion')
        }finally{
            $env:PAW_CAPTURE=$capture
            $env:PAW_SUBSET=$subset
        }
        Invoke-AlbumCheck 'CardNavigationChecks' 'Navigation' @('12','80','8203')
        Invoke-AlbumCheck 'CardWearMatrixChecks' 'WearFaces' @('--faces')
        Invoke-AlbumCheck 'CardWearMatrixChecks' 'WearHermit' @('--hermit')
        Invoke-AlbumCheck 'CardWearMatrixChecks' 'WearShark' @('--shark')
        Invoke-AlbumCheck 'CardHandoffChecks' 'Handoff'
        Invoke-AlbumCheck 'CardFlairRestChecks' 'RestGlow'
        Invoke-AlbumCheck 'CardMarineFlowChecks' 'MarineFlow' @('--all')
        Invoke-AlbumCheck 'CardWearFitChecks' 'WearFit'
        Invoke-AlbumCheck 'CardHomeMotionChecks' 'HomeLoft' @('--loft','--all')
        Invoke-AlbumCheck 'CardGestureRhythm' 'GestureRhythm' @() (Join-Path $dest 'GestureRhythm\rhythm.csv')
        Invoke-AlbumCheck 'CardGestureRhythm' 'GestureWake' @('--wake') (Join-Path $dest 'GestureWake\wake.csv')
        Invoke-AlbumCheck 'CardTrailStressChecks' 'TrailStress' @('--stress')
        Invoke-AlbumCheck 'CardHomeRoomChecks' 'HomeMotion' @('--turns')
        Invoke-AlbumCheck 'CardHomeRoomChecks' 'HomeTall' @('--tall')
        Invoke-AlbumCheck 'CardGestureChecks' 'GestureMotion' @('--motion')
        if(!$SkipHost){
            $clock=[Diagnostics.Stopwatch]::StartNew()
            & "$PSScriptRoot\Test-ScreenContinuity.ps1" -Bin $Bin -Output $dest -Mode all
            $t=$clock.Elapsed.TotalSeconds.ToString('F2',[Globalization.CultureInfo]::InvariantCulture)
            "ScreenContinuity,$t,0"|Add-Content -LiteralPath $summary -Encoding UTF8
        }
    }
    $report=Import-Csv -LiteralPath $summary
    Write-Host "$($report.Count) checks completed. Report in $summary"
    if($failed.Count -gt 0){throw ('Failed checks: '+($failed -join ', '))}
}finally{
    $env:PAW_DISABLE_UPDATES=$prevWire
    $env:PAWCURSOR_TEST_ERROR=$prevFailure
}
