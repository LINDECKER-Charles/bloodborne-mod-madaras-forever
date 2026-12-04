# Fonctionnement de Madaras forever

[English](TECHNICAL.md) · **Français**

Tout ce qui suit a été lu dans les fichiers de Bloodborne 1.09 (CUSA03173), sauf mention contraire : **[vu par le
joueur]** pour ce que le joueur a vu en jeu, **[déduit]** pour ce qui découle de la façon dont un événement est écrit,
**[pas encore vu en jeu]** pour ce qui reste à vérifier. Les numéros d'événements et de drapeaux sont ceux du jeu.

## Le verrou

Le cadet des jumeaux Madaras est proposé comme invocation PNJ dans trois cartes. Dans chacune, l'événement 0 de la
carte lance deux événements :

| Carte | Événement de marque (slot) | Événement d'invocation (slot) | Drapeau de marque | Effet de marque | Pris par |
|---|---|---|---|---|---|
| Bois interdits, `m27_00_00_00` | 12704401 (0) | 12704410 (1) | 12704441 | 2703911 | — (6001, toujours éteint) |
| Byrgenwerth, `m32_00_00_00` | 13204401 (0) | 13204410 (1) | 13204441 | 3203911 | Mensis Scholar Damian (13204420) |
| Cauchemar du chasseur, `m34_00_00_00` | 13404404 (0) | 13404410 (4) | 13404444 | 3403914 | Henriett (13404421) |

- L'**événement d'invocation** fait venir Madaras quand le joueur sonne la Cloche de chasseur du temps jadis à
  l'endroit, tant que le **drapeau de marque** est allumé. Il ne vérifie rien d'autre sur la Ligue.
- L'**événement de marque** lève le drapeau de marque et affiche la marque (un effet de carte) tant que tout ceci est
  vrai : la Cloche de chasseur du temps jadis (objet 4312) possédée, Madaras ni invoqué ni congédié, le boss de la zone
  en vie, moins de 2 clients de type 0, la rune Impurity portée (effet spécial 6142 sur le joueur), l'emplacement non
  pris par une autre invocation, **et drapeau 6813 éteint**. Dès que l'une de ces conditions cesse, il baisse le
  drapeau et retire la marque.
- Le **drapeau 6813** s'allume dans l'événement 12700902 des Bois interdits : le joueur prend le Heaume de fer du
  Maître (lot d'objets 43100) là où se tenait Valtr, une fois sa quête terminée (état 1791 de Valtr). Le joueur devient
  ainsi le maître de la Ligue : l'événement commun 6815 lui donne alors l'effet spécial 6150 tant que la rune est
  portée, et le Cauchemar du chasseur propose Valtr, Beast Eater (13404403, 13404406), qui exigent 6813 **allumé**.
- Aucun événement et aucun script de dialogue n'éteint 6813 : hors 12700902, seuls les lecteurs ci-dessus s'y
  réfèrent (l'analyse des scripts de dialogue trouve les drapeaux d'état de Valtr dans son propre script, et aucun
  test de 6813 nulle part). NG+ le conserve **[vu par le joueur]** : une fois la quête terminée, la marque de Madaras
  n'apparaît plus jamais, à aucun cycle.
- L'effet spécial 6150 reste hors de l'invocation : hors événement commun 6815, seules les lignes NPC de Valtr
  (NpcParam 6501-6505) le portent. Les lignes de Madaras (6540-6542, 6545) et les événements d'invocation n'y font
  pas référence.

## Ce que le mod ajoute

Un événement par carte (12709990, 13209990, 13409990), lancé à la fin de l'événement 0 de la carte. Il **pilote la
marque du jeu** (le drapeau de marque et l'effet de marque), de sorte que l'événement d'invocation du jeu fait venir
Madaras sans changement :

1. attendre 10 images ;
2. attendre que les conditions du jeu soient vraies, **sauf** que 6813 doit être **allumé** (là où le jeu le veut
   éteint), et que Madaras doit être en vie (drapeau 12700909 éteint) ;
3. lever le drapeau de marque, afficher la marque ;
4. attendre que ces conditions, plus le drapeau de marque encore allumé, cessent d'être vraies (en état multijoueur 0,
   comme le jeu) ;
5. baisser le drapeau de marque, retirer la marque, recommencer. Il recommence aussi quand le joueur se repose, comme
   celui du jeu.

Ses instructions sont écrites par `MarkEvent` ; chaque agencement est copié d'une instruction du jeu (`EventCodeTests`).

### Deux événements de marque sur une même marque

- Tant que 6813 est éteint, l'événement du mod attend à l'étape 2 et n'écrit rien : l'événement de marque du jeu
  possède seul la marque.
- Quand 6813 est allumé, l'événement de marque du jeu attend indéfiniment ses propres conditions (6813 éteint). Il ne
  fait qu'une chose, à son démarrage (chargement de la carte ou repos) : baisser le drapeau de marque et retirer la
  marque, une fois, quelques images au plus. L'événement du mod attend 10 images avant d'afficher la marque, et si le
  drapeau de marque est tout de même baissé sous lui, l'étape 4 le voit, et l'événement recommence et affiche de
  nouveau la marque. Les deux ne se disputent jamais : l'événement du jeu devient inactif pour de bon.
- Le mod n'écrit rien d'autre : aucun drapeau propre, aucune modification d'un événement du jeu (bbmod l'interdit).

### « Tant que Madaras est en vie »

Une fois le Heaume de fer du Maître pris (12700902) ou Valtr mort (son état 1790), un Madaras hostile (entité 2700930,
NpcParam 6545) rôde dans les Bois interdits (événement 12700910). L'événement 12700909 attribue le Sifflet de Madaras
(lot d'objets 43840) à sa mort. Il commence par sauter par-dessus son corps une fois qu'il est terminé, et ne
redémarre pas : son propre drapeau reste allumé à partir de sa mort **[déduit]**. Le mod lit ce drapeau (12700909)
dans les trois cartes ; le jeu lui-même lit des drapeaux d'autres cartes (par exemple le 12704400 de m27 lit le
12410803 de m24_01).

## Sécurité

- `GameCheck` refuse de construire si le jeu diffère de ce que le mod reproduit : les lignes de l'événement 0 qui
  lancent les événements de marque et d'invocation avec les arguments ci-dessus, l'événement de marque du jeu (une
  fois ses paramètres recopiés de ces arguments) ligne pour ligne, et l'événement 12700909 (exécuté une fois, mort de
  2700930, lot 43840). Une autre version du jeu, ou un mod qui a changé ces événements, obtient une erreur et rien
  n'est écrit.
- Le paquet n'ajoute que des événements, par le fusionneur bbmod : les événements du jeu restent identiques octet pour
  octet, l'événement 0 gagne une ligne (testé sur les fichiers fusionnés).
- La désinstallation retire les événements. Une sauvegarde faite alors que la marque était affichée garde le drapeau
  de marque allumé : l'événement de marque du jeu le baisse à son démarrage, comme pour toute sauvegarde.

## Limites

- Tant que 6813 est éteint, les règles propres du jeu s'appliquent sans changement. Par exemple, le jeu ne vérifie pas
  que Madaras est en vie : le mod ne peut pas le changer (bbmod ajoute des événements, il ne modifie jamais ceux du
  jeu).
- Dans le cycle où la quête se termine, le Madaras hostile des Bois interdits et celui qui peut être invoqué peuvent
  coexister, tant que l'hostile vit.
- Que NG+ efface ou non 12700909 relève du jeu : le mod le suit. **[pas encore vu en jeu]**
- Seamless co-op : les fichiers d'événements de `<game>-mods` l'emportent sur la fusion, comme pour tout mod bbmod.

## Vérifié en jeu **[vu par le joueur]**

Confirmé en jeu sous bbport et sous shadPS4, avec le mod construit depuis la version 1.09 :

1. Quête terminée (6813 allumé), rune Impurity portée, Cloche de chasseur du temps jadis possédée, Ombres de Yharnam
   en vie : la marque s'affiche dans les Bois interdits, et sonner la cloche invoque Madaras.
2. Rune retirée : la marque disparaît ; portée de nouveau : elle revient. Repos à une lanterne : elle revient après un
   instant.
3. Idem à Byrgenwerth (boss en vie, Damian non invoqué) et dans le Cauchemar du chasseur (boss en vie, Henriett non
   invoquée).
4. Tuer le Madaras hostile dans les Bois interdits : la marque ne s'affiche plus nulle part.

## Ligne de commande

Fermer le jeu d'abord. Pour bbport, `install` et `uninstall` refusent de s'exécuter tant qu'un programme lancé depuis
son dossier tourne.

```sh
bb-madaras-forever install bbport|shadps4      # construit le paquet depuis votre jeu et le fusionne dans zz-bbmod
bb-madaras-forever status bbport|shadps4       # ce que contient la fusion bbmod, et si elle est à jour
bb-madaras-forever uninstall bbport|shadps4    # retire le paquet et fusionne de nouveau les autres mods bbmod
bb-madaras-forever build --game <dump> --out <folder>   # écrit <folder>\madaras-forever sans l'installer
```

Options, pour `bbport` : `--bbport <folder>` (contient `Bloodborne.exe`), `--game <dump>` (contient `dvdroot_ps4`),
`--mods <folder>`. Pour `shadps4` : `--game <folder>`, le dossier du jeu que shadPS4 exécute (contient `eboot.bin`).
`bb-madaras-forever --help` liste tout.

Les dossiers viennent de la ligne de commande, puis de `local.settings.json` (à côté de l'exécutable, sinon dans le
dossier de travail ; voir `local.settings.example.json`), puis de la détection :

- **bbport** : son dossier est le plus proche au-dessus du jeu de son lanceur (`%APPDATA%\bbport-launcher\settings.json`,
  dont seuls `game_dir` et `mods_dir` sont lus), sinon au-dessus de l'outil. Son dossier de mods est le `mods_dir` du
  lanceur, sinon `<bbport>\mods`.
- **shadPS4** : pas de détection. Nommer le dossier du jeu avec `--game`, ou `shadps4GameDir` dans
  `local.settings.json`. Il n'est jamais déduit de `gameDir` : bbport charge aussi `<game>-mods`.

## Développement

Nécessite le SDK .NET 10 ou plus récent, et le sous-module des formats : cloner avec `--recurse-submodules` (ou
`git submodule update --init`).

```sh
dotnet build BloodborneMadarasForever.slnx   # les warnings sont des erreurs
dotnet test BloodborneMadarasForever.slnx    # les tests sur les fichiers du jeu sont ignorés sans dump (BB_GAME_DIR ou local.settings.json)
dotnet run --project src/MadarasForever -- status bbport
```

| Dossier | Contenu |
|---|---|
| `lib/bloodborne-formats` | Sous-module ([bloodborne-formats](https://github.com/LINDECKER-Charles/bloodborne-formats)) : les formats du jeu (`Bloodborne.Formats`) et le standard bbmod (`Bloodborne.Modding`). |
| `src/MadarasForever/Events` | L'événement de marque, la vérification du jeu et les identifiants dont il dépend. |
| `src/MadarasForever/Packaging` | Le paquet bbmod (`madaras-forever`). |
| `src/MadarasForever/Deployment` | Détection de bbport, de son jeu et de son dossier de mods. |
| `release/` | Packaging de release (`package.ps1`), les fichiers livrés à côté de l'exécutable, le fichier prêt à l'emploi (`ready.ps1`, `ready/`) et le publieur Nexus Mods (`nexus/`, Python). |

`release/package.ps1` construit l'archive Windows autonome dans `artifacts/` ; la CI la construit à chaque push et pull
request, et la publie en release GitHub quand la version change sur `main`. Le fichier prêt à l'emploi a besoin du
jeu : le mainteneur le construit depuis cette release (`release/ready.ps1`) et l'ajoute à la release, d'où il part sur
Nexus Mods. Voir [CONTRIBUTING.md](../CONTRIBUTING.md#releases) et [docs/nexus/README.md](nexus/README.md).

## Mentions légales

Projet de fans non officiel, non affilié à FromSoftware ni à Sony Interactive Entertainment, et non approuvé par eux.
Bloodborne est une marque de Sony Interactive Entertainment. Ce dépôt ne contient **aucun fichier du jeu** : l'outil
construit le mod sur votre machine à partir de votre propre copie du jeu. Les fichiers qu'il génère (le paquet
`madaras-forever`, la fusion `zz-bbmod`) et le fichier prêt à l'emploi (trois fichiers d'événements de la 1.09, avec
les événements du mod ajoutés) contiennent des données de FromSoftware : ne pas les redistribuer ; partager plutôt la
page du mod.

Code sous [licence MIT](../LICENSE). Le logo de Bloodborne Legendary Run appartient à son projet et n'est pas couvert
par la licence MIT (voir [docs/images/CREDITS.md](images/CREDITS.md)).
