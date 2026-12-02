# Changelog

All notable changes to this project. Format: [Keep a Changelog](https://keepachangelog.com/en/1.1.0/); versions follow
[Semantic Versioning](https://semver.org/).

## [1.0.0] - 2026-12-02

First public release.

### Added

- Auto-refill from storage for 19 consumables by default (Fire Paper, Bolt Paper, Beast Blood Pellet, Throwing
  Knife, Molotov Cocktail…): they now refill like Blood Vials and Quicksilver Bullets, when resting at a lamp, on
  death and on travelling to the Hunter's Dream. Confirmed in game on bbport.
- Item list `config/auto-refill-items.json`, shipped with the tool. Without it, or without its `items` key, a built-in
  copy of the shipped list applies. Unknown keys are refused.
- `config/README.txt`: the format of the item list and the 69 items the mod accepts (English and French names, carry
  and storage limits, defaults marked), generated from the game by `bb-auto-refill reference`.
- `bb-auto-refill` command-line tool: `list`, `reference`, `build`, `install` and `uninstall`, for bbport and shadPS4.
  It builds the mod from the player's own game files and checks that nothing else differs from the source.
- Stacking with another param mod (`--base`), and warnings for mods or settings that would override this one.
- Self-contained Windows release with double-click scripts (`install-bbport.cmd`, `install-shadps4.cmd`…). They find
  bbport (near the game its launcher plays) and Bloodborne among shadPS4's game folders by themselves, and show the
  folder they use; dropping a folder onto them, or `local.settings.json`, names another one. None found, or several:
  they stop and ask for the folder.
