param([string]$PluginDir)
$ErrorActionPreference="Stop"
Set-Location $PSScriptRoot
$out=Join-Path $PSScriptRoot "dist\CameraLoginWeb-0.14"
foreach($brand in "Dahua","KBVISION","Hikvision"){
 New-Item -ItemType Directory -Force "$out\Plugins\$brand" | Out-Null
}
if($PluginDir){
 foreach($brand in "Dahua","KBVISION","Hikvision"){
  $name=if($brand -eq "Hikvision"){"WebComponents.exe"}else{"webplugin.exe"}
  Copy-Item -LiteralPath (Join-Path $PluginDir $name) -Destination "$out\Plugins\$brand"
 }
}
& "$env:WINDIR\Microsoft.NET\Framework\v4.0.30319\csc.exe" /nologo /codepage:65001 /target:winexe /platform:x86 /win32icon:Camera.ico "/out:$out\CameraLoginWeb.exe" CameraLoginWeb.cs Plugins.cs
if($LASTEXITCODE){throw "Compile failed"}
Copy-Item README.md $out
$p=Start-Process "$out\CameraLoginWeb.exe" -ArgumentList "--test" -PassThru -Wait -WindowStyle Hidden
if($p.ExitCode){throw "Test failed $($p.ExitCode)"}
Compress-Archive -Path $out -DestinationPath "$PSScriptRoot\dist\CameraLoginWeb-0.14.zip" -Force
Write-Output "Build and tests OK"



