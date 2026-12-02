<#
.SYNOPSIS
    Builds the ready-to-use archive of a released version: the mod built by that release's own tool and item list from
    the maintainer's dump of Bloodborne 1.09, zipped as artifacts/bb-auto-refill-<version>-ready-1.09.zip.

.DESCRIPTION
    Runs on the maintainer's PC once CI has published the GitHub release v<version>: CI has no game files, by design.
    The tool is the release asset, checked against its build provenance attestation; the game is only read.

    The archive carries a modified FromSoftware file. It only goes to the Nexus Mods file "ready" of release/nexus.json
    (python -m release.nexus publish --file ready), never to git nor to the GitHub release, and it is not attested
    itself. It holds the mod folder as bbport loads it, its manifest without the path of the dump (so that the tool can
    later replace or remove it), and an English and French README.

.PARAMETER Version
    A version already published on GitHub (tag v<version>).

.PARAMETER Game
    The dumped game folder, holding dvdroot_ps4: CUSA03173 at patch 1.09.
#>
[CmdletBinding()]
param(
    [Parameter(Mandatory)] [string] $Version,
    [Parameter(Mandatory)] [string] $Game
)

$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
. (Join-Path $PSScriptRoot 'archive.ps1')

# gameparam.parambnd.dcx of the maintainer's dump (CUSA03173, param.sfo 01.09, update merged into the dump): the one
# source the ready-made file comes from. Any other (another patch, a file already modded) is refused.
$expectedSource = '581e28302a231a10ad333806dfc90f41425db4f9f146799dca625f8d83c760c3'
$gameParam = 'param/gameparam/gameparam.parambnd.dcx'
$modFolder = 'AutoRefillFromStorage'
$manifestName = 'auto-refill-from-storage.manifest.json'

if ($Version -notmatch '^(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)(-[0-9A-Za-z.-]+)?$') {
    throw "Version attendue sous la forme X.Y.Z : $Version."
}
$Game = (Resolve-Path -LiteralPath $Game).Path

$root = Split-Path -Parent $PSScriptRoot
$files = (Get-Content -LiteralPath (Join-Path $PSScriptRoot 'nexus.json') -Raw | ConvertFrom-Json).files
$toolArchive = $files.tool.archiveName.Replace('{version}', $Version)
$artifacts = Join-Path $root 'artifacts'
$work = Join-Path $artifacts 'ready'
$stage = Join-Path $work $modFolder
$zip = Join-Path $artifacts $files.ready.archiveName.Replace('{version}', $Version)
if (Test-Path -LiteralPath $work) { Remove-Item -LiteralPath $work -Recurse -Force }
New-Item -ItemType Directory -Path $work | Out-Null

$repo = (& gh repo view --json nameWithOwner --jq .nameWithOwner | Out-String).Trim()
if ($LASTEXITCODE -ne 0 -or -not $repo) { throw 'Dépôt GitHub introuvable (gh repo view).' }
& gh release download "v$Version" --repo $repo --pattern $toolArchive --dir $work
if ($LASTEXITCODE -ne 0) { throw "$toolArchive introuvable dans la release v$Version : la CI l'a-t-elle publiée ?" }
$downloaded = Join-Path $work $toolArchive
& gh attestation verify $downloaded --repo $repo
if ($LASTEXITCODE -ne 0) { throw "Attestation de $toolArchive refusée." }

Expand-Archive -LiteralPath $downloaded -DestinationPath (Join-Path $work 'tool')
$tool = Join-Path $work 'tool/bb-auto-refill'
$build = Join-Path $work 'build'
# Game, item list and output named explicitly: otherwise the tool takes those of the folder it runs from.
Push-Location -LiteralPath $tool
try {
    & (Join-Path $tool 'bb-auto-refill.exe') build --game $Game --items (Join-Path $tool 'config/auto-refill-items.json') --out $build
    if ($LASTEXITCODE -ne 0) { throw "bb-auto-refill build a échoué (code $LASTEXITCODE)." }
}
finally {
    Pop-Location
}

$built = Join-Path $build $modFolder
$manifest = Get-Content -LiteralPath (Join-Path $built $manifestName) -Raw | ConvertFrom-Json
$entries = @($manifest.Files)
if ($entries.Count -ne 1 -or $entries[0].GamePath -ne $gameParam) {
    throw "Le mod construit devait remplacer $gameParam, seul."
}
$param = $entries[0]
if ($param.SourceSha256 -ne $expectedSource) {
    throw "Source refusée : $($param.Source) n'est pas le gameparam 1.09 attendu (SHA-256 $($param.SourceSha256))."
}
$data = Join-Path $built "dvdroot_ps4/$gameParam"
if ((Get-FileHash -LiteralPath $data -Algorithm SHA256).Hash.ToLowerInvariant() -ne $param.OutputSha256) {
    throw "$data ne correspond pas à son manifeste."
}

$target = Join-Path $stage "dvdroot_ps4/$gameParam"
New-Item -ItemType Directory -Path (Split-Path -Parent $target) -Force | Out-Null
Copy-Item -LiteralPath $data -Destination $target
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'ready/README.txt') -Destination $stage
# The manifest bb-auto-refill reads (ModManifest), without the path of the maintainer's dump.
[ordered]@{
    Mod     = $manifest.Mod
    BuiltAt = (Get-Date).ToUniversalTime().ToString('o')
    Files   = @([ordered]@{
            GamePath     = $gameParam
            Source       = "Bloodborne CUSA03173 1.09: dvdroot_ps4/$gameParam"
            SourceSha256 = $param.SourceSha256
            OutputSha256 = $param.OutputSha256
        })
    Items   = @($manifest.Items)
} | ConvertTo-Json -Depth 4 | Set-Content -LiteralPath (Join-Path $stage $manifestName) -Encoding UTF8

$archive = New-ReleaseArchive -Stage $stage -Zip $zip -Expected @("dvdroot_ps4/$gameParam", $manifestName, 'README.txt')
Remove-Item -LiteralPath $work -Recurse -Force
Write-Output "Archive prête : $archive"
Write-Output "Nexus Mods : python -m release.nexus publish --file ready --version $Version --archive `"$archive`" (NEXUS_API_KEY dans l'environnement ; tant que le fichier ready n'a pas de fileId, le premier envoi se fait à la main : docs/nexus/README.md)."
