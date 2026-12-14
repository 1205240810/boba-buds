[CmdletBinding()]
param(
    [string]$Executable = "",
    [string]$Label = "lan",
    [int]$Day = 1,
    [switch]$Cloud,
    [int]$RelayPort = 0,
    [int]$VisibleClients = 4,
    [int]$Limit = 360
)
$ErrorActionPreference = "Stop"
if (!$Executable) { $Executable = Join-Path $PSScriptRoot "..\Builds\Windows\BobaIslands.exe" }
$game=(Resolve-Path -LiteralPath $Executable).Path
$base=(Resolve-Path "$PSScriptRoot\..").Path
$results=Join-Path $base ("Work\qa-{0}-{1:yyyyMMdd-HHmmss}" -f $Label,(Get-Date))
New-Item -ItemType Directory -Path $results -Force | Out-Null
Write-Output "Results in $results"
$processes = @()
$relay = $null
$clock=[Diagnostics.Stopwatch]::StartNew()
try {
    $extra = if($Cloud){"--cloud"}else{""}
    if ($RelayPort -gt 0) {
        $relay=Start-Process -FilePath (Get-Command node.exe).Source -WindowStyle Hidden -PassThru -WorkingDirectory $base -ArgumentList "Relay/BobaRelay.cjs $RelayPort 127.0.0.1" -RedirectStandardOutput "$results\relay.txt" -RedirectStandardError "$results\relay-errors.txt"
        $extra="--via 127.0.0.1:$RelayPort"
    }
    for($i=0;$i -lt 4;$i++){
        $window = if($i -lt $VisibleClients){"--position -4700,-4200 --resolution 1120x630 --audio-driver Dummy --max-fps 48"}else{"--headless --max-fps 60"}
        $line="$window --log-file `"$results\engine-$i.log`" -- --bot $i `"$results`" --day $Day $extra"
        $processes+=Start-Process -FilePath $game -WorkingDirectory (Split-Path $game) -ArgumentList $line -PassThru -WindowStyle Hidden
        Start-Sleep -Milliseconds 380
    }
    while(@($processes|Where-Object {-not $_.HasExited}).Length -gt 0) {
        if($clock.Elapsed.TotalSeconds -gt $Limit){throw "Timed out in $results"}
        if (Get-ChildItem -LiteralPath $results -Filter '?.log' | Select-String -Pattern 'FAIL '){throw "Client failed in $results"}
        Start-Sleep -Milliseconds 500
    }
    $out=@()
    foreach($j in 0..3){
        $band=Get-Content -LiteralPath "$results\$j.log" -Encoding UTF8|Where-Object {$_ -match 'BAND '}
        if ($band -notmatch 'total=8 pairs=[6-8] gift=True mine=[6-8] best=8 players=4' -or !$band){throw "Missing ensemble on $j ($band)"}
        Write-Output "$j $band"
        $record=Get-Content -LiteralPath "$results\$j.log" -Encoding UTF8|Where-Object {$_ -match 'RESULT '}
        if (!$record -or $record -notmatch 'players=4 gross=(\d+) goal=(\d+) served=(\d+) coop=(\d+) stars=(\d+)'){throw "Missing report for client $j"}
        if([int]$Matches[1] -lt [int]$Matches[2] -or [int]$Matches[3] -ne [int]$Matches[4] -or [int]$Matches[5] -lt 1){throw "Mismatch in $record"}
        if ($Day -eq 5 -and ($record -notmatch 'visit=2' -or $record -notmatch 'refills=[1-9]')){throw "Missing visit or restock in $record"}
        if ($record -notmatch 'double=[1-9]' -or $record -notmatch 'extra=[1-9]'){throw "No manual rhythm in $record"}
        if ($Day -eq 5 -and $record -notmatch 'flips=[1-9]'){throw "No trick catch in $record"}
        $out+=$record.Substring($record.IndexOf('RESULT'))
        Write-Output "$j $record"
    }
    if ($VisibleClients -gt 0) {
        $photos=@(Get-ChildItem -LiteralPath "$results\profiles" -File -Filter 'Boba-*.png' -Recurse)
        if ($photos.Count -ne 1 -or $photos[0].DirectoryName -ne "$results\profiles\0\Photos" -or $photos[0].Length -lt 1024) {
            throw 'Expected one local group portrait in the host profile only'
        }
        Copy-Item -LiteralPath $photos[0].FullName -Destination "$results\teamphoto.png"
    }
    if(@($out|Select-Object -Unique).Length -ne 1){throw 'Clients disagree on report'}
    if(Get-ChildItem -LiteralPath $results -Filter 'engine-*.log'|Select-String -Pattern '^ERROR:'){throw 'Godot reported an error'}
    Write-Output ("PASS in {0:0.0}s" -f $clock.Elapsed.TotalSeconds)
}finally{
    foreach($p in $processes){if(!$p.HasExited){Stop-Process -InputObject $p -Force}}
    if ($relay -and !$relay.HasExited){Stop-Process -InputObject $relay -Force}
}
