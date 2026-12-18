$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
$dest=Join-Path (Split-Path $PSScriptRoot) 'outputs\Pinleaf'
[void](New-Item -ItemType Directory -Force -Path $dest)
$csc="$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$opts=@('/nologo','/unsafe','/codepage:65001','/optimize+','/platform:x64','/win32icon:app.ico','/win32manifest:app.manifest','/r:System.Drawing.dll','/r:System.Windows.Forms.dll','Storage.cs','Preferences.cs','Native.cs','Notes.cs','Window.cs','Lists.cs','Side.cs','Capture.cs')
& $csc /target:winexe "/out:$dest\Pinleaf.exe" @opts
if ($LASTEXITCODE) {exit $LASTEXITCODE}
if(Test-Path test.cs){& $csc /target:exe /define:TEST /main:Verify /out:verify.exe @opts test.cs; if($LASTEXITCODE){exit $LASTEXITCODE}}
Get-ChildItem -LiteralPath $dest | Select-Object Name,Length



