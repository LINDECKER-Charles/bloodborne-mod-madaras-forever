Bloodborne - Madaras forever
https://github.com/LINDECKER-Charles/bloodborne-mod-madaras-forever

=== ENGLISH ===

Once Valtr's quest is over, the game never offers the Younger Madaras Twin's summon again. With this mod, as long as
you wear the Impurity rune and Madaras is alive, his summon mark shows again in the Forbidden Woods, at Byrgenwerth
and in the Hunter's Nightmare, on the game's other conditions (Old Hunter Bell, the area's boss alive). Confirmed in
game on bbport and shadPS4.

This archive holds a tool, not game files. It builds the mod on your machine from YOUR OWN copy of Bloodborne
(PS4 CUSA03173, patch 1.09), for bbport or shadPS4. The mod is a bbmod package: the tool merges it with your other
bbmod mods into the zz-bbmod folder.

INSTALL
  If you installed the ready-to-use file (mods\MadarasForever, or its files in <game>-mods), remove it first: the
  tool refuses to install over it.
  Close the game. Double-click install-bbport.cmd (bbport) or install-shadps4.cmd (shadPS4), then start the game.
  bbport: the tool finds bbport above the game its launcher plays and shows the folders it uses. Not found? Drop your
  bbport folder (the one holding Bloodborne.exe) onto the .cmd file. Keep zz-bbmod last in "Mods & patches".
  shadPS4: drop the game folder shadPS4 runs (the one holding eboot.bin) onto the .cmd file.
  To keep a folder, copy local.settings.example.json to local.settings.json and fill it in.

UNINSTALL
  Same with uninstall-bbport.cmd or uninstall-shadps4.cmd. Your other bbmod mods are merged again.

CHECK
  status-bbport.cmd or status-shadps4.cmd: what the bbmod merge holds, and whether it is current. Changes nothing.

NOTES
  - The console messages are in French. "Erreur" lines explain what is missing (usually a folder).
  - Windows may warn that the publisher is unknown: the executable is not code-signed. It is built from the public
    source by GitHub Actions, and never connects to the internet.
  - The files the tool generates contain FromSoftware data: do not share them.

Documentation, in-game checks and source code: see the GitHub page above.

=== FRANÇAIS ===

Une fois la quête de Valtr finie, le jeu ne propose plus jamais l'invocation du cadet des jumeaux Madaras. Avec ce
mod, tant que tu portes la rune Impurity et que Madaras est en vie, sa marque d'invocation réapparaît dans les Bois
interdits, à Byrgenwerth et dans le Cauchemar du chasseur, aux autres conditions du jeu (Cloche de chasseur du temps
jadis, boss de la zone en vie). Confirmé en jeu sous bbport et sous shadPS4.

Cette archive contient un outil, pas de fichier du jeu. Il construit le mod sur ta machine depuis TA PROPRE copie de
Bloodborne (PS4 CUSA03173, version 1.09), pour bbport ou shadPS4. Le mod est un paquet bbmod : l'outil le fusionne
avec tes autres mods bbmod dans le dossier zz-bbmod.

INSTALLER
  Si tu as installé le fichier prêt à l'emploi (mods\MadarasForever, ou ses fichiers dans <jeu>-mods), retire-le
  d'abord : l'outil refuse de s'installer par-dessus.
  Ferme le jeu. Double-clique install-bbport.cmd (bbport) ou install-shadps4.cmd (shadPS4), puis lance le jeu.
  bbport : l'outil trouve bbport au-dessus du jeu que lance son launcher et affiche les dossiers retenus.
  Introuvable ? Glisse ton dossier bbport (celui qui contient Bloodborne.exe) sur le .cmd. Garde zz-bbmod en dernier
  dans « Mods & patches ».
  shadPS4 : glisse le dossier du jeu lancé par shadPS4 (celui qui contient eboot.bin) sur le .cmd.
  Pour retenir un dossier, copie local.settings.example.json en local.settings.json et renseigne-le.

DÉSINSTALLER
  Pareil avec uninstall-bbport.cmd ou uninstall-shadps4.cmd. Tes autres mods bbmod sont refusionnés.

VÉRIFIER
  status-bbport.cmd ou status-shadps4.cmd : ce que contient la fusion bbmod, et si elle est à jour. Ne modifie rien.

À SAVOIR
  - Windows peut signaler un éditeur inconnu : l'exécutable n'est pas signé. Il est compilé depuis le code public par
    GitHub Actions et ne se connecte jamais à internet.
  - Les fichiers générés contiennent des données de FromSoftware : ne les partage pas.

Documentation, vérifications en jeu et code source : page GitHub ci-dessus.
