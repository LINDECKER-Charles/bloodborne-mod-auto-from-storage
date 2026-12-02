# Technical sheet — Auto-refill from Storage

**English** · [Français](TECHNICAL.fr.md) · [← Back to the README](../README.md)

## At a glance

| Spec | Detail |
|---|---|
| **Game** | Bloodborne (PS4), CUSA03173 — patch 1.09 recommended |
| **Runs on** | bbport, shadPS4 |
| **Param changed** | `EquipParamGoods.isAutoReplenish`, one bit per chosen item |
| **File generated** | `param/gameparam/gameparam.parambnd.dcx` |
| **Items** | 19 by default, 69 accepted |
| **Tool** | `bb-auto-refill`, self-contained Windows x64 executable, offline, built with .NET 10 |
| **Downloads** | ready to use for patch 1.09 ([Nexus Mods](https://www.nexusmods.com/bloodborne/mods/856?tab=files)), or the tool that generates it from your own dump |
| **Shipped game files** | none on GitHub; only the ready-to-use file on Nexus Mods carries the modified one |

**Contents** — [How it works](#how-it-works) · [Requirements](#requirements) · [Install](#install) ·
[Command line](#command-line) · [Configuration](#configuration) · [Compatibility](#compatibility) ·
[Test in game](#test-in-game) · [Development](#development) · [Credits](#credits) · [Legal](#legal)

## How it works

The game's item table (`EquipParamGoods`) has a flag, `isAutoReplenish` ("refill automatically"). In the original
game it is set on two items only: Quicksilver Bullets (900) and Blood Vial (1000). The mod sets it on the items of
[`config/auto-refill-items.json`](../config/auto-refill-items.json), so they go through the same refill as vials, at
the same moments: up to the amount you can carry, taken from storage. Leaving the Dream through a headstone triggers
no refill, and needs none: arriving in the Dream already refilled you.

`bb-auto-refill` reads your dump, flips one bit per item in `param/gameparam/gameparam.parambnd.dcx`, then verifies
the result with a byte-by-byte diff: only those bits differ.

```mermaid
flowchart LR
    dump["Your dump<br/>(CUSA03173)"] --> params["gameparam.parambnd.dcx<br/>isAutoReplenish = 1<br/>on each chosen item"]
    params --> verify{"Verify<br/>byte diff"}
    verify --> bbport["bbport<br/>mods\AutoRefillFromStorage"]
    verify --> shad["shadPS4<br/>[game]-mods\dvdroot_ps4"]
```

### Default items (19)

| Item | Carried | Item | Carried |
|---|---:|---|---:|
| Antidote | 10 | Rope Molotov Cocktail | 10 |
| Sedative | 10 | Delayed Rope Molotov | 10 |
| Beast Blood Pellet | 10 | Pungent Blood Cocktail | 10 |
| Blue Elixir | 10 | Numbing Mist | 10 |
| Molotov Cocktail | 10 | Fire Paper | 10 |
| Delayed Molotov | 10 | Bolt Paper | 10 |
| Poison Knife | 20 | Bone Marrow Ash | 10 |
| Oil Urn | 10 | Lead Elixir | 3 |
| Pebble | 20 | Shaman Bone Blade | 3 |
| Throwing Knife | 20 | | |

"Carried" is the most you can hold (patch 1.09): a refill tops you up to that amount if storage has enough.

## Requirements

- **bbport** or **shadPS4**, playing Bloodborne CUSA03173.
- Ready to use: patch 1.09.
- Tool: your own dump of Bloodborne (the folder holding `eboot.bin` and `dvdroot_ps4`), patch 1.09 recommended, and
  Windows for the release. Other systems: build from source (see [Development](#development)).

## Install

### Ready to use

The Nexus Mods file `bb-auto-refill-<version>-ready-1.09.zip` holds one folder, `AutoRefillFromStorage`: the mod as
bbport loads it (`dvdroot_ps4\param\gameparam\gameparam.parambnd.dcx`), the tool's manifest and a README. It is
built from patch 1.09 with the default items, by the release's own tool ([`release/ready.ps1`](../release/ready.ps1)).

- **bbport**: extract it into `mods`, so that you get `mods\AutoRefillFromStorage\dvdroot_ps4`.
- **shadPS4**: copy `dvdroot_ps4` and `auto-refill-from-storage.manifest.json` into `<game>-mods`, next to the game
  folder.

Restart the game. To uninstall: delete `mods\AutoRefillFromStorage` (bbport), or the `.dcx` and the manifest from
`<game>-mods` (shadPS4). The manifest is the tool's own: `install` replaces this mod and `uninstall` removes it,
checked by hash like a mod the tool built.

### With the tool

1. Download `bb-auto-refill-<version>-win-x64.zip` from the
   [latest release](https://github.com/LINDECKER-Charles/bloodborne-mod-auto-from-storage/releases/latest) (or from
   Nexus Mods) and extract it anywhere — **not** into bbport's `mods` folder.
2. Double-click `install-bbport.cmd` or `install-shadps4.cmd`. The tool prints the folder it found before using it.
3. Restart the game.

bbport enables a new mod folder by itself (launcher page "Mods & patches").

Each folder comes from the first of: a folder dropped onto the `.cmd` file (`--dir`), `local.settings.json` (copy
`local.settings.example.json`), then detection:

- **bbport** records no location of its own. Its launcher records the game it plays (`game_dir` of
  `%APPDATA%\bbport-launcher\settings.json`): bbport is looked for above that game folder and beside it, then above the
  tool (release extracted inside bbport). A bbport folder holds `Bloodborne.exe` and `scripts\mods.py`.
- **shadPS4**: Bloodborne among its game folders (`General.install_dirs` of `%APPDATA%\shadPS4\config.json`),
  scanned like its launcher: a game holds `sce_sys\param.sfo` and `eboot.bin`, five levels deep at most, `-UPDATE` and
  `-patch` skipped. Never taken from `gameDir` or bbport's launcher; if shadPS4 itself lists the game bbport plays, the
  install warns that bbport loads the mod too.
- **Game to read** (`list`, `build`, `install bbport`): `gameDir`, else the game of bbport's launcher, else the one
  found in shadPS4.

None found, or several: the tool stops and says where it looked; drop the folder onto the `.cmd` file instead. A
portable shadPS4 (`user` beside its executable) or an older one (settings in `config.toml`) is not read.

> The console messages are in French. Windows may warn about an unknown publisher: the executable is not code-signed.
> It is built from this repository by GitHub Actions, and it never connects to the internet. To check that a download is
> that build: [Verify a release](../SECURITY.md#verify-a-release).

To uninstall, do the same with `uninstall-bbport.cmd` or `uninstall-shadps4.cmd`: only files the tool created (checked
by hash) are removed, and the game returns to its original behaviour.

## Command line

The `.cmd` files are shortcuts for `bb-auto-refill.exe`:

```sh
bb-auto-refill list                               # candidates, their refill flag, whether the list holds them (--all: every item)
bb-auto-refill reference                          # rewrite config/README.txt from the game
bb-auto-refill build                              # generate the mod in out/AutoRefillFromStorage
bb-auto-refill install bbport [--dir <bbport>]    # <bbport>\mods\AutoRefillFromStorage
bb-auto-refill install shadps4 [--dir <game>]     # <game>-mods\dvdroot_ps4\...
bb-auto-refill uninstall bbport|shadps4 [--dir <folder>]
```

Options: `--game <folder>` (dump to read), `--items <file>` (another item list), `--base <file>` (stack on another
mod, [below](#stack-with-another-param-mod)), `--force` (replace a file this tool did not create).
`bb-auto-refill --help` lists everything.

## Configuration

### Choose the items

Edit [`config/auto-refill-items.json`](../config/auto-refill-items.json) (game ID plus English name, checked against
your game when building), then run the install again. The tool reads it when it builds the mod; the game never does.

- **Every possible value**: [`config/README.txt`](../config/README.txt), shipped next to it, documents the format and
  lists the 69 items the mod accepts, with their English and French names. The 19 defaults are marked `yes`. An item
  that cannot go to storage, or that you carry one at a time, is refused. `list` reads the same table from your own
  game.
- **Defaults**: without the file, or without its `items` key, the tool uses its built-in copy of the shipped list.
- **Errors**: broken JSON, an unknown key (a typo such as `"item"`), an empty list or a duplicated ID stop the build
  with an error. The defaults never silently replace a file you wrote.

### Stack with another param mod

A param mod replaces the whole `gameparam.parambnd.dcx` archive: the last one loaded wins. To keep both, build this mod
**on top of** the other mod's file:

```sh
bb-auto-refill install bbport --base "<other mod>\dvdroot_ps4\param\gameparam\gameparam.parambnd.dcx"
```

then order this mod **after** the other one in bbport's "Mods & patches": its param file holds both changes, the other
mod's remaining files stay active. `install` warns about other mods that replace the params. Under shadPS4,
`install shadps4 --base <file> --force` replaces the file in `-mods` with the stacked version.

## Compatibility

- **bbport**: if `bbport.ini` sets a `fov` other than 43, bbport's field of view goes through the same file and is
  ignored while the mod is active (the tool warns about it).
- **shadPS4**: `<game>-mods` is read before `<game>-UPDATE`; the tool builds from the effective file (update first).
  bbport reads `<game>-mods` too: if shadPS4 and bbport share one game folder, a mod installed for shadPS4 is active in
  bbport, and `uninstall bbport` does not remove it (`uninstall shadps4` does).
- **Seamless co-op (BBSC)**: compatible. Its files (`seamless\`) replace event files and patch the HUD, never the
  params.
- **Online**: only local game files change, nothing is sent to the server. No executable patch: bbport disables those
  online, not file mods.
- **Saves**: untouched. Removing the mod restores the original behaviour.

## Test in game

1. Put at least 10 Fire Paper in storage, keep only 2 on you.
2. Die, or rest at a lamp, or travel to the Dream.
3. Expected: 10 Fire Paper on you, storage reduced by as many.

## Development

Requires the .NET 10 SDK or newer, and the formats submodule: clone with `--recurse-submodules` (or
`git submodule update --init`).

```sh
dotnet build BloodborneAutoRefill.slnx
dotnet test BloodborneAutoRefill.slnx   # tests on game files are skipped without a dump (BB_GAME_DIR or local.settings.json)
dotnet run --project src/AutoRefill -- list
```

From a clone, the tool finds `config/` and `local.settings.json` at the repository root and writes to `out/`.

| Folder | Content |
|---|---|
| `lib/bloodborne-formats` | Submodule ([bloodborne-formats](https://github.com/LINDECKER-Charles/bloodborne-formats)): reading and writing the game's formats, DCX, BND4, PARAMDEF, PARAM, FMG, EMEVD. |
| `src/AutoRefill` | The mod tool (`bb-auto-refill`): patching, packaging, bbport and shadPS4 deployment. |
| `src/Bloodborne.Dump` | Extraction of reference data from a dump (`bb-dump`). |
| `release/` | Release packaging (`package.ps1`), the files shipped next to the executable, the ready-to-use build for Nexus Mods (`ready.ps1`, `ready/`), and the Nexus Mods publisher (`nexus/`, `nexus.json`). |
| `docs/` | This sheet, illustrations and their sources, Nexus Mods page. |

`release/package.ps1` builds the self-contained Windows archive into `artifacts/`. A new `<Version>` in
`Directory.Build.props` reaching `main` is published as a GitHub release once CI passes, then added to Nexus Mods.
`release/ready.ps1` then builds, on the maintainer's PC, the mod ready to use for patch 1.09 from that release, for its
own Nexus Mods file. See [CONTRIBUTING.md](../CONTRIBUTING.md#releases).

## Credits

Thanks to the FromSoftware modding community, whose tools and documentation (Smithbox, WitchyBND, DarkScript3,
Paramdex) map these formats. The tool reads the param definitions shipped with the game itself (PARAMDEF) and depends
on no third-party modding library.

## Legal

Unofficial fan project, not affiliated with or endorsed by FromSoftware or Sony Interactive Entertainment. Bloodborne
is a trademark of Sony Interactive Entertainment. This repository and its GitHub releases contain **no game file**:
the tool generates the mod on your machine from your own copy of the game. Only the Nexus Mods page also offers the
mod ready-built for patch 1.09. The generated files (`out/`, `*.dcx`) contain FromSoftware data — do not redistribute
them.

Code under the [MIT license](../LICENSE). The illustrations in `docs/images` show game imagery © FromSoftware / Sony
Interactive Entertainment, via bloodborne-wiki.com, and the Bloodborne Legendary Run logo belongs to its project:
neither is covered by the MIT license (see [docs/images/CREDITS.md](images/CREDITS.md)).
