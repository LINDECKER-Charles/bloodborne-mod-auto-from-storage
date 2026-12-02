# Publication sur Nexus Mods

Page du jeu : <https://www.nexusmods.com/bloodborne>. Tout le texte destiné aux joueurs est prêt dans ce dossier ; ce
fichier dit quoi mettre dans chaque champ du formulaire, dans l'ordre.

> Les noms de champs, catégories et tags ci-dessous sont indicatifs (formulaire Nexus non consulté) : reprendre ceux
> que propose le formulaire, et prévisualiser la description dans l'éditeur Nexus avant de publier (balises BBCode
> `[line]`, `[spoiler]`, `[size]`).

| Fichier | Champ Nexus |
|---|---|
| `summary.txt` | *Brief overview* (287 caractères) |
| `description.bbcode` | *Description* (éditeur en mode BBCode) |
| `file-description.txt` | Description du fichier principal (244 caractères ; limite probable : 255) |
| `../../CHANGELOG.md` | *Changelogs* (section de la version) |
| `../images/*.png` | *Images* (1920 × 1080, 16:9) |

## Avant de publier

1. **Dépôt GitHub public** et poussé : la description affiche les images par leur URL
   `raw.githubusercontent.com/.../main/docs/images/*.png` et renvoie vers le dépôt. Si le dépôt porte un autre nom que
   `LINDECKER-Charles/bloodborne-mod-auto-from-storage`, remplacer l'URL partout
   (`git grep -l LINDECKER-Charles/bloodborne-mod-auto-from-storage`).
2. **Release GitHub** : `<Version>` 1.0.0 arrivée sur `main` → le job `release` du workflow `CI` publie
   `bb-auto-refill-1.0.0-win-x64.zip` et son `.sha256` sous le tag `v1.0.0`. Le fichier envoyé sur Nexus est **ce zip,
   tel quel**.
3. Vérifier le zip : il ne contient que l'exécutable, `config/`, `local.settings.example.json`, `LICENSE`, `README.txt`
   et les cinq `.cmd` (`release/package.ps1` refuse tout autre fichier). Jamais de `.dcx`.

## Formulaire « Add a mod »

| Champ | Valeur |
|---|---|
| Mod name | `Auto-refill from Storage` |
| Brief overview | contenu de `summary.txt` |
| Category | *Gameplay* (sinon *Items* ou *Utilities*, selon les catégories proposées pour Bloodborne) |
| Language | English |
| Version | `1.0.0` |
| Author | ton pseudo Nexus |
| Description | contenu de `description.bbcode` (passer l'éditeur en BBCode avant de coller) |

## Fichiers

| Champ | Valeur |
|---|---|
| File | `bb-auto-refill-1.0.0-win-x64.zip` (release GitHub) |
| File name | `bb-auto-refill 1.0.0 (Windows)` |
| Version | `1.0.0` |
| Category | Main Files |
| Description | contenu de `file-description.txt` |
| Mod manager download | **désactivé** : c'est un outil à extraire n'importe où ; un gestionnaire de mods l'installerait comme un mod |

## Images

Ordre conseillé ; `cover.png` en image principale (vignette des listes, recadrée au centre) :

1. `cover.png` — stockage du Rêve → inventaire, titre du mod.
2. `banner.png` — titre et promesse.
3. `how-it-works.png` — les trois moments de recharge.
4. `items.png` — les 19 objets par défaut et leur maximum transportable.
5. `install.png` — installation en trois étapes.

Emplacements à compléter avec **tes propres captures en jeu** (rien n'est simulé ici) : inventaire avant/après un
repos à la lanterne (ex. Papier de feu 2 → 10), page « Mods & patches » de bbport avec `AutoRefillFromStorage` actif,
fenêtre de `install-bbport.cmd` après installation (masquer les chemins personnels : la ligne `Source :` affiche le
dossier du jeu).

Les sources sont dans `../images/src/` ; `../images/render.ps1` les régénère (Edge ou Chrome, hors ligne). Les captures
du jeu (© FromSoftware / SIE, via bloodborne-wiki.com) ne sont pas versionnées : liste et provenance dans
`../images/CREDITS.md`. Nexus exige le crédit des images tierces : il figure dans `description.bbcode` (section
*Source code and credits*) ; les planches restent sans texte superflu.

## Requirements, permissions, tags

- **Off-site requirements** : bbport (lien de la page du port que tu utilises) et shadPS4
  (<https://github.com/shadps4-emu/shadPS4>), avec la note « l'un ou l'autre ».
- **Permissions & credits** (le code est sous MIT) :
  - upload ailleurs, modification, conversion, réutilisation du code : autorisés avec crédit ; les images du jeu
    présentes sur les planches ne sont pas à nous (© FromSoftware / SIE) ;
  - à préciser dans *Credits* : « Ne pas réuploader les fichiers générés (`.dcx`) : ils contiennent des données de
    FromSoftware ».
  - Crédits : communauté du modding FromSoftware (Smithbox, WitchyBND, DarkScript3, Paramdex), images du jeu
    © FromSoftware / SIE via bloodborne-wiki.com, lien vers le dépôt
    GitHub (Nexus exige les crédits et le lien vers les sources dans la description : c'est déjà le cas).
- **Tags** : *Gameplay*, *Quality of Life*, *Items*, *Tools*, *Patchers* — selon ceux que Nexus propose pour le jeu.

## Après publication

- Ajouter l'URL Nexus aux README (étape « Extract » / « Extraire », à côté de la dernière release), aux fiches
  techniques (`docs/TECHNICAL*.md`, section *Install* / *Installation*) et à la release GitHub.
- Mise à jour : nouvelle version dans `Directory.Build.props` et `CHANGELOG.md`, poussée sur `main` (la CI publie la
  release), puis sur Nexus *Upload file* avec
  la même catégorie *Main Files* et l'ancien fichier passé en *Old versions*.
