Bloodborne - Auto-refill from storage (ready to use, game 1.09)
https://www.nexusmods.com/bloodborne/mods/856
https://github.com/LINDECKER-Charles/bloodborne-mod-auto-from-storage

=== ENGLISH ===

The default consumables (Fire Paper, Beast Blood Pellets, Throwing Knives...) refill from storage the way Blood
Vials and Quicksilver Bullets already do: when you rest at a lamp, die, or travel to the Hunter's Dream.

This is the mod already built, for Bloodborne PS4 CUSA03173 at patch 1.09. It replaces one game file,
dvdroot_ps4\param\gameparam\gameparam.parambnd.dcx: only the refill flag (isAutoReplenish) of these items differs from
the original.

INSTALL
  bbport  : extract this archive into bbport's mods folder, so that you get mods\AutoRefillFromStorage\dvdroot_ps4.
            Restart the game: bbport enables a new mod folder by itself ("Mods & patches").
  shadPS4 : copy the dvdroot_ps4 folder and auto-refill-from-storage.manifest.json into the "-mods" folder next to the
            game folder (for a game in D:\Games\CUSA03173: D:\Games\CUSA03173-mods). Restart the game.

UNINSTALL
  bbport  : delete mods\AutoRefillFromStorage.
  shadPS4 : delete gameparam.parambnd.dcx and auto-refill-from-storage.manifest.json from the "-mods" folder.

COMPATIBILITY
  It replaces gameparam.parambnd.dcx as a whole: with another mod that replaces it too, the last one loaded wins.
  To choose your own items, play another version of the game, or keep another param mod, use the tool instead
  (bb-auto-refill, Windows, on the same page): it builds the mod from your own copy of the game, and can replace or
  remove this one.

This file contains FromSoftware data: please do not re-upload it. Link the mod page instead.

=== FRANÇAIS ===

Les consommables par défaut (Papier de feu, Granulés de sang de monstre, Poignards à lancer...) se rechargent depuis
le stockage comme les Fioles de sang et les Balles de vif-argent : au repos à une lanterne, à la mort, en voyageant
vers le Rêve du chasseur.

C'est le mod déjà construit, pour Bloodborne PS4 CUSA03173 en version 1.09. Il remplace un fichier du jeu,
dvdroot_ps4\param\gameparam\gameparam.parambnd.dcx : seul le drapeau de recharge (isAutoReplenish) de ces objets
diffère de l'original.

INSTALLER
  bbport  : extrais cette archive dans le dossier mods de bbport, pour obtenir mods\AutoRefillFromStorage\dvdroot_ps4.
            Relance le jeu : bbport active seul un nouveau dossier de mod (« Mods & patches »).
  shadPS4 : copie le dossier dvdroot_ps4 et auto-refill-from-storage.manifest.json dans le dossier « -mods » voisin
            du dossier du jeu (pour un jeu dans D:\Jeux\CUSA03173 : D:\Jeux\CUSA03173-mods). Relance le jeu.

DÉSINSTALLER
  bbport  : supprime mods\AutoRefillFromStorage.
  shadPS4 : supprime gameparam.parambnd.dcx et auto-refill-from-storage.manifest.json du dossier « -mods ».

COMPATIBILITÉ
  Il remplace gameparam.parambnd.dcx en entier : avec un autre mod qui le remplace aussi, le dernier chargé gagne.
  Pour choisir tes objets, jouer une autre version du jeu ou garder un autre mod de params, prends plutôt l'outil
  (bb-auto-refill, Windows, sur la même page) : il construit le mod depuis ta propre copie du jeu, et peut remplacer
  ou retirer celui-ci.

Ce fichier contient des données de FromSoftware : merci de ne pas le réuploader. Partage plutôt la page du mod.
