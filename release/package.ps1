<#
.SYNOPSIS
    Builds the release archive: bb-auto-refill as a self-contained Windows executable, its item list with the
    reference of its values (config/README.txt), and the double-click scripts, zipped as
    artifacts/bb-auto-refill-<version>-win-x64.zip.

.DESCRIPTION
    The archive holds the tool only. It refuses to package any game file: the mod is generated on the player's
    machine, from their own dump.

.PARAMETER ExpectedVersion
    Fails unless the project version (Directory.Build.props) is this one; the release workflow passes the tag.
#>
[CmdletBinding()]
param(
    [string] $ExpectedVersion
)

$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest

$root = Split-Path -Parent $PSScriptRoot
$project = Join-Path $root 'src/AutoRefill/AutoRefill.csproj'
$runtime = 'win-x64'

$version = (& dotnet msbuild $project -getProperty:Version -nologo | Out-String).Trim()
if ($LASTEXITCODE -ne 0 -or -not $version) { throw "Version introuvable dans $project." }
if ($ExpectedVersion -and $ExpectedVersion -ne $version) {
    throw "Version du projet $version, attendue $ExpectedVersion : aligner <Version> de Directory.Build.props sur le tag."
}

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
$actual = Get-ChildItem -LiteralPath $stage -Recurse -File |
    ForEach-Object { $_.FullName.Substring($stage.Length + 1).Replace('\', '/') } |
    Sort-Object
$unexpected = @($actual | Where-Object { $expected -notcontains $_ })
$missing = @($expected | Where-Object { $actual -notcontains $_ })
if ($unexpected.Count -gt 0 -or $missing.Count -gt 0) {
    throw "Contenu de release inattendu. En trop : $($unexpected -join ', '). Manquant : $($missing -join ', ')."
}

# ZipFile rather than Compress-Archive: Windows PowerShell 5.1 writes '\' separators that other unzippers mishandle.
Add-Type -AssemblyName System.IO.Compression.FileSystem
[System.IO.Compression.ZipFile]::CreateFromDirectory($stage, $zip, [System.IO.Compression.CompressionLevel]::Optimal, $true)
$hash = (Get-FileHash -LiteralPath $zip -Algorithm SHA256).Hash.ToLowerInvariant()
Set-Content -LiteralPath "$zip.sha256" -Value "$hash  $(Split-Path -Leaf $zip)" -Encoding Ascii
Write-Output $zip
