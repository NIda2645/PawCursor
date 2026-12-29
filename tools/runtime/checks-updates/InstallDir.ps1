# Run against the locally built MSI. Only inspect the package and resolve paths.
# No installation, registry writes or shortcuts are performed.
param([Parameter(Mandatory=$true)][string]$Msi)
$ErrorActionPreference='Stop'
$path=(Get-Item -LiteralPath $Msi).FullName
$installer=New-Object -ComObject WindowsInstaller.Installer
$installer.UILevel=2
$db=$installer.OpenDatabase($path,0)
function Read-PackageValue([string]$Query) {
    $view=$db.OpenView($Query)
    try {
        [void]$view.Execute()
        $record=$view.Fetch()
        if(!$record){throw "Missing MSI entry for $Query"}
        $record.StringData(1)
    } finally { [void]$view.Close() }
}
function Assert-PackageValue($Expected,$Actual) {
    if ($Expected -ne $Actual){throw "Expected '$Expected', got '$Actual'."}
}
Assert-PackageValue 'APPDIR' (Read-PackageValue "SELECT Value FROM Property WHERE Property='WIXUI_INSTALLDIR'")
Assert-PackageValue 'BrowseDlg' (Read-PackageValue "SELECT Argument FROM ControlEvent WHERE Dialog_='InstallDirDlg' AND Control_='ChangeFolder' AND Event='SpawnDialog'")
$key='Software\miniongk\PawCursor\Setup'
Assert-PackageValue '[APPDIR]' (Read-PackageValue "SELECT Value FROM Registry WHERE Root=1 AND ``Key``='$key' AND Name='InstallDir'")
Assert-PackageValue 'PreviousInstallFolder' (Read-PackageValue "SELECT Signature_ FROM AppSearch WHERE Property='PAW_SAVED_APPDIR'")
Assert-PackageValue '18' (Read-PackageValue "SELECT Type FROM RegLocator WHERE Signature_='PreviousInstallFolder' AND Root=1 AND ``Key``='$key' AND Name='InstallDir'")
foreach($table in 'InstallUISequence','InstallExecuteSequence'){
    $order=foreach($action in 'AppSearch','SetAPPDIR','CostInitialize'){
        [int](Read-PackageValue "SELECT Sequence FROM $table WHERE Action='$action'")
    }
    if($order[0] -ge $order[1] -or $order[1] -ge $order[2]){throw "Unexpected directory resolution order in $table"}
}
$restore=Read-PackageValue "SELECT Condition FROM InstallExecuteSequence WHERE Action='SetAPPDIR'"
Assert-PackageValue $restore (Read-PackageValue "SELECT Condition FROM InstallUISequence WHERE Action='SetAPPDIR'")

function Test-InstallFolder([string]$Saved,[string]$Explicit,[string]$Expected) {
    # Ignore installed products and supply the AppSearch result in memory.
    $session=$installer.OpenPackage($path,1)
    try {
        if($Saved){$session.Property('PAW_SAVED_APPDIR')=$Saved}
        if($Explicit){$session.Property('APPDIR')=$Explicit}
        if($session.EvaluateCondition($restore) -eq 1){Assert-PackageValue 1 ($session.DoAction('SetAPPDIR'))}
        foreach($action in 'CostInitialize','FileCost','CostFinalize','SetARPINSTALLLOCATION'){
            Assert-PackageValue 1 ($session.DoAction($action))
        }
        Assert-PackageValue $Expected ($session.TargetPath('APPDIR'))
        Assert-PackageValue ($Expected+'Content\') ($session.TargetPath('CONTENT'))
        Assert-PackageValue $Expected ($session.Property('ARPINSTALLLOCATION'))
        # Exercise the same target change as the path picker after costing.
        $chosen=Join-Path $env:TEMP 'PawCursor Test\新位置\'
        $session.TargetPath('APPDIR')=$chosen
        Assert-PackageValue ($chosen+'Content\') ($session.TargetPath('CONTENT'))
    } finally { [void][Runtime.InteropServices.Marshal]::FinalReleaseComObject($session) }
}
$default=Join-Path $env:LOCALAPPDATA 'PawCursorApp\'
$previous=Join-Path $env:TEMP 'My Apps\PawCursor\'
$other=Join-Path $env:TEMP '自定义目录\Paw Cursor'
Test-InstallFolder '' '' $default
Test-InstallFolder $previous '' $previous
Test-InstallFolder '' $other ($other+'\')
Test-InstallFolder $previous $other ($other+'\')
Write-Output 'PASS MSI folder picker, saved path, explicit overrides and content paths.'
