<p align="center">
  <a href="https://bloodborne-legendary-run.com"><img src="docs/images/blr-logo.png" alt="Bloodborne Legendary Run" width="128"></a>
</p>

<h1 align="center">Auto-refill from Storage</h1>

<p align="center">
  <i>Un mod Bloodborne pour <b>bbport</b> et <b>shadPS4</b> — par <a href="https://bloodborne-legendary-run.com">Bloodborne Legendary Run</a></i>
</p>

<p align="center"><a href="README.md">English</a> · <b>Français</b></p>

<p align="center">
  <a href="https://github.com/LINDECKER-Charles/bloodborne-mod-auto-from-storage/actions/workflows/ci.yml"><img src="https://github.com/LINDECKER-Charles/bloodborne-mod-auto-from-storage/actions/workflows/ci.yml/badge.svg" alt="CI"></a>
  <a href="https://github.com/LINDECKER-Charles/bloodborne-mod-auto-from-storage/releases/latest"><img src="https://img.shields.io/github/v/release/LINDECKER-Charles/bloodborne-mod-auto-from-storage?color=c9a25e&labelColor=131718" alt="Release"></a>
  <img src="https://img.shields.io/badge/Bloodborne-PS4%201.09-8a0303?labelColor=131718" alt="Bloodborne PS4 1.09">
  <img src="https://img.shields.io/badge/tourne%20sur-bbport%20%C2%B7%20shadPS4-9c7c4a?labelColor=131718" alt="Tourne sur bbport et shadPS4">
  <a href="LICENSE"><img src="https://img.shields.io/badge/licence-MIT-dbd9d5?labelColor=131718" alt="Licence : MIT"></a>
</p>

<p align="center"><img src="docs/images/banner.png" alt="Auto-refill from Storage — les consommables se rechargent depuis le stockage, comme les Fioles de sang et les Balles de vif-argent" width="100%"></p>

<p align="center">
  Papier de feu, Granulés de sang de monstre, Poignards à lancer… les consommables choisis se rechargent<br>
  depuis le stockage exactement comme les Fioles de sang et les Balles de vif-argent.<br>
  <b>Plus besoin de repasser par le stockage entre deux boss.</b>
</p>

<p align="center">
  <a href="https://github.com/LINDECKER-Charles/bloodborne-mod-auto-from-storage/releases/latest"><img src="https://img.shields.io/badge/T%C3%A9l%C3%A9charger-Windows%20x64-8a0303?style=for-the-badge&labelColor=131718" alt="Télécharger pour Windows x64"></a>
  &nbsp;
  <a href="docs/TECHNICAL.fr.md"><img src="https://img.shields.io/badge/Fiche%20technique-%E2%86%92-c9a25e?style=for-the-badge&labelColor=131718" alt="Fiche technique"></a>
</p>

## Quand les objets se rechargent

<p align="center"><img src="docs/images/how-it-works.png" alt="Lanterne, mort, voyage vers le Rêve du chasseur" width="100%"></p>

Les moments de recharge du jeu lui-même — **repos à une lanterne, mort, voyage vers le Rêve du chasseur** —
s'appliquent maintenant aussi à tes objets. Confirmé en jeu (bbport). Ça ne marche pas chez toi ?
[Ouvre une issue](https://github.com/LINDECKER-Charles/bloodborne-mod-auto-from-storage/issues/new?template=bug_report.yml).

## Ce qui se recharge

<p align="center"><img src="docs/images/items.png" alt="Les 19 consommables par défaut, chacun rechargé jusqu'au maximum transportable" width="100%"></p>

19 consommables par défaut, chacun rechargé jusqu'au maximum transportable, en puisant dans le stockage. Ta propre
liste se règle dans [`config/auto-refill-items.json`](config/auto-refill-items.json) : tous les objets acceptés sont
listés dans [`config/README.txt`](config/README.txt).

## Installation

<p align="center"><img src="docs/images/install.png" alt="Installation en trois étapes : extraire, double-cliquer le script d'installation, relancer le jeu" width="100%"></p>

1. **Extraire** `bb-auto-refill-<version>-win-x64.zip` depuis la
   [dernière release](https://github.com/LINDECKER-Charles/bloodborne-mod-auto-from-storage/releases/latest) où tu
   veux — **pas** dans le dossier `mods` de bbport.
2. **Double-cliquer** le script correspondant : `install-bbport.cmd` ou `install-shadps4.cmd`. Il trouve bbport à
   côté du jeu que lance son launcher, et Bloodborne parmi les dossiers de jeux de shadPS4, puis affiche le dossier
   retenu. Introuvable, ou plusieurs candidats ? Glisser plutôt le dossier sur le script : pour **bbport**, ton
   dossier bbport (celui qui contient `Bloodborne.exe`) ; pour **shadPS4**, le dossier du jeu (celui qui contient
   `eboot.bin`).
3. **Relancer le jeu.** bbport active le mod de lui-même.

Il te faut **ton propre dump** de Bloodborne (CUSA03173, version 1.09 conseillée) et Windows — autres systèmes :
[compiler depuis les sources](docs/TECHNICAL.fr.md#développement).

> Windows peut signaler un éditeur inconnu : l'exécutable n'est pas signé. Il est compilé depuis ce dépôt par GitHub
> Actions et ne se connecte jamais à internet.

## Désinstallation

1. **Double-cliquer** le script correspondant, dans le dossier extrait (ou y glisser le même dossier qu'à
   l'installation) :
   - **bbport** — `uninstall-bbport.cmd` : il supprime `mods\AutoRefillFromStorage` ;
   - **shadPS4** — `uninstall-shadps4.cmd` : il retire les fichiers du mod de `<jeu>-mods`.
2. **Relancer le jeu** : seules les Fioles de sang et les Balles de vif-argent se rechargent de nouveau.

L'outil ne retire que ce qu'il a posé, et s'arrête sans rien supprimer si un fichier n'est pas le sien (remplacé
depuis par un autre mod, par exemple). Tes sauvegardes ne sont pas touchées. Si shadPS4 et bbport partagent le même
dossier de jeu, un mod posé pour shadPS4 est aussi actif dans bbport : le retirer avec `uninstall-shadps4.cmd`.

## Bon à savoir

<table>
  <tr>
    <td width="50%" valign="top"><b>Aucun fichier du jeu distribué</b><br>L'outil génère le mod depuis ton propre
    dump, puis prouve par diff qu'il n'a rien changé d'autre.</td>
    <td width="50%" valign="top"><b>En ligne</b><br>Seuls des fichiers de jeu locaux changent, rien n'est envoyé au
    serveur. Pas de patch de l'exécutable.</td>
  </tr>
  <tr>
    <td valign="top"><b>Autres mods</b><br>Un mod de params remplace le même fichier : le dernier chargé gagne. Les
    deux <a href="docs/TECHNICAL.fr.md#cumuler-avec-un-autre-mod-de-params">se cumulent</a>.</td>
    <td valign="top"><b>Co-op seamless (BBSC)</b><br>Compatible : elle remplace des fichiers d'événements, pas les params.</td>
  </tr>
</table>

## Fiche technique

Fonctionnement interne, ligne de commande, configuration, compatibilité, test en jeu et développement :
**[docs/TECHNICAL.fr.md](docs/TECHNICAL.fr.md)**.

[Principe](docs/TECHNICAL.fr.md#principe) ·
[Ligne de commande](docs/TECHNICAL.fr.md#ligne-de-commande) ·
[Configuration](docs/TECHNICAL.fr.md#configuration) ·
[Compatibilité](docs/TECHNICAL.fr.md#compatibilité) ·
[Tester en jeu](docs/TECHNICAL.fr.md#tester-en-jeu) ·
[Développement](docs/TECHNICAL.fr.md#développement)

---

<sub>Projet de fan non officiel, sans lien avec FromSoftware ni Sony Interactive Entertainment, ni approuvé par eux.
Bloodborne est une marque de Sony Interactive Entertainment. Code sous [licence MIT](LICENSE). Les illustrations
montrent des images du jeu © FromSoftware / Sony Interactive Entertainment, via bloodborne-wiki.com, et le logo
Bloodborne Legendary Run appartient à son projet : ni les unes ni l'autre ne relèvent de la licence MIT
([crédits](docs/images/CREDITS.md)).</sub>
