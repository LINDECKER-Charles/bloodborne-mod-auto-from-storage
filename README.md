<p align="center">
  <a href="https://bloodborne-legendary-run.com"><img src="docs/images/blr-logo.png" alt="Bloodborne Legendary Run" width="128"></a>
</p>

<h1 align="center">Auto-refill from Storage</h1>

<p align="center">
  <i>A Bloodborne mod for <b>bbport</b> and <b>shadPS4</b> — by <a href="https://bloodborne-legendary-run.com">Bloodborne Legendary Run</a></i>
</p>

<p align="center"><b>English</b> · <a href="README.fr.md">Français</a></p>

<p align="center">
  <a href="https://github.com/LINDECKER-Charles/bloodborne-mod-auto-from-storage/actions/workflows/ci.yml"><img src="https://github.com/LINDECKER-Charles/bloodborne-mod-auto-from-storage/actions/workflows/ci.yml/badge.svg" alt="CI"></a>
  <a href="https://github.com/LINDECKER-Charles/bloodborne-mod-auto-from-storage/releases/latest"><img src="https://img.shields.io/github/v/release/LINDECKER-Charles/bloodborne-mod-auto-from-storage?color=c9a25e&labelColor=131718" alt="Release"></a>
  <img src="https://img.shields.io/badge/Bloodborne-PS4%201.09-8a0303?labelColor=131718" alt="Bloodborne PS4 1.09">
  <img src="https://img.shields.io/badge/runs%20on-bbport%20%C2%B7%20shadPS4-9c7c4a?labelColor=131718" alt="Runs on bbport and shadPS4">
  <a href="LICENSE"><img src="https://img.shields.io/badge/license-MIT-dbd9d5?labelColor=131718" alt="License: MIT"></a>
</p>

<p align="center"><img src="docs/images/banner.png" alt="Auto-refill from Storage — your consumables restock from storage, just like Blood Vials and Quicksilver Bullets" width="100%"></p>

<p align="center">
  Fire Paper, Beast Blood Pellets, Throwing Knives… your chosen consumables refill from storage<br>
  exactly like Blood Vials and Quicksilver Bullets already do.<br>
  <b>No more trips to the storage between two bosses.</b>
</p>

<p align="center">
  <a href="https://www.nexusmods.com/bloodborne/mods/856?tab=files"><img src="https://img.shields.io/badge/Ready%20to%20use-Nexus%20Mods-8a0303?style=for-the-badge&labelColor=131718" alt="Ready to use, on Nexus Mods"></a>
  &nbsp;
  <a href="https://github.com/LINDECKER-Charles/bloodborne-mod-auto-from-storage/releases/latest"><img src="https://img.shields.io/badge/Tool-Windows%20x64-9c7c4a?style=for-the-badge&labelColor=131718" alt="The tool, for Windows x64"></a>
  &nbsp;
  <a href="docs/TECHNICAL.md"><img src="https://img.shields.io/badge/Technical%20sheet-%E2%86%92-c9a25e?style=for-the-badge&labelColor=131718" alt="Technical sheet"></a>
</p>

<p align="center"><img src="docs/images/how-it-works.png" alt="Rest at a lamp, die, travel to the Hunter's Dream" width="100%"></p>

The game's own refill moments — **rest at a lamp, die, travel to the Hunter's Dream** — now cover your items too.
Confirmed in game (bbport). Didn't work for you?
[Open an issue](https://github.com/LINDECKER-Charles/bloodborne-mod-auto-from-storage/issues/new?template=bug_report.yml).

<p align="center"><img src="docs/images/items.png" alt="The 19 default consumables, each topped up to the amount you can carry" width="100%"></p>

19 consumables by default, each topped up to the amount you can carry, taken from storage. Pick your own in
[`config/auto-refill-items.json`](config/auto-refill-items.json): every accepted item is listed in
[`config/README.txt`](config/README.txt).

## Install

<p align="center"><img src="docs/images/install.png" alt="Install: copy the ready-to-use mod into bbport's mods folder or into shadPS4's -mods folder, or extract the tool and double-click its install script; then restart the game. Or install it from the Modding page of the Bloodborne Legendary Run Windows app" width="100%"></p>

**Ready to use** — patch 1.09, default items, nothing to run. Download it from [Nexus Mods](https://www.nexusmods.com/bloodborne/mods/856?tab=files), then:

- **bbport**: extract the archive into bbport's `mods` folder, so that you get `mods\AutoRefillFromStorage\dvdroot_ps4`;
- **shadPS4**: copy its `dvdroot_ps4` folder and `auto-refill-from-storage.manifest.json` into `<game>-mods`, the
  folder next to the game folder (for `D:\Games\CUSA03173`: `D:\Games\CUSA03173-mods`).

Restart the game: bbport turns the mod on by itself.

**With the tool** — your own items, another patch, or another param mod to keep: the tool builds the mod from your
own dump.

1. **Extract** `bb-auto-refill-<version>-win-x64.zip` from the
   [latest release](https://github.com/LINDECKER-Charles/bloodborne-mod-auto-from-storage/releases/latest) (or Nexus
   Mods) anywhere — **not** into bbport's `mods` folder.
2. **Double-click** the matching script: `install-bbport.cmd` or `install-shadps4.cmd`. It finds bbport next to the
   game its launcher plays, and Bloodborne among shadPS4's game folders, then shows the folder it uses.
   Not found, or more than one? Drop the folder onto the script instead: for **bbport**, your bbport folder (the one
   holding `Bloodborne.exe`); for **shadPS4**, the game folder (the one holding `eboot.bin`).
3. **Restart the game.** bbport turns the mod on by itself.

The tool needs **your own dump** of Bloodborne (CUSA03173, patch 1.09 recommended) and Windows — other systems:
[build from source](docs/TECHNICAL.md#development).

> Windows may warn about an unknown publisher: the executable is not code-signed. It is built from this repository by
> GitHub Actions and never connects to the internet.

**With Bloodborne Legendary Run** — nothing to download by hand: the [Windows
app](https://bloodborne-legendary-run.com/en/download) runs the tool for you, with the default items.

1. **Sign in** and open **Modding**. The app finds bbport (shown as "Bloodborne PC Port") and Bloodborne in
   shadPS4 by itself.
2. **Close** the game and bbport's launcher, then click **Install** next to your target. The build takes 1–2 min.
3. **Launch the game.** The same page shows new versions (**Update**), and enables, disables or uninstalls the mod.

Use one way at a time: if you installed the mod by hand, remove it first. With [Repair
Tool](https://github.com/LINDECKER-Charles/bloodborne-mod-auto-repair-weapon) as well, install this mod first; under
bbport, launch the game once before installing Repair Tool, which builds on top of it.

## Uninstall

**Ready to use**: delete `mods\AutoRefillFromStorage` (bbport), or `dvdroot_ps4\param\gameparam\gameparam.parambnd.dcx`
and `auto-refill-from-storage.manifest.json` from `<game>-mods` (shadPS4), then restart the game. The tool's uninstall
scripts remove it too.

**With the tool**:

1. **Double-click** the matching script, in the folder you extracted (or drop the same folder as for the install):
   - **bbport** — `uninstall-bbport.cmd`: it deletes `mods\AutoRefillFromStorage`;
   - **shadPS4** — `uninstall-shadps4.cmd`: it removes the mod's files from `<game>-mods`.
2. **Restart the game**: only Blood Vials and Quicksilver Bullets refill again.

The tool removes only what it created, and stops without deleting anything if a file is not its own (replaced by
another mod since, for instance). Your saves are untouched. If shadPS4 and bbport share one game folder, a mod
installed for shadPS4 is also active in bbport: remove it with `uninstall-shadps4.cmd`.

**With Bloodborne Legendary Run**: click **Uninstall** on its **Modding** page, then restart the game.

## Good to know

<table>
  <tr>
    <td width="50%" valign="top"><b>Game files</b><br>None in this repository nor its releases: the tool builds the
    mod from your own dump, then proves by diff that it changed nothing else. Only the ready-to-use file on Nexus Mods
    carries the modified file, built the same way from patch 1.09.</td>
    <td width="50%" valign="top"><b>Online</b><br>Only local game files change, nothing is sent to the server. No
    executable patch.</td>
  </tr>
  <tr>
    <td valign="top"><b>Other mods</b><br>A param mod replaces the same file: the last loaded wins. Both
    <a href="docs/TECHNICAL.md#stack-with-another-param-mod">can be stacked</a>.</td>
    <td valign="top"><b>Seamless co-op (BBSC)</b><br>Compatible: it replaces event files, not the params.</td>
  </tr>
</table>

## Technical sheet

How it works inside, command line, configuration, compatibility, in-game test and development:
**[docs/TECHNICAL.md](docs/TECHNICAL.md)**.

[How it works](docs/TECHNICAL.md#how-it-works) ·
[Command line](docs/TECHNICAL.md#command-line) ·
[Configuration](docs/TECHNICAL.md#configuration) ·
[Compatibility](docs/TECHNICAL.md#compatibility) ·
[Test in game](docs/TECHNICAL.md#test-in-game) ·
[Development](docs/TECHNICAL.md#development)

---

<sub>Unofficial fan project, not affiliated with or endorsed by FromSoftware or Sony Interactive Entertainment.
Bloodborne is a trademark of Sony Interactive Entertainment. Code under the [MIT license](LICENSE). The illustrations
show game imagery © FromSoftware / Sony Interactive Entertainment, via bloodborne-wiki.com, and the Bloodborne
Legendary Run logo belongs to its project: neither is covered by the MIT license
([credits](docs/images/CREDITS.md)).</sub>
