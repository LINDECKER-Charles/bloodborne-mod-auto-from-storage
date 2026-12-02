# Fiche technique — Auto-refill from Storage

[English](TECHNICAL.md) · **Français** · [← Retour au README](../README.fr.md)

## En bref

| Caractéristique | Détail |
|---|---|
| **Jeu** | Bloodborne (PS4), CUSA03173 — version 1.09 conseillée |
| **Tourne sur** | bbport, shadPS4 |
| **Param modifié** | `EquipParamGoods.isAutoReplenish`, un bit par objet choisi |
| **Fichier généré** | `param/gameparam/gameparam.parambnd.dcx` |
| **Objets** | 19 par défaut, 69 acceptés |
| **Outil** | `bb-auto-refill`, exécutable Windows x64 autonome, hors ligne, compilé avec .NET 10 |
| **Téléchargements** | prêt à l'emploi pour la version 1.09 ([Nexus Mods](https://www.nexusmods.com/bloodborne/mods/856?tab=files)), ou l'outil qui le génère depuis ton propre dump |
| **Fichiers du jeu distribués** | aucun sur GitHub ; seul le fichier prêt à l'emploi de Nexus Mods porte le fichier modifié |

**Sommaire** — [Principe](#principe) · [Prérequis](#prérequis) · [Installation](#installation) ·
[Ligne de commande](#ligne-de-commande) · [Configuration](#configuration) · [Compatibilité](#compatibilité) ·
[Tester en jeu](#tester-en-jeu) · [Développement](#développement) · [Remerciements](#remerciements) ·
[Mentions légales](#mentions-légales)

## Principe

La table des objets du jeu (`EquipParamGoods`) a un drapeau `isAutoReplenish` (自動補充するか, « recharger
automatiquement »). Dans le jeu d'origine, il ne vaut 1 que pour les Balles de vif-argent (900) et la Fiole de sang
(1000). Le mod le met à 1 sur les objets de [`config/auto-refill-items.json`](../config/auto-refill-items.json) : ils
passent par le même mécanisme de recharge que les fioles, aux mêmes moments, jusqu'au maximum transportable, en
puisant dans le stockage. Quitter le Rêve par une pierre tombale ne déclenche aucune recharge, et n'en a pas besoin :
l'arrivée au Rêve vient de recharger.

`bb-auto-refill` lit ton dump, modifie un bit par objet dans `param/gameparam/gameparam.parambnd.dcx`, puis vérifie
le résultat par un diff octet par octet : seuls ces bits diffèrent.

```mermaid
flowchart LR
    dump["Ton dump<br/>(CUSA03173)"] --> params["gameparam.parambnd.dcx<br/>isAutoReplenish = 1<br/>sur chaque objet choisi"]
    params --> verify{"Vérification<br/>diff octets"}
    verify --> bbport["bbport<br/>mods\AutoRefillFromStorage"]
    verify --> shad["shadPS4<br/>[jeu]-mods\dvdroot_ps4"]
```

### Objets par défaut (19)

| Objet | Max | Objet | Max |
|---|---:|---|---:|
| Antidote | 10 | Cocktail Molotov avec corde | 10 |
| Tranquillisant | 10 | Molotov à corde à déclenchement tardif | 10 |
| Granulé de sang de monstre | 10 | Mixture âcre à base de sang | 10 |
| Élixir bleu | 10 | Brume engourdissante | 10 |
| Cocktail Molotov | 10 | Papier de feu | 10 |
| Molotov à déclenchement tardif | 10 | Papier de foudre | 10 |
| Poignard empoisonné | 20 | Cendre de moelle osseuse | 10 |
| Jarre d'huile | 10 | Élixir de plomb | 3 |
| Galet | 20 | Lame en os de chaman | 3 |
| Poignard à lancer | 20 | | |

« Max » est la quantité transportable (version 1.09) : une recharge complète jusque-là si le stockage en contient
assez.

## Prérequis

- **bbport** ou **shadPS4**, qui lance Bloodborne CUSA03173.
- Prêt à l'emploi : version 1.09.
- Outil : ton propre dump de Bloodborne (le dossier qui contient `eboot.bin` et `dvdroot_ps4`), version 1.09
  conseillée, et Windows pour la release. Autres systèmes : compiler depuis les sources (voir
  [Développement](#développement)).

## Installation

### Prêt à l'emploi

Le fichier Nexus Mods `bb-auto-refill-<version>-ready-1.09.zip` contient un dossier, `AutoRefillFromStorage` : le mod
tel que bbport le charge (`dvdroot_ps4\param\gameparam\gameparam.parambnd.dcx`), le manifeste de l'outil et un
README. Il est construit depuis la version 1.09 avec les objets par défaut, par l'outil de la release elle-même
([`release/ready.ps1`](../release/ready.ps1)).

- **bbport** : l'extraire dans `mods`, pour obtenir `mods\AutoRefillFromStorage\dvdroot_ps4`.
- **shadPS4** : copier `dvdroot_ps4` et `auto-refill-from-storage.manifest.json` dans `<jeu>-mods`, à côté du dossier
  du jeu.

Relancer le jeu. Pour le retirer : supprimer `mods\AutoRefillFromStorage` (bbport), ou le `.dcx` et le manifeste de
`<jeu>-mods` (shadPS4). Le manifeste est celui de l'outil : `install` remplace ce mod et `uninstall` le retire, vérifié
par hash comme un mod construit par l'outil.

### Avec l'outil

1. Télécharger `bb-auto-refill-<version>-win-x64.zip` depuis la
   [dernière release](https://github.com/LINDECKER-Charles/bloodborne-mod-auto-from-storage/releases/latest) (ou
   Nexus Mods) et l'extraire où tu veux — **pas** dans le dossier `mods` de bbport.
2. Double-cliquer `install-bbport.cmd` ou `install-shadps4.cmd`. L'outil affiche le dossier trouvé avant de s'en
   servir.
3. Relancer le jeu.

bbport active de lui-même un nouveau dossier de mod (page « Mods & patches » du launcher).

Chaque dossier vient du premier de : un dossier glissé sur le `.cmd` (`--dir`), `local.settings.json` (copier
`local.settings.example.json`), puis la détection :

- **bbport** ne retient pas son propre emplacement. Son launcher retient le jeu qu'il lance (`game_dir` de
  `%APPDATA%\bbport-launcher\settings.json`) : bbport est cherché au-dessus de ce dossier de jeu et à côté, puis
  au-dessus de l'outil (release extraite dans bbport). Un dossier bbport contient `Bloodborne.exe` et
  `scripts\mods.py`.
- **shadPS4** : Bloodborne parmi ses dossiers de jeux (`General.install_dirs` de `%APPDATA%\shadPS4\config.json`),
  parcourus comme le fait son launcher : un jeu contient `sce_sys\param.sfo` et `eboot.bin`, cinq niveaux au plus,
  `-UPDATE` et `-patch` ignorés. Jamais repris de `gameDir` ni du launcher bbport ; si shadPS4 liste lui-même le jeu que
  lance bbport, l'installation prévient que bbport charge aussi le mod.
- **Jeu à lire** (`list`, `build`, `install bbport`) : `gameDir`, sinon le jeu du launcher bbport, sinon celui trouvé
  dans shadPS4.

Rien trouvé, ou plusieurs candidats : l'outil s'arrête et dit où il a cherché ; glisser alors le dossier sur le `.cmd`.
Un shadPS4 portable (`user` à côté de son exécutable) ou ancien (réglages dans `config.toml`) n'est pas lu.

> Windows peut signaler un éditeur inconnu : l'exécutable n'est pas signé. Il est compilé depuis ce dépôt par GitHub
> Actions et ne se connecte jamais à internet. Pour vérifier qu'un téléchargement est bien ce build :
> [Verify a release](../SECURITY.md#verify-a-release) (en anglais).

Pour désinstaller : pareil avec `uninstall-bbport.cmd` ou `uninstall-shadps4.cmd`. Seuls les fichiers posés par
l'outil (vérifiés par hash) sont retirés, et le jeu retrouve son comportement d'origine.

## Ligne de commande

Les `.cmd` sont des raccourcis de `bb-auto-refill.exe` :

```sh
bb-auto-refill list                               # candidats, drapeau de recharge, présence dans la liste (--all : tous les objets)
bb-auto-refill reference                          # réécrire config/README.txt depuis le jeu
bb-auto-refill build                              # générer le mod dans out/AutoRefillFromStorage
bb-auto-refill install bbport [--dir <bbport>]    # <bbport>\mods\AutoRefillFromStorage
bb-auto-refill install shadps4 [--dir <jeu>]      # <jeu>-mods\dvdroot_ps4\...
bb-auto-refill uninstall bbport|shadps4 [--dir <dossier>]
```

Options : `--game <dossier>` (dump à lire), `--items <fichier>` (autre liste d'objets), `--base <fichier>` (cumul avec
un autre mod, [ci-dessous](#cumuler-avec-un-autre-mod-de-params)), `--force` (remplacer un fichier que l'outil n'a pas
posé). `bb-auto-refill --help` liste tout.

## Configuration

### Changer la liste

Éditer [`config/auto-refill-items.json`](../config/auto-refill-items.json) (ID + nom anglais du jeu, contrôlé à la
génération), puis relancer l'installation. L'outil le lit quand il génère le mod ; le jeu ne le lit jamais.

- **Toutes les valeurs possibles** : [`config/README.txt`](../config/README.txt), livré à côté, décrit le format et
  liste les 69 objets acceptés, avec leurs noms anglais et français. Les 19 objets par défaut sont marqués `yes`. Un
  objet qui ne va pas au stockage ou ne se porte qu'en un exemplaire est refusé. `list` lit le même tableau dans ton
  propre jeu.
- **Valeurs par défaut** : sans le fichier, ou sans sa clé `items`, l'outil prend sa copie intégrée de la liste
  livrée.
- **Erreurs** : un JSON cassé, une clé inconnue (une faute de frappe comme `"item"`), une liste vide ou un ID en
  double arrêtent la génération avec une erreur. Les valeurs par défaut ne remplacent jamais en silence un fichier
  que tu as écrit.

### Cumuler avec un autre mod de params

Un mod de params remplace toute l'archive `gameparam.parambnd.dcx` : le dernier chargé gagne. Pour garder les deux,
générer celui-ci **sur** le fichier de l'autre mod :

```sh
bb-auto-refill install bbport --base "<autre mod>\dvdroot_ps4\param\gameparam\gameparam.parambnd.dcx"
```

puis placer ce mod **après** l'autre dans « Mods & patches » de bbport : son fichier de params contient les deux
changements, les autres fichiers de l'autre mod restent actifs. `install` signale les autres mods qui remplacent les
params. Sous shadPS4, `install shadps4 --base <fichier> --force` remplace le fichier de `-mods` par la version cumulée.

## Compatibilité

- **bbport** : si `bbport.ini` a un `fov` différent de 43, le champ de vision de bbport passe par le même fichier et
  est ignoré tant que le mod est actif (l'outil le signale).
- **shadPS4** : `<jeu>-mods` est lu avant `<jeu>-UPDATE` ; l'outil génère depuis le fichier effectif (mise à jour
  d'abord). bbport lit aussi `<jeu>-mods` : si shadPS4 et bbport partagent le même dossier de jeu, un mod posé pour
  shadPS4 est actif dans bbport, et `uninstall bbport` ne le retire pas (`uninstall shadps4` le fait).
- **Co-op seamless (BBSC)** : compatible. Ses fichiers (`seamless\`) remplacent des fichiers d'événements et
  modifient le HUD, jamais les params.
- **En ligne** : seuls des fichiers de jeu locaux changent, rien n'est envoyé au serveur. Pas de patch de
  l'exécutable : bbport désactive ces patchs en ligne, pas les fichiers de mods.
- **Sauvegardes** : non modifiées. Retirer le mod rend le comportement d'origine.

## Tester en jeu

1. Mettre au stockage au moins 10 Papiers de feu, n'en garder que 2 sur soi.
2. Mourir, ou se reposer à une lanterne, ou voyager.
3. Attendu : 10 Papiers de feu sur soi, le stockage diminué d'autant.

## Développement

SDK .NET 10 ou plus récent, et le sous-module des formats : cloner avec `--recurse-submodules` (ou
`git submodule update --init`).

```sh
dotnet build BloodborneAutoRefill.slnx
dotnet test BloodborneAutoRefill.slnx   # les tests sur fichiers du jeu sont ignorés sans dump (BB_GAME_DIR ou local.settings.json)
dotnet run --project src/AutoRefill -- list
```

Depuis un clone, l'outil trouve `config/` et `local.settings.json` à la racine du dépôt et écrit dans `out/`.

| Dossier | Contenu |
|---|---|
| `lib/bloodborne-formats` | Sous-module ([bloodborne-formats](https://github.com/LINDECKER-Charles/bloodborne-formats)) : lecture et écriture des formats du jeu, DCX, BND4, PARAMDEF, PARAM, FMG, EMEVD. |
| `src/AutoRefill` | L'outil du mod (`bb-auto-refill`) : patch, assemblage, déploiement bbport et shadPS4. |
| `src/Bloodborne.Dump` | Extraction de données de référence depuis un dump (`bb-dump`). |
| `release/` | Assemblage de la release (`package.ps1`), fichiers livrés à côté de l'exécutable, mod prêt à l'emploi pour Nexus Mods (`ready.ps1`, `ready/`) et publication sur Nexus Mods (`nexus/`, `nexus.json`). |
| `docs/` | Cette fiche, illustrations et leurs sources, page Nexus Mods. |

`release/package.ps1` produit l'archive Windows autonome dans `artifacts/`. Une nouvelle `<Version>` de
`Directory.Build.props` arrivée sur `main` est publiée en release GitHub une fois la CI passée, puis ajoutée sur Nexus
Mods. `release/ready.ps1` construit ensuite, sur le poste du mainteneur, le mod prêt à l'emploi pour la version 1.09
depuis cette release, pour son propre fichier Nexus Mods. Voir
[CONTRIBUTING.md](../CONTRIBUTING.md#releases).

## Remerciements

Merci à la communauté du modding FromSoftware, dont les outils et la documentation (Smithbox, WitchyBND, DarkScript3,
Paramdex) cartographient ces formats. L'outil lit les définitions de params livrées avec le jeu lui-même (PARAMDEF) et
ne dépend d'aucune bibliothèque de modding tierce.

## Mentions légales

Projet de fan non officiel, sans lien avec FromSoftware ni Sony Interactive Entertainment, ni approuvé par eux.
Bloodborne est une marque de Sony Interactive Entertainment. Ce dépôt et ses releases GitHub ne contiennent **aucun
fichier du jeu** : l'outil génère le mod sur ta machine depuis ta propre copie du jeu. Seule la page Nexus Mods propose
aussi le mod déjà construit pour la version 1.09. Les fichiers générés (`out/`, `*.dcx`) contiennent des données de
FromSoftware : ne pas les redistribuer.

Code sous [licence MIT](../LICENSE). Les illustrations de `docs/images` montrent des images du jeu © FromSoftware / Sony
Interactive Entertainment, via bloodborne-wiki.com, et le logo Bloodborne Legendary Run appartient à son projet : ni
les unes ni l'autre ne relèvent de la licence MIT (voir [docs/images/CREDITS.md](images/CREDITS.md)).
