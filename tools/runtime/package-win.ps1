# Per-user MSI and a portable ZIP from the identical allowlisted file set.
# WiX 3.14.1 binaries live outside the project. No publisher key is used here.
param(
    [Parameter(Mandatory=$true)][string]$Build,
    [Parameter(Mandatory=$true)][string]$Samples,
    [Parameter(Mandatory=$true)][string]$OutDir,
    [Parameter(Mandatory=$true)][string]$Wix,
    [ValidateRange(1,65535)][int]$Iteration=1
)
$ErrorActionPreference='Stop'
$work=Join-Path $Build ('obj/setup-'+[guid]::NewGuid().ToString('N'))
$root=Join-Path $work 'PawCursor'
foreach($folder in @($OutDir,$work,$root,"$root/Content","$root/Examples/01-Dune","$root/Examples/02-Dusk","$root/Examples/03-Moon","$root/Examples/04-Stock")){
    [void][IO.Directory]::CreateDirectory($folder)
}
foreach($name in @('PawCursor.exe','paw_packs.dll','paw_raster.dll','LICENSE','NOTICE.txt','Rust-THIRD-PARTY.txt')){
    Copy-Item -LiteralPath "$Build/$name" -Destination $root
}
foreach($name in @('animals','pocket','voices','portraits','effects')){
    Copy-Item -LiteralPath "$Build/Content/$name.pawbase" -Destination "$root/Content"
}
Copy-Item -LiteralPath "$PSScriptRoot/QuickStart.zh.txt" -Destination "$root/QuickStart.txt"
Copy-Item -LiteralPath "$Samples/packs/paw.fennec-dune.paw" -Destination "$root/Examples/01-Dune"
Copy-Item -LiteralPath "$Samples/packs-v2/paw.fennec-dune.paw" -Destination "$root/Examples/02-Dusk"
Copy-Item -LiteralPath "$Samples/packs/paw.moon-fox.paw" -Destination "$root/Examples/03-Moon"
foreach($slot in @(0,16,256,281)){
    Copy-Item -LiteralPath "$Samples/stock/stock.slot-$slot.paw" -Destination "$root/Examples/04-Stock"
}
$stub="PawCursor-Runtime-Preview-$Iteration-Windows-x64"
$zip=Join-Path $OutDir "$stub-Portable.zip"
$msi=Join-Path $OutDir "$stub.msi"
function ConvertTo-RtfText([string]$Text) {
    $sb=[Text.StringBuilder]::new()
    foreach($v in $Text.ToCharArray()){
        if($v -eq [char]10){[void]$sb.Append('\par ')}
        elseif($v -eq [char]13){continue}
        elseif($v -in @([char]92,[char]123,[char]125)){[void]$sb.Append('\').Append($v)}
        elseif([int]$v -gt 126){[void]$sb.Append('\u').Append([int]$v).Append('?')}
        else{[void]$sb.Append($v)}
    }
    $sb.ToString()
}
$rtf='{\rtf1\ansi\deff0{\fonttbl{\f0\fswiss Segoe UI;}{\f1\fnil\fcharset134 Microsoft YaHei;}}\viewkind4\uc1\pard\f1\fs20\b '
$rtf+=ConvertTo-RtfText 'PawCursor  ·  内核预览版'
$rtf+='\b0\par '
$rtf+=ConvertTo-RtfText '仅为当前用户安装，保留原版与个人设置。安装后从桌面打开预览版，右击托盘图标即可添加示例伙伴。'
$rtf+='\par\par\f0\fs18 '+(ConvertTo-RtfText ([IO.File]::ReadAllText("$root/LICENSE")))+ '\par\par\f1 '+(ConvertTo-RtfText ([IO.File]::ReadAllText("$root/NOTICE.txt")))+'}'
[IO.File]::WriteAllText("$work/license.rtf",$rtf,[Text.Encoding]::ASCII)
$templates=@(
    @('APPDIR','','0001'),@('CONTENT','Content','0002'),
    @('DUNE','Examples\01-Dune','0003'),@('DUSK','Examples\02-Dusk','0004'),@('MOON','Examples\03-Moon','0005'),
    @('STOCK','Examples\04-Stock','0006')
)
$components=''
$links=''
foreach($block in $templates){
    $id,$sub,$suffix=$block
    $dir=if($sub){Join-Path $root $sub}else{$root}
    $files=''
    foreach($f in Get-ChildItem -LiteralPath $dir -File|Sort-Object Name){
        $key=($id+'_'+$f.Name.Replace('-','_').Replace('.','_'))
        $files+='<File Id="'+$key+'" Name="'+$f.Name+'" Source="'+[Security.SecurityElement]::Escape($f.FullName)+'" />'
    }
    $components+='<DirectoryRef Id="'+$id+'"><Component Id="C'+$id+'" Guid="{7dd4a114-1f1c-490f-9311-2e1eacbb'+$suffix+'}" Win64="yes">'+$files+
        '<RegistryValue Root="HKCU" Key="Software\miniongk\PawCursorRuntimeLab\Setup" Name="'+$id+'" Type="integer" Value="1" KeyPath="yes"/>'+
        '<RemoveFolder Id="R'+$id+'" Directory="'+$id+'" On="uninstall"/></Component></DirectoryRef>'
    $links+='<ComponentRef Id="C'+$id+'"/>'
}
$wxs=@'
<?xml version="1.0" encoding="utf-8"?>
<Wix xmlns="http://schemas.microsoft.com/wix/2006/wi">
 <Product Id="*" Name="PawCursor 内核预览" Language="2052" Codepage="936" Version="0.1.@iteration@" Manufacturer="miniongk" UpgradeCode="{417d03e3-751e-4c7d-b48a-3b05a79f1de0}">
  <Package InstallerVersion="500" Compressed="yes" InstallScope="perUser" InstallPrivileges="limited" Platform="x64" SummaryCodepage="936"/>
  <MajorUpgrade DowngradeErrorMessage="已有更新版本，请先退出预览版再检查已安装的版本。" AllowSameVersionUpgrades="no"/>
  <MediaTemplate EmbedCab="yes" CompressionLevel="high"/>
  <SetProperty Id="ROOTDRIVE" Value="[WindowsVolume]" Before="CostInitialize" Sequence="both">NOT ROOTDRIVE AND WindowsVolume</SetProperty>
  <Property Id="ARPPRODUCTICON" Value="PawStudio.ico" />
  <Property Id="ARPHELPLINK" Value="https://github.com/miniongk/PawCursor"/>
  <Icon Id="PawStudio.ico" SourceFile="@icon@"/>
  <Condition Message="本预览版需要 Windows 10 或 11 x64。">Installed OR VersionNT64</Condition>
  <Directory Id="TARGETDIR" Name="SourceDir">
   <Directory Id="DesktopFolder"/>
   <Directory Id="ProgramMenuFolder"/>
   <Directory Id="LocalAppDataFolder">
     <Directory Id="APPDIR" Name="PawCursorLabApp">
      <Directory Id="CONTENT" Name="Content" />
      <Directory Id="EXAMPLES" Name="Examples">
       <Directory Id="DUNE" Name="01-Dune"/>
       <Directory Id="DUSK" Name="02-Dusk"/>
       <Directory Id="MOON" Name="03-Moon"/>
       <Directory Id="STOCK" Name="04-Stock"/>
      </Directory>
     </Directory>
   </Directory>
  </Directory>
  @components@
  <DirectoryRef Id="APPDIR">
   <Component Id="LabShortcuts" Guid="{6CE4A652-1538-4A3A-AFA7-0610E7782A04}" Win64="yes">
    <RegistryValue Root="HKCU" Key="Software\miniongk\PawCursorRuntimeLab\Setup" Name="Links" Type="integer" Value="1" KeyPath="yes"/>
    <Shortcut Id="DesktopLab" Directory="DesktopFolder" Name="PawCursor 内核预览" WorkingDirectory="APPDIR" Target="[APPDIR]PawCursor.exe" Arguments="--studio" Icon="PawStudio.ico"/>
    <Shortcut Id="MenuLab" Directory="ProgramMenuFolder" Name="PawCursor 内核预览" WorkingDirectory="APPDIR" Target="[APPDIR]PawCursor.exe" Arguments="--studio" Icon="PawStudio.ico"/>
    <RemoveFolder Id="REXAMPLES" Directory="EXAMPLES" On="uninstall"/>
   </Component>
  </DirectoryRef>
  <Feature Id="Preview" Title="PawCursor" Level="1">
   @links@
   <ComponentRef Id="LabShortcuts"/>
  </Feature>
  <WixVariable Id="WixUILicenseRtf" Value="license.rtf"/>
  <UIRef Id="WixUI_Minimal"/>
 </Product>
</Wix>
'@
$wxs=$wxs.Replace('@iteration@',"$Iteration").Replace('@components@',$components).Replace('@links@',$links).Replace('@icon@',[Security.SecurityElement]::Escape([IO.Path]::GetFullPath("$PSScriptRoot/../../src/cat.ico")))
[IO.File]::WriteAllText("$work/paw.wxs",$wxs,[Text.UTF8Encoding]::new($false))
Push-Location -LiteralPath $work
try {
    & "$Wix/candle.exe" -nologo -arch x64 -out 'paw.wixobj' 'paw.wxs'
    if($LASTEXITCODE){throw 'WiX compilation failed'}
    & "$Wix/light.exe" -nologo -spdb -sice:ICE91 -ext WixUIExtension -cultures:zh-cn -out 'PawCursor.msi' 'paw.wixobj'
    if($LASTEXITCODE){throw 'WiX linking failed'}
    [IO.Compression.ZipFile]::CreateFromDirectory($root,"$work/PawCursor.zip",[IO.Compression.CompressionLevel]::Optimal,$true)
    Copy-Item -LiteralPath "$work/PawCursor.msi" -Destination $msi -Force
    Copy-Item -LiteralPath "$work/PawCursor.zip" -Destination $zip -Force
    $hashes=Get-FileHash -LiteralPath $msi,$zip
    $hashes|ForEach-Object { $_.Hash.ToLowerInvariant()+'  '+[IO.Path]::GetFileName($_.Path) }|Set-Content -LiteralPath (Join-Path $OutDir "$stub.sha256") -Encoding Ascii
    Write-Output "Source $root"
    Get-Item -LiteralPath $msi,$zip|Select-Object FullName,Length
}finally{Pop-Location}
