[CmdletBinding()]
param(
    [switch]$Editor, [switch]$Run, [switch]$Check, [switch]$Export,
    [switch]$Atlas, [switch]$Sound, [switch]$PublishBlend, [string[]]$Meshes,
    [string]$Godot = $env:GODOT_MONO, [string]$Blender = $env:BLENDER_EXE,
    [string]$Python = $env:BOBA_PYTHON
)
$ErrorActionPreference='Stop'
Set-Location -LiteralPath $PSScriptRoot
New-Item -ItemType Directory -Path Work -Force | Out-Null
function Invoke-BobaTool([string]$Program,[string[]]$Options) {
    & $Program @Options
    if ($LASTEXITCODE -ne 0) { throw "$Program returned $LASTEXITCODE" }
}
if(Test-Path -LiteralPath .tools\sdk\dotnet.exe){
    $env:DOTNET_ROOT=(Resolve-Path -LiteralPath .tools\sdk).Path
    $env:PATH="$env:DOTNET_ROOT;$env:PATH"
    $env:DOTNET_MULTILEVEL_LOOKUP='0'
    $env:NUGET_PACKAGES="$PWD\.tools\packages"
}
$env:DOTNET_CLI_TELEMETRY_OPTOUT='1'
$env:DOTNET_NOLOGO='1'
if(!$Godot){
    $Godot=Get-ChildItem -Path .tools\engine\*\*console.exe -ErrorAction SilentlyContinue | Select-Object -First 1 -ExpandProperty FullName
}
if(!$Godot){$Godot=(Get-Command godot.exe -ErrorAction Stop).Source}
if(!$Blender){$Blender="..\BobaTogether\.tools\blender-4.5.9-windows-x64\blender.exe"}
if(!$Python){
    $pyHome=Join-Path (Split-Path -Parent $Blender) '4.5\python\bin\python.exe'
    if(Test-Path -LiteralPath $pyHome){$Python=$pyHome}else{$Python='python.exe'}
}
if ($PublishBlend) {
    $publish=@('-b','SourceArt\BobaBuds.blend','--python-exit-code','1','--python','SourceArt\publish.py','--')
    if($Meshes){$publish+=@('--only')+$Meshes}
    Invoke-BobaTool $Blender $publish
}
if ($Atlas) {Invoke-BobaTool $Python @('ArtTools\atlas.py')}
if ($Sound) {Invoke-BobaTool $Python @('ArtTools\sound.py')}
Invoke-BobaTool 'dotnet' @('build','Game\BobaIslands.csproj','--nologo','-v:q')
Invoke-BobaTool $Godot @('--headless','--language','en','--path','Game','--import')
if ($Check) {
    Invoke-BobaTool 'dotnet' @('run','--project','Checks')
    Invoke-BobaTool $Godot @('--headless','--path','Game','--fixed-fps','60','--','--bot','--physics')
}
if ($Export) {
    New-Item -Path Builds\Windows -ItemType Directory -Force | Out-Null
    Invoke-BobaTool $Godot @('--headless','--language','en','--path','Game','--export-release','Windows Desktop',"$PWD\Builds\Windows\BobaIslands.exe")
    if (!(Test-Path -LiteralPath Builds\Windows\BobaIslands.pck)) {throw 'Windows export was incomplete.'}
}
if ($Run) {Invoke-BobaTool $Godot @('--path','Game')}
if ($Editor) {
    $editorExe=$Godot -replace '_console.exe$','.exe'
    & $editorExe --language en --editor --path Game
}
