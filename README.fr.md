<p align="center">
  <a href="https://bloodborne-legendary-run.com"><img src="docs/images/blr-logo.png" alt="Bloodborne Legendary Run" width="128"></a>
</p>

<h1 align="center">Madaras forever</h1>

<p align="center">
  <i>Un mod Bloodborne pour <b>bbport</b> et <b>shadPS4</b> — par <a href="https://bloodborne-legendary-run.com">Bloodborne Legendary Run</a></i>
</p>

<p align="center"><a href="README.md">English</a> · <b>Français</b></p>

<p align="center">
  <a href="https://github.com/LINDECKER-Charles/bloodborne-mod-madaras-forever/actions/workflows/ci.yml"><img src="https://github.com/LINDECKER-Charles/bloodborne-mod-madaras-forever/actions/workflows/ci.yml/badge.svg" alt="CI"></a>
  <a href="https://github.com/LINDECKER-Charles/bloodborne-mod-madaras-forever/releases/latest"><img src="https://img.shields.io/github/v/release/LINDECKER-Charles/bloodborne-mod-madaras-forever?label=version&color=8a0303&labelColor=131718" alt="Dernière version"></a>
  <img src="https://img.shields.io/badge/Bloodborne-PS4%201.09-8a0303?labelColor=131718" alt="Bloodborne PS4 1.09">
  <img src="https://img.shields.io/badge/tourne%20sur-bbport%20%C2%B7%20shadPS4-9c7c4a?labelColor=131718" alt="Tourne sur bbport et shadPS4">
  <a href="LICENSE"><img src="https://img.shields.io/badge/licence-MIT-dbd9d5?labelColor=131718" alt="Licence : MIT"></a>
</p>

<p align="center"><img src="docs/images/banner.png" alt="Madaras forever — le cadet des jumeaux Madaras reste invocable une fois la quête de Valtr terminée" width="100%"></p>

<p align="center">
  Le cadet des jumeaux Madaras reste invocable une fois la quête de Valtr terminée.<br>
  <b>Devenir maître de la Ligue ne vous coûte plus votre invocation.</b>
</p>

<p align="center"><img src="docs/images/how-it-works.png" alt="Dans le jeu, finir la quête de Valtr et prendre le Heaume de fer du Maître fait disparaître pour de bon la marque d'invocation de Madaras ; avec le mod, portez la rune Impurity, sa marque revient dans les Bois interdits, à Byrgenwerth et dans le Cauchemar du chasseur, sonnez la Cloche de chasseur du temps jadis et il vient" width="100%"></p>

Dans le jeu, prendre le Heaume de fer du Maître à la fin de la quête de Valtr fait de vous le maître de la Ligue, et
le jeu n'affiche alors plus jamais la marque d'invocation de Madaras, dans aucune NG+ : la partie est condamnée. Avec
le mod, tant que vous portez la rune Impurity et que Madaras est en vie, sa marque réapparaît dans les **Bois
interdits**, à **Byrgenwerth** et dans le **Cauchemar du chasseur**, aux autres conditions du jeu (Cloche de chasseur
du temps jadis, boss de la zone en vie, place pour une invocation). Sonnez la cloche sur place et il vient, comme
avant la fin de la quête. Confirmé en jeu sous bbport et sous shadPS4.

Il ne fait qu'ajouter des événements aux fichiers d'événements du jeu : il reste actif en ligne sous bbport. Il est
livré par l'outil en paquet [bbmod](https://github.com/LINDECKER-Charles/bloodborne-formats/blob/main/docs/bbmod/STANDARD.md) :
fusionné avec vos autres mods bbmod dans `zz-bbmod`, par-dessus les fichiers que le jeu charge, au lieu de les
remplacer.

## Installer

<p align="center"><img src="docs/images/install.png" alt="Deux façons d'installer : prêt à l'emploi depuis GitHub ou Nexus Mods, ou avec l'outil depuis GitHub" width="100%"></p>

Il faut **bbport** ou **shadPS4** et Bloodborne PS4 (CUSA03173, version 1.09). Choisissez **une seule cible par
jeu** : bbport charge aussi le dossier `<jeu>-mods` de shadPS4. Deux façons :

### 1. Prêt à l'emploi, depuis GitHub ou Nexus Mods

Le mod déjà construit pour la 1.09 : `bb-madaras-forever-<version>-ready-1.09.zip` de la
[dernière release](https://github.com/LINDECKER-Charles/bloodborne-mod-madaras-forever/releases/latest), ou le même
fichier sur [Nexus Mods](https://www.nexusmods.com/bloodborne/mods/861). C'est une simple archive, sans exécutable :
les trois fichiers d'événements du jeu des Bois interdits, de Byrgenwerth et du Cauchemar du chasseur, avec les
événements du mod ajoutés.

- **bbport** : extrayez-la dans le dossier `mods` de bbport pour obtenir `mods\MadarasForever\dvdroot_ps4`, puis
  relancez le jeu : bbport active seul le nouveau dossier.
- **shadPS4** : copiez `MadarasForever\dvdroot_ps4` dans `<jeu>-mods` pour obtenir `<jeu>-mods\dvdroot_ps4`, le dossier
  voisin du dossier du jeu (pour `D:\Jeux\CUSA03173` : `D:\Jeux\CUSA03173-mods`), puis relancez le jeu.

Il remplace des fichiers d'événements entiers : un autre mod qui remplace les mêmes (un mod des événements de ces trois
zones) prend le dessus sur lui, ou l'inverse. Avec de tels mods, prenez l'outil.

### 2. Avec l'outil, depuis GitHub

L'outil construit le mod depuis **votre propre dump** et le fusionne avec vos autres mods
[bbmod](https://github.com/LINDECKER-Charles/bloodborne-formats/blob/main/docs/bbmod/STANDARD.md) dans `zz-bbmod`,
par-dessus les fichiers que le jeu charge. Windows seulement.

1. **Extrayez** `bb-madaras-forever-<version>-win-x64.zip` de la
   [dernière release](https://github.com/LINDECKER-Charles/bloodborne-mod-madaras-forever/releases/latest) où vous
   voulez — **pas** dans le dossier `mods` de bbport.
2. **Fermez le jeu**, puis **double-cliquez** le script de votre cible ; il affiche les dossiers retenus.
   - **bbport** : `install-bbport.cmd`. Il trouve bbport au-dessus du jeu que lance son launcher ; sinon, glissez
     votre dossier bbport (celui qui contient `Bloodborne.exe`) sur le script.
   - **shadPS4** : glissez le dossier du jeu lancé par shadPS4 (celui qui contient `eboot.bin`) sur
     `install-shadps4.cmd`.
3. **Lancez le jeu.** Sous bbport, gardez `zz-bbmod` en dernier dans « Mods & patches ».

L'outil refuse de s'installer par-dessus le fichier prêt à l'emploi (ses événements y sont déjà) : retirez d'abord
celui-ci. Toutes les options : [ligne de commande](docs/TECHNICAL.fr.md#ligne-de-commande).

> Windows peut signaler un éditeur inconnu : l'exécutable n'est pas signé. Il est compilé depuis ce dépôt par GitHub
> Actions et ne se connecte jamais à internet. Autres systèmes :
> [compiler depuis les sources](docs/TECHNICAL.fr.md#développement). Pour vérifier le téléchargement :
> [vérifier une release](SECURITY.md#verify-a-release).

## Désinstaller

- **Prêt à l'emploi** : supprimez `mods\MadarasForever` (bbport), ou les trois fichiers copiés dans
  `<jeu>-mods\dvdroot_ps4\event` (shadPS4), puis relancez le jeu.
- **Avec l'outil** : fermez le jeu, puis double-cliquez `uninstall-bbport.cmd` ou `uninstall-shadps4.cmd` (ou lancez
  `bb-madaras-forever uninstall bbport|shadps4`) : les événements du mod sont retirés et vos autres mods bbmod
  refusionnés. `status-bbport.cmd` / `status-shadps4.cmd` montrent ce que contient la fusion.

Votre partie ne garde rien du mod : les règles du jeu s'appliquent de nouveau.

## À savoir

<table>
  <tr>
    <td width="50%" valign="top"><b>Fichiers du jeu</b><br>Aucun dans ce dépôt : l'outil construit le mod depuis votre
    propre dump, et refuse d'écrire quoi que ce soit si votre jeu diffère de ce qu'il attend. Le fichier prêt à
    l'emploi est construit de la même façon, depuis la 1.09.</td>
    <td width="50%" valign="top"><b>En ligne</b><br>Seuls des fichiers d'événements locaux changent, rien n'est envoyé
    au serveur. Aucun patch de l'exécutable.</td>
  </tr>
  <tr>
    <td valign="top"><b>Autres mods</b><br>Avec l'outil, les mods bbmod sont fusionnés ensemble dans <code>zz-bbmod</code>. Un mod
    qui remplace les mêmes fichiers d'événements hors bbmod peut prendre le dessus : gardez <code>zz-bbmod</code> en
    dernier.</td>
    <td valign="top"><b>Votre partie</b><br>Aucun drapeau propre : le mod ne fait qu'afficher la marque du jeu.
    Désinstallé, les règles du jeu s'appliquent de nouveau.</td>
  </tr>
</table>

## Fiche technique

Fonctionnement, garde-fous et limites, vérifications faites en jeu, ligne de commande et développement :
**[docs/TECHNICAL.fr.md](docs/TECHNICAL.fr.md)**.

---

<sub>Projet de fan non officiel, sans lien avec FromSoftware ni Sony Interactive Entertainment. Bloodborne est une
marque de Sony Interactive Entertainment. Code sous [licence MIT](LICENSE). Les illustrations
montrent des images du jeu © FromSoftware / Sony Interactive Entertainment, via bloodborne-wiki.com, et le logo
Bloodborne Legendary Run appartient à son projet : ni les unes ni l'autre ne relèvent de la licence MIT
([crédits](docs/images/CREDITS.md)).</sub>
