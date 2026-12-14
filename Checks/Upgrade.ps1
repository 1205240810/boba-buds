[CmdletBinding()]
param()
$ErrorActionPreference = 'Stop'
$root = (Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '..')).Path
$probe = Join-Path $root ('Work\compat-' + [Guid]::NewGuid().ToString('N'))
$old = New-Item -ItemType Directory -Path (Join-Path $probe 'old') -Force
$zip = Join-Path $probe 'old.zip'
git -C $root archive --format=zip "--output=$zip" v3.0.0 Game/Core
if ($LASTEXITCODE) { throw 'The v3.0.0 tag is required for the upgrade check.' }
Add-Type -AssemblyName System.IO.Compression.FileSystem
[IO.Compression.ZipFile]::ExtractToDirectory($zip, $old.FullName)
@'
<Project Sdk="Microsoft.NET.Sdk">
    <PropertyGroup><TargetFramework>net10.0</TargetFramework><NuGetAudit>false</NuGetAudit></PropertyGroup>
</Project>
'@ | Set-Content -LiteralPath "$old\Baseline.csproj" -Encoding UTF8
@'
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType><TargetFramework>net10.0</TargetFramework>
    <EnableDefaultCompileItems>false</EnableDefaultCompileItems>
    <DefineConstants>UPGRADE_CHECK</DefineConstants><NuGetAudit>false</NuGetAudit>
  </PropertyGroup>
  <ItemGroup>
    <ProjectReference Include="old/Baseline.csproj" Aliases="legacy"/>
    <Compile Include="../../Game/Core/*.cs"/>
    <Compile Include="../../Checks/UpgradeProbe.cs"/>
  </ItemGroup>
</Project>
'@ | Set-Content -LiteralPath "$probe\Probe.csproj" -Encoding UTF8
dotnet run --project "$probe\Probe.csproj" -- "$probe\fixtures"
if ($LASTEXITCODE) { throw 'Upgrade test failed.' }
