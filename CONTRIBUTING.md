# Contributing

Issues and pull requests are welcome: bug reports, in-game test results, and items that should or should not be in
the default list.

## Ground rules

- **No game files, ever.** Do not commit, attach or paste `.dcx`, `.bnd`, `.param`, `.fmg`, `.emevd` files or the
  tool's output (`out/`). The repository and its releases contain only code; the mod is built on each player's
  machine from their own dump.
- Tests that need the game read it from `BB_GAME_DIR` or `local.settings.json` and are skipped without it, so CI
  never needs game files.
- **Security issues are reported privately**, never in a public issue: see [SECURITY.md](SECURITY.md).

## Build and test

Requires the .NET 10 SDK or newer.

```sh
dotnet build BloodborneAutoRefill.slnx   # warnings are errors
dotnet test BloodborneAutoRefill.slnx
```

To run the tests against your own dump: `BB_GAME_DIR=<game folder> dotnet test BloodborneAutoRefill.slnx`.

## Commits

[Conventional Commits](https://www.conventionalcommits.org/): `type(scope): description`, one coherent change per
commit. The history is written in French; English is fine too. The scope names the area touched: `formats`
(`src/Bloodborne.Formats`), `patch` (`src/AutoRefill/Patching`, `config`), `package` (`src/AutoRefill/Packaging`),
`deploy` (`src/AutoRefill/Deployment`), `cli` (rest of `src/AutoRefill`), `dump`, `release`, `docs`. Tests take the
scope of the code they test; CI and build files take none.

## Releases

1. Set `<Version>` in `Directory.Build.props` and add its section to `CHANGELOG.md`.
2. Tag `v<version>` on `main` and push the tag: the `Release` workflow tests, packages
   (`release/package.ps1`) and publishes the GitHub release with the zip, its SHA-256 and a signed build provenance
   attestation ([SECURITY.md](SECURITY.md#verify-a-release)).
3. Upload the same zip to Nexus Mods (`docs/nexus/`).
