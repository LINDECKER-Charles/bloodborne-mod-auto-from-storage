# Publication sur Nexus Mods

Page du jeu : <https://www.nexusmods.com/bloodborne>. Tout le texte destiné aux joueurs est prêt dans ce dossier ; ce
fichier dit quoi mettre dans chaque champ du formulaire, dans l'ordre.

> Les noms de champs, catégories et tags du formulaire « Add a mod » sont indicatifs : reprendre ceux que propose le
> formulaire, et prévisualiser la description dans l'éditeur Nexus avant de publier (balises BBCode `[line]`,
> `[spoiler]`, `[size]`). Ceux des fichiers ont été relevés sur le formulaire d'envoi le 2026-12-02.

| Fichier | Champ Nexus |
|---|---|
| `summary.txt` | *Short description* (290 caractères ; limite : 350) |
| `description.bbcode` | *Full description* (bouton *View source* de l'éditeur, puis coller) |
| `file-description.txt` | Description du fichier de l'outil (244 caractères ; limite de l'API : 255) |
| `ready-description.txt` | Description du fichier prêt à l'emploi (238 caractères) |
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
   et les cinq `.cmd` (`release/package.ps1` refuse tout autre fichier). Jamais de `.dcx` : le mod déjà construit est
   un fichier à part, le [fichier prêt à l'emploi](#fichier-prêt-à-lemploi).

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

Deux fichiers principaux, comme Bloodborne Enhanced, l'autre patcheur de la page du jeu : l'outil, et le mod déjà
construit pour la 1.09, la forme de distribution habituelle des mods Bloodborne. Le fichier de l'outil est resté en
quarantaine dès la 1.0.0 (VirusTotal 0/58), comme tous ceux de Bloodborne Legendary Run, et seul le support de Nexus la
lève ; le fichier prêt à l'emploi ne contient aucun exécutable. Envoyé le 2026-12-02, il a passé l'analyse
(téléchargeable aussitôt) : la quarantaine tient au type de fichier de l'outil, pas au compte. Il est le fichier
principal de la page (bouton *Manual*).

Sur le formulaire d'envoi (Manage → Files), le nom d'un fichier tient en **50 caractères**, faits de lettres, chiffres,
espaces et `_ ' ( ) . -` : `python -m release.nexus check` refuse un `displayName` qui en sortirait. La version
proposée par défaut est `1` : toujours saisir celle de `Directory.Build.props`.

**Outil** (publié ensuite par la CI) :

| Champ | Valeur |
|---|---|
| File | `bb-auto-refill-1.0.0-win-x64.zip` (release GitHub) |
| File name | `bb-auto-refill 1.0.0 (Windows)` |
| Version | `1.0.0` |
| Category | Main Files |
| Description | contenu de `file-description.txt` |
| Mod manager download | **désactivé** : c'est un outil à extraire n'importe où ; un gestionnaire de mods l'installerait comme un mod |

**Prêt à l'emploi** (déposé à la main le 2026-12-02, `fileId` 8508345 ; voir
[Fichier prêt à l'emploi](#fichier-prêt-à-lemploi)) :

| Champ | Valeur |
|---|---|
| File | `artifacts/bb-auto-refill-1.0.0-ready-1.09.zip` (`release/ready.ps1`) |
| Upload type | *Add as new file* (*Update existing file* remplacerait l'outil) |
| File category | Main |
| Display name | `Ready to use 1.0.0 (game 1.09)` (`displayName` du fichier `ready`) |
| File version | `1.0.0` ; *Update mod version to match this file's version* décoché |
| Description | contenu de `ready-description.txt` |
| Set as primary file for download | coché : le bouton *Manual* de la page donne ce fichier |

## Images

Ordre conseillé ; `cover.png` en image principale (vignette des listes, recadrée au centre) :

1. `cover.png` — les Messagers du bain du Rêve, titre du mod et objets rechargés.
2. `banner.png` — titre et promesse.
3. `how-it-works.png` — les trois moments de recharge.
4. `items.png` — les 19 objets par défaut et leur maximum transportable.
5. `install.png` — les trois façons d'installer : prêt à l'emploi, outil, application Bloodborne Legendary Run
   (page Modding).

`legendary-run.png` n'entre pas dans la galerie : elle illustre la section *My other mods and projects*, en bas de
`description.bbcode`, et mène à la page de téléchargement du site de Bloodborne Legendary Run
(<https://bloodborne-legendary-run.com/en/download>) ; la puce renvoie à sa page Nexus (mod 833). Un nouveau projet
y ajoute sa planche et sa puce.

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
  - à préciser dans *Credits* : « Ne pas réuploader le fichier prêt à l'emploi ni les fichiers générés (`.dcx`) : ils
    contiennent des données de FromSoftware ».
  - Crédits : communauté du modding FromSoftware (Smithbox, WitchyBND, DarkScript3, Paramdex), images du jeu
    © FromSoftware / SIE via bloodborne-wiki.com, lien vers le dépôt
    GitHub (Nexus exige les crédits et le lien vers les sources dans la description : c'est déjà le cas).
- **Tags** : *Gameplay*, *Quality of Life*, *Items*, *Tools*, *Patchers* — selon ceux que Nexus propose pour le jeu.

## Après publication

- Les README et les fiches techniques (`docs/TECHNICAL*.md`) renvoient déjà à la page : bouton *Ready to use* /
  *Prêt à l'emploi*, sections *Install* / *Installation*.
- Mise à jour : nouvelle version dans `Directory.Build.props` et `CHANGELOG.md`, poussée sur `main`. La CI publie la
  release GitHub puis ajoute l'outil sur Nexus (section suivante) ; le fichier prêt à l'emploi se construit et
  s'envoie ensuite depuis le poste ([Fichier prêt à l'emploi](#fichier-prêt-à-lemploi)).

## Publication automatique

Page : <https://www.nexusmods.com/bloodborne/mods/856>. Le job **Nexus Mods** (`nexus`) de `.github/workflows/ci.yml`
suit le job `release` sur chaque push sur `main` et ajoute la version de `Directory.Build.props` au fichier `tool`
déclaré dans `release/nexus.json`.

### Ce qui part

| Champ Nexus | Valeur |
|---|---|
| Archive | L'asset `bb-auto-refill-<version>-win-x64.zip` de la release GitHub `v<version>`, à l'octet près, après `gh attestation verify` : l'attestation de `SECURITY.md` vaut aussi pour la copie Nexus. Jamais l'artefact du run : un push ultérieur reconstruit d'autres octets. |
| `version` | La version seule (`1.2.0`) : la clé qui dit si elle est déjà sur Nexus |
| `name` | `displayName` du fichier `tool` de `release/nexus.json` : `bb-auto-refill {version} (Windows)` |
| `description` | Le fichier que nomme sa `description` (`file-description.txt`), 255 caractères au plus |
| `file_category` | `main` |
| `archive_existing_file` | `true` : la version précédente passe aux archives |
| `update_mod_version` | `true` : la version affichée par la page suit |
| `allow_mod_manager_download` | Repris de la dernière version déposée (désactivé aujourd'hui) |

Le changelog Nexus reprend une ligne par puce de `CHANGELOG.md` (titres et paragraphes exclus, Markdown réduit au
texte) pour chaque version parue depuis la plus haute version X.Y.Z du fichier Nexus, la plus récente d'abord ; faute
d'une telle version, celle envoyée seule. Il ne s'ajoute qu'à une version qui n'en a pas encore : l'API ne fait
qu'ajouter.

### Le job

1. Lit les versions du fichier. Si la version y est déjà (reprise, push ultérieur, envoi à la main), rien ne part.
2. Sinon envoie l'archive en plusieurs parties (adresses présignées, la clé d'API n'y part jamais), attend qu'elle soit
   disponible (dix minutes au plus), crée la version puis la relit : elle doit peser exactement l'archive.
3. Ajoute le changelog s'il manque.
4. Dit l'état de l'analyse antivirus. Une **quarantaine** est un avertissement, pas un échec : ce n'est pas une
   détection (VirusTotal 0/58 sur la 1.0.0), Nexus n'en donne pas la cause, et seul son support la lève. La version
   précédente passant aux archives, le fichier de l'outil n'offre alors qu'une version en quarantaine jusqu'à la
   levée.

Le job est idempotent : un échec se rattrape au push suivant sur `main`, ou en relançant le job. Chaque PR vérifie hors
ligne la fiche, le nom et le changelog de sa version (`python -m release.nexus check`) : une version que Nexus
refuserait échoue avant `main`. Le code (`release/nexus/`) est repris de l'édition autonome de Bloodborne Legendary
Run, éprouvé contre l'API v3, et n'emploie que la bibliothèque standard de Python.

### Activer

`modId` et `fileId` de `release/nexus.json` sont les identifiants de l'onglet *Advanced* du fichier (Manage → Files →
⋮ → Advanced) ; `modId` n'est pas le numéro de l'URL.

1. Environnement GitHub `nexus-mods`, réservé à la branche `main`, sans relecteurs requis (une approbation en attente
   bloquerait la publication).
2. Secret `NEXUS_API_KEY` de cet environnement : la clé d'API personnelle du compte qui gère la page (réglages du
   compte Nexus), passée sur l'entrée standard, jamais en argument :
   `gh secret set NEXUS_API_KEY --env nexus-mods --repo LINDECKER-Charles/bloodborne-mod-auto-from-storage`.

3. Variable de dépôt `NEXUS_PUBLISH=true`. Vide ou toute autre valeur : le job ne tourne pas.

### Limites

- Republier sous la même version ne rafraîchit pas Nexus : relever `<Version>`.
- La description de la page, son résumé et ses images ne sont pas gérés : seuls le fichier et son changelog suivent.
- Une version éditée à la main sur Nexus doit garder la forme exacte de `Directory.Build.props` (`1.0.0`, pas `1`),
  sinon le job la renvoie.

## Fichier prêt à l'emploi

Le mod déjà construit pour Bloodborne 1.09 (CUSA03173), avec la liste d'objets par défaut : un fichier `ready` de
`release/nexus.json`, envoyé depuis le poste du mainteneur. Il contient un fichier du jeu modifié : la CI n'a pas de
fichiers du jeu, et l'archive ne va ni dans git ni dans la release GitHub.

### Construire

Une fois la release GitHub `v<version>` publiée par la CI :

```powershell
.\release\ready.ps1 -Version <version> -Game <dossier du jeu dumpé>
```

Le script télécharge l'outil de la release, vérifie son attestation, construit le mod avec la liste d'objets de cette
release et refuse toute autre source que le `gameparam.parambnd.dcx` de la 1.09 attendu (SHA-256 `581e2830…`, relevé
sur le dump du mainteneur, `param.sfo` 01.09). Il produit `artifacts/bb-auto-refill-<version>-ready-1.09.zip` et son
`.sha256` :

| Contenu | Rôle |
|---|---|
| `AutoRefillFromStorage/dvdroot_ps4/param/gameparam/gameparam.parambnd.dcx` | Le mod, chargé tel quel par bbport (`mods\`) et shadPS4 (`<jeu>-mods\`) |
| `AutoRefillFromStorage/auto-refill-from-storage.manifest.json` | Le manifeste de l'outil, sans le chemin du dump : `install` et `uninstall` reconnaissent ce mod et peuvent le remplacer ou le retirer |
| `AutoRefillFromStorage/README.txt` | Installation, désinstallation, compatibilité (anglais et français) : `release/ready/README.txt` |

Le build est reproductible : la 1.0.0 donne `11d70eb5…` pour le `.dcx`. Cette archive n'a pas d'attestation propre :
seul l'outil qui la construit en a une.

### Publier

- **Premier envoi** : fait à la main le 2026-12-02 (formulaire de la section [Fichiers](#fichiers)), `fileId`
  8508345 reporté dans le fichier `ready` de `release/nexus.json`. Un nouveau fichier déclaré y entre avec
  `"fileId": null` : `check` le vérifie, `publish` refuse de partir tant que son premier envoi n'a pas été fait ainsi.
- **Versions suivantes** : la clé d'API du coffre (`Bloodborne-Legendary-Run/.env.nexus`) dans `NEXUS_API_KEY`, le
  temps de la commande, puis

  ```sh
  python -m release.nexus publish --file ready --version <version> --archive artifacts/bb-auto-refill-<version>-ready-1.09.zip
  ```

  Même publieur que la CI : une version déjà présente ne repart pas, la précédente passe aux archives, le changelog
  de la version n'est ajouté qu'une fois pour les deux fichiers.
