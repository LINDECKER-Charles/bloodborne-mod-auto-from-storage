<#
.SYNOPSIS
    Builds the release archive: bb-auto-refill as a self-contained Windows executable, its item list with the
    reference of its values (config/README.txt), and the double-click scripts, zipped as
    artifacts/bb-auto-refill-<version>-win-x64.zip.

.DESCRIPTION
    The archive holds the tool only. It refuses to package any game file: the mod is generated on the player's
    machine, from their own dump.
#>
[CmdletBinding()]
param()

$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
. (Join-Path $PSScriptRoot 'archive.ps1')

$root = Split-Path -Parent $PSScriptRoot
$project = Join-Path $root 'src/AutoRefill/AutoRefill.csproj'
$runtime = 'win-x64'

$version = (& dotnet msbuild $project -getProperty:Version -nologo | Out-String).Trim()
if ($LASTEXITCODE -ne 0 -or -not $version) { throw "Version introuvable dans $project." }

$artifacts = Join-Path $root 'artifacts'
$stage = Join-Path $artifacts 'bb-auto-refill'
$zip = Join-Path $artifacts "bb-auto-refill-$version-$runtime.zip"
foreach ($path in $stage, $zip) {
    if (Test-Path $path) { Remove-Item -LiteralPath $path -Recurse -Force }
}

& dotnet publish $project -c Release -r $runtime --self-contained -nologo `
    -p:PublishSingleFile=true -p:EnableCompressionInSingleFile=true -p:DebugType=none -o $stage
if ($LASTEXITCODE -ne 0) { throw "dotnet publish a échoué (code $LASTEXITCODE)." }

$config = New-Item -ItemType Directory -Path (Join-Path $stage 'config')
Copy-Item -LiteralPath (Join-Path $root 'config/auto-refill-items.json'), (Join-Path $root 'config/README.txt') -Destination $config
Copy-Item -LiteralPath (Join-Path $root 'local.settings.example.json'), (Join-Path $root 'LICENSE') -Destination $stage
Copy-Item -Path (Join-Path $PSScriptRoot 'files/*') -Destination $stage

$expected = @(
    'bb-auto-refill.exe', 'config/auto-refill-items.json', 'config/README.txt', 'local.settings.example.json', 'LICENSE', 'README.txt',
    'list.cmd', 'install-bbport.cmd', 'uninstall-bbport.cmd', 'install-shadps4.cmd', 'uninstall-shadps4.cmd'
)
New-ReleaseArchive -Stage $stage -Zip $zip -Expected $expected
