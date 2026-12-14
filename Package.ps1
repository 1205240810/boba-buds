[CmdletBinding()]
param([string]$Archive,[switch]$Source,[switch]$Unpack)
$ErrorActionPreference='Stop'
Set-Location -LiteralPath $PSScriptRoot
Add-Type -AssemblyName System.IO.Compression
Add-Type -AssemblyName System.IO.Compression.FileSystem
$game=Join-Path $PSScriptRoot 'Builds\Windows'
if(!$Archive){$Archive=if($Source){'BobaIslands-Source.zip'}else{'BobaIslands-Windows-x64.zip'}}
if([System.IO.Path]::GetFileName($Archive) -ne $Archive -or !($Archive.EndsWith('.zip'))){throw 'Choose a ZIP file name without directories.'}
$path=Join-Path $PSScriptRoot $Archive
$temp=$path+'.'+[guid]::NewGuid().ToString('N')+'.tmp'
function Copy-TeaFiles([string]$from,[string]$into,[string]$filter='*'){
    New-Item -Path $into -ItemType Directory -Force|Out-Null
    Get-ChildItem -LiteralPath $from -File -Filter $filter | Where-Object {$_.Name -notlike 'Raylib*'} | Copy-Item -Destination $into -Force
}
if(!$Source){
    foreach($name in @('BobaIslands.exe','BobaIslands.pck','data_BobaIslands_windows_x86_64\BobaIslands.dll')){
        if(!(Test-Path -LiteralPath (Join-Path $game $name))){throw "Build first. Missing $name"}
    }
    foreach($filter in @('*.html','*.cmd','*.txt')){Copy-TeaFiles 'Docs' $game $filter}
    # The source guide lives in Docs. The player guide sits next to Relay.
    foreach($guide in Get-ChildItem -LiteralPath $game -Filter '*.html' -File){
        $markup=[IO.File]::ReadAllText($guide.FullName)
        [IO.File]::WriteAllText($guide.FullName,$markup.Replace('href="../Relay/','href="Relay/'),[Text.UTF8Encoding]::new($false))
    }
    Copy-TeaFiles 'Docs\Gallery' "$game\Gallery" '*.png'
    Copy-TeaFiles 'Relay' "$game\Relay"
    Copy-TeaFiles 'Licenses' "$game\Licenses" '*.txt'
    [IO.Compression.ZipFile]::CreateFromDirectory($game,$temp,[IO.Compression.CompressionLevel]::Optimal,$false,[Text.Encoding]::UTF8)
} else {
    $zip=[IO.Compression.ZipFile]::Open($temp,[IO.Compression.ZipArchiveMode]::Create,[Text.Encoding]::UTF8)
    try{
        $files=@()
        foreach($sub in @('ArtTools','SourceArt','Game','Checks','Cloud','Licenses','Relay','Docs\Gallery')){
            $files+=Get-ChildItem -LiteralPath $sub -Recurse -File -Force | Where-Object {
                $_.FullName -notmatch '\\(\.godot|bin|obj|node_modules|__pycache__)\\' -and $_.Name -notmatch '(^Raylib|^(Stage|Verify)\.mjs$|\.(mp4|blend[0-9]+|tmp)$)'
            }
        }
        $files+=Get-ChildItem -LiteralPath 'Docs' -File -Force | Where-Object {$_.Extension -in @('.cmd','.txt','.html','.md')}
        $files+=Get-ChildItem -File -Force | Where-Object {$_.Extension -in @('.cmd','.ps1','.md','.Config') -or $_.Name -in @('.gitignore','.editorconfig','.gitattributes')}
        $files+=Get-ChildItem .tools\*.ttf,.tools\engine\*\GodotSharp\Tools\nupkgs\*.nupkg -File
        foreach($file in $files){
            $relative=$file.FullName.Substring($PSScriptRoot.Length+1).Replace('\','/')
            [IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip,$file.FullName,$relative,[IO.Compression.CompressionLevel]::Optimal)|Out-Null
        }
    }finally{$zip.Dispose()}
}
Move-Item -LiteralPath $temp -Destination $path -Force
$hash=(Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash
Write-Host "$Archive  $hash  $((Get-Item -LiteralPath $path).Length) bytes"
if ($Unpack) {
    $dest=Join-Path $PSScriptRoot ('Work\unpacked-'+(Get-Date -Format 'yyyyMMdd-HHmmss')+$(if($Source){'-src'}else{'-win'}))
    if (Test-Path -LiteralPath $dest){throw "Already present $dest"}
    [IO.Compression.ZipFile]::ExtractToDirectory($path,$dest,[Text.Encoding]::UTF8)
    $root=if($Source){$PSScriptRoot}else{$game}
    $tested=0
    foreach($item in Get-ChildItem -LiteralPath $dest -Force -File -Recurse){
        $orig=Join-Path $root $item.FullName.Substring($dest.Length+1)
        if((Get-FileHash -LiteralPath $item.FullName).Hash -ne (Get-FileHash -LiteralPath $orig).Hash){throw "Hash mismatch $orig"}
        $tested++
    }
    Write-Host "Verified $tested files at $dest"
}
