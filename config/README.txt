Bloodborne - Auto-refill from storage : configuration
=====================================================

=== ENGLISH ===

auto-refill-items.json, in this folder, chooses what the mod does. The tool reads it when it builds the mod:
after editing it, run the install again (the game never reads it). Without the file, the tool uses its
built-in default list, identical to the file shipped with it.

  {
    "items": [
      { "id": 1300, "name": "Fire Paper" },
      { "id": 1110 }
    ]
  }

"items"               The items refilled from storage. Replaces the default list.
                      "id"   : an ID from the table below; any other ID is refused.
                      "name" : optional, the English name; checked against your game to catch a wrong ID.
                      Default: the 19 items marked "yes" in the table.

They refill like Blood Vials: when you rest at a lamp, die, or travel to the Hunter's Dream.

Comments (//) and trailing commas are allowed. Broken JSON, an unknown key, an empty list or a duplicated ID
stop the install with an error: the defaults never silently replace a file you wrote.

=== FRANÇAIS ===

auto-refill-items.json, dans ce dossier, règle le mod. L'outil le lit quand il génère le mod : après une
modification, relance l'installation (le jeu ne le lit jamais). Sans ce fichier, l'outil prend ses valeurs
par défaut, identiques au fichier livré.

"items"               Les objets rechargés depuis le stockage. Remplace la liste par défaut.
                      "id"   : un ID du tableau ci-dessous ; tout autre ID est refusé.
                      "name" : facultatif, le nom anglais ; comparé à ton jeu pour attraper un ID erroné.
                      Défaut : les 19 objets marqués « yes » dans le tableau.

Ils se rechargent comme les Fioles de sang : au repos à une lanterne, à la mort et en voyageant vers le Rêve
du chasseur.

Les commentaires (//) et les virgules finales sont acceptés. Un JSON cassé, une clé inconnue, une liste vide
ou un ID en double arrêtent l'installation avec une erreur : les valeurs par défaut ne remplacent jamais en
silence un fichier que tu as écrit.

=== ITEMS / OBJETS ===

Every item the mod accepts: it goes to storage and is carried in more than one copy. Read from the game's
files; list.cmd (bb-auto-refill list) reads yours. Rows without a name, unused by the game, are left out.
Tous les objets acceptés : ils se rangent au stockage et se portent en plusieurs exemplaires. Lu dans les
fichiers du jeu ; list.cmd (bb-auto-refill list) lit les tiens. Les lignes sans nom, inutilisées par le jeu,
sont omises.

Default : yes  = default list / liste par défaut
          game = already refilled by the game / déjà rechargé par le jeu
Carry   : most carried / maximum porté
Storage : most in storage / maximum au stockage

    ID  Default  Carry  Storage  English                      Français
   704  -           99       99  Blood Dreg                   Lie sanguine
   900  game        20      600  Quicksilver Bullets          Balles de vif-argent
  1000  game        20      600  Blood Vial                   Fiole de sang
  1100  yes         10       99  Antidote                     Antidote
  1101  yes         10       99  Sedative                     Tranquillisant
  1110  yes         10       99  Beast Blood Pellet           Granulé de sang de monstre
  1120  yes         10       99  Blue Elixir                  Élixir bleu
  1200  yes         10       99  Molotov Cocktail             Cocktail Molotov
  1201  yes         10       99  Delayed Molotov              Molotov à déclenchement tardif
  1210  yes         20       99  Poison Knife                 Poignard empoisonné
  1220  yes         10       99  Oil Urn                      Jarre d'huile
  1230  yes         20       99  Pebble                       Galet
  1240  yes         20       99  Throwing Knife               Poignard à lancer
  1250  yes         10       99  Rope Molotov Cocktail        Cocktail Molotov avec corde
  1251  yes         10       99  Delayed Rope Molotov         Molotov à corde à déclenchement tardif
  1260  yes         10       99  Pungent Blood Cocktail       Mixture âcre à base de sang
  1270  yes         10       99  Numbing Mist                 Brume engourdissante
  1300  yes         10       99  Fire Paper                   Papier de feu
  1320  yes         10       99  Bolt Paper                   Papier de foudre
  1330  yes         10       99  Bone Marrow Ash              Cendre de moelle osseuse
  1400  -           99       99  Bold Hunter's Mark           Marque du Chasseur téméraire
  1410  -           99       99  Shining Coins                Pièces étincelantes
  1500  -           99       99  Madman's Knowledge           Savoir de dément
  1501  -           99       99  Great One's Wisdom           Sagesse du Grand
  1510  -           99       99  Coldblood Dew (1)            Rosée de nécrosang (1)
  1511  -           99       99  Coldblood Dew (2)            Rosée de nécrosang (2)
  1512  -           99       99  Coldblood Dew (3)            Rosée de nécrosang (3)
  1513  -           99       99  Thick Coldblood (4)          Nécrosang épais (4)
  1514  -           99       99  Thick Coldblood (5)          Nécrosang épais (5)
  1515  -           99       99  Thick Coldblood (6)          Nécrosang épais (6)
  1516  -           99       99  Frenzied Coldblood (7)       Nécrosang frénétique (7)
  1517  -           99       99  Frenzied Coldblood (8)       Nécrosang frénétique (8)
  1518  -           99       99  Frenzied Coldblood (9)       Nécrosang frénétique (9)
  1519  -           99       99  Kin Coldblood (10)           Nécrosang d'être cosmique (10)
  1590  -           99       99  Kin Coldblood (11)           Nécrosang d'être cosmique (11)
  1591  -           99       99  Kin Coldblood (12)           Nécrosang d'être cosmique (12)
  1592  -           99       99  Great One Coldblood          Nécrosang de Grand
  1593  -           99       99  Old Great One Coldblood      Nécrosang de Grand ancien
  1594  -           99       99  Revered Great One Coldblood  Nécrosang de Grand vénéré
  1700  -           99      600  Vermin                       Vermine
  2030  yes          3       99  Lead Elixir                  Élixir de plomb
  2090  yes          3       99  Shaman Bone Blade            Lame en os de chaman
  3000  -           99      600  Blood Stone Shard            Fragment de pierre de sang
  3010  -           99      600  Twin Blood Stone Shards      Fragments jumeaux de pierre de sang
  3020  -           99      600  Blood Stone Chunk            Morceau de pierre de sang
  3030  -           99      600  Blood Rock                   Rocher de sang
  7000  -           99      600  Ritual Blood (1)             Sang rituel (1)
  7001  -           99      600  Ritual Blood (2)             Sang rituel (2)
  7002  -           99      600  Ritual Blood (3)             Sang rituel (3)
  7003  -           99      600  Ritual Blood (4)             Sang rituel (4)
  7004  -           99      600  Ritual Blood (5)             Sang rituel (5)
  7012  -           99      600  Coldblood Flowerbud          Plant de fleurs de nécrosang
  7013  -           99      600  Coldblood Flower Bulb        Bulbe de fleur de nécrosang
  7014  -           99      600  Blooming Coldblood Flower    Fleur de nécrosang éclose
  7020  -           99      600  Tomb Mold (1)                Moisissure de la tombe (1)
  7021  -           99      600  Tomb Mold (2)                Moisissure de la tombe (2)
  7022  -           99      600  Tomb Mold (3)                Moisissure de la tombe (3)
  7023  -           99      600  Tomb Mold (4)                Moisissure de la tombe (4)
  7024  -           99      600  Tomb Mold (5)                Moisissure de la tombe (5)
  7050  -           99      600  Arcane Haze                  Brouillard ésotérique
  7100  -           99      600  Pearl Slug                   Limace ornée de perles
  7110  -           99      600  Red Jelly                    Gelée rouge
  7120  -           99      600  Sage's Wrist                 Poignet du sage
  7121  -           99      600  Sage's Hair                  Cheveux du sage
  7130  -           99      600  Inflicted Organ              Organe infecté
  7131  -           99      600  Yellow Backbone              Épine dorsale jaune
  7140  -           99      600  Bastard of Loran             Bâtard de Loran
  7150  -           99      600  Bloodshot Eyeball            Œil injecté de sang
  7200  -           99      600  Living String                Fil vivant
