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
- Mise à jour : nouvelle version dans `Directory.Build.props` et `CHANGELOG.md`, poussée sur `main`. La CI publie la
  release GitHub puis l'ajoute sur Nexus (section suivante) : plus d'envoi à la main.

## Publication automatique

Page : <https://www.nexusmods.com/bloodborne/mods/856>. Le job **Nexus Mods** (`nexus`) de `.github/workflows/ci.yml`
suit le job `release` sur chaque push sur `main` et ajoute la version de `Directory.Build.props` au fichier principal
déclaré dans `release/nexus.json`.

### Ce qui part

| Champ Nexus | Valeur |
|---|---|
| Archive | L'asset `bb-auto-refill-<version>-win-x64.zip` de la release GitHub `v<version>`, à l'octet près, après `gh attestation verify` : l'attestation de `SECURITY.md` vaut aussi pour la copie Nexus. Jamais l'artefact du run : un push ultérieur reconstruit d'autres octets. |
| `version` | La version seule (`1.2.0`) : la clé qui dit si elle est déjà sur Nexus |
| `name` | `displayName` de `release/nexus.json` : `bb-auto-refill {version} (Windows)` |
| `description` | `file-description.txt`, 255 caractères au plus |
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
4. Dit l'état de l'analyse antivirus. Une **quarantaine** est un avertissement, pas un échec : l'exécutable seul suffit
   souvent à la déclencher, et seul le support de Nexus la lève. La version précédente passant aux archives, la page
   n'offre alors qu'un fichier en quarantaine jusqu'à la levée.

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
