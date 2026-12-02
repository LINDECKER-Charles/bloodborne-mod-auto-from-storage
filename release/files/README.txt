Bloodborne - Auto-refill from storage
https://github.com/LINDECKER-Charles/bloodborne-mod-auto-from-storage

=== ENGLISH ===

Your chosen consumables (Fire Paper, Beast Blood Pellets, Throwing Knives...) refill from storage the way Blood
Vials and Quicksilver Bullets already do: when you rest at a lamp, die, or travel to the Hunter's Dream.

This archive holds a tool, not game files. It builds the mod on your machine from YOUR OWN copy of Bloodborne
(PS4 CUSA03173, patch 1.09 recommended), for bbport or shadPS4.

INSTALL
  Double-click install-bbport.cmd (bbport) or install-shadps4.cmd (shadPS4), then restart the game.
  The tool finds bbport next to the game its launcher plays, and Bloodborne among shadPS4's game folders, and shows
  the folder it uses. Not found, or more than one? Drop the folder onto the .cmd file instead: your bbport folder (the
  one holding Bloodborne.exe), or the game folder shadPS4 runs (the one holding eboot.bin). To keep it, copy
  local.settings.example.json to local.settings.json and fill it in.

UNINSTALL
  Same with uninstall-bbport.cmd or uninstall-shadps4.cmd. Only the files this tool created are removed.

CHOOSE THE ITEMS
  Edit config\auto-refill-items.json, then run the install again.
  config\README.txt lists every possible value: the format, and every item the mod accepts (defaults marked "yes").
  Without the file, the tool uses those defaults. list.cmd reads the same list from your own game.

NOTES
  - The console messages are in French. "Erreur" lines explain what is missing (usually a folder).
  - Windows may warn that the publisher is unknown: the executable is not code-signed. It is built from the public
    source by GitHub Actions, and never connects to the internet.
  - The files the tool generates (*.dcx) contain FromSoftware data: do not share them.

Full documentation, troubleshooting and source code: see the GitHub page above.

=== FRANÇAIS ===

Les consommables choisis (Papier de feu, Granulés de sang de monstre, Poignards à lancer...) se rechargent depuis le
stockage comme les Fioles de sang et les Balles de vif-argent : au repos à une lanterne, à la mort, en voyageant vers
le Rêve du chasseur.

Cette archive contient un outil, pas de fichier du jeu. Il génère le mod sur ta machine depuis TA PROPRE copie de
Bloodborne (PS4 CUSA03173, version 1.09 conseillée), pour bbport ou shadPS4.

INSTALLER
  Double-clique install-bbport.cmd (bbport) ou install-shadps4.cmd (shadPS4), puis relance le jeu.
  L'outil trouve bbport à côté du jeu que lance son launcher, et Bloodborne parmi les dossiers de jeux de shadPS4, et
  affiche le dossier retenu. Introuvable, ou plusieurs candidats ? Glisse plutôt le dossier sur le .cmd : ton dossier
  bbport (celui qui contient Bloodborne.exe), ou le dossier du jeu lancé par shadPS4 (celui qui contient eboot.bin).
  Pour le retenir, copie local.settings.example.json en local.settings.json et renseigne-le.

DÉSINSTALLER
  Pareil avec uninstall-bbport.cmd ou uninstall-shadps4.cmd. Seuls les fichiers posés par l'outil sont retirés.

CHOISIR LES OBJETS
  Modifie config\auto-refill-items.json, puis relance l'installation.
  config\README.txt liste toutes les valeurs possibles : le format, et tous les objets acceptés (défaut marqué
  « yes »). Sans le fichier, l'outil prend ces valeurs par défaut. list.cmd lit la même liste dans ton propre jeu.

À SAVOIR
  - Windows peut signaler un éditeur inconnu : l'exécutable n'est pas signé. Il est compilé depuis le code public par
    GitHub Actions et ne se connecte jamais à internet.
  - Les fichiers générés (*.dcx) contiennent des données de FromSoftware : ne les partage pas.

Documentation complète, dépannage et code source : page GitHub ci-dessus.
