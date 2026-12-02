# Bloodborne — Auto-refill from storage

Mod Bloodborne (PS4 1.09) pour bbport et shadPS4, généré par un patcher C# depuis le dump de l'utilisateur.
Voir `README.md`.

- Modding Bloodborne : skill `bloodborne-modding` (`.claude/skills/`) et base de connaissance `kb/` — locaux,
  gitignorés. Consigner chaque fait nouveau dans `kb/` (marqué [vérifié] ou [hypothèse]) et chaque mod dans
  `kb/journal/`.
- Ne jamais versionner de fichier du jeu ni de sortie générée (`out/`, `artifacts/`). Lecture seule sur le dump et sur
  bbport, hors création de notre dossier de mod.
- Après modification : `dotnet build BloodborneAutoRefill.slnx` (warnings = erreurs) et `dotnet test BloodborneAutoRefill.slnx`.
  Pour le publieur Nexus (`release/nexus`) : `python -m unittest discover --start-directory release/tests --top-level-directory .`
  et `python -m release.nexus check --version <version>`.
- Fichier Nexus prêt à l'emploi (mod construit pour la 1.09) : `.\release\ready.ps1 -Version <version> -Game <dump>`
  sur le poste, une fois la release GitHub publiée par la CI ; jamais en CI. Voir `docs/nexus/README.md`.

## commit

Carte `chemin → scope` (Conventional Commits en français). Les tests prennent le scope du code testé.

| Chemin | Scope |
|---|---|
| `src/AutoRefill/Patching/**`, `config/**` | `patch` |
| `src/AutoRefill/Packaging/**` | `package` |
| `src/AutoRefill/Deployment/**` | `deploy` |
| `src/AutoRefill/` (autres fichiers), `tests/AutoRefill.Tests/**` | `cli` |
| `src/Bloodborne.Dump/**` | `dump` |
| `release/**` | `release` |
| `README*.md`, `CHANGELOG.md`, `CONTRIBUTING.md`, `SECURITY.md`, `CLAUDE.md`, `docs/**` | `docs` |
| `.github/workflows/**`, `.github/dependabot.yml` | `ci` (sans scope) |
| `lib/bloodborne-formats` (sous-module, dépôt `bloodborne-formats`) | `build(deps)` |
| `*.slnx`, `Directory.*.props`, `global.json`, `nuget.config`, `.gitignore`, `.gitattributes`, `local.settings.example.json`, `LICENSE`, `.github/ISSUE_TEMPLATE/**` | `build` / `chore` (sans scope) |
