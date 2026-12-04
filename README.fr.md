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
  <img src="https://img.shields.io/badge/%C3%A9tat-en%20d%C3%A9veloppement-8a0303?labelColor=131718" alt="État : en développement">
  <img src="https://img.shields.io/badge/Bloodborne-PS4%201.09-8a0303?labelColor=131718" alt="Bloodborne PS4 1.09">
  <img src="https://img.shields.io/badge/tourne%20sur-bbport%20%C2%B7%20shadPS4-9c7c4a?labelColor=131718" alt="Tourne sur bbport et shadPS4">
  <a href="LICENSE"><img src="https://img.shields.io/badge/licence-MIT-dbd9d5?labelColor=131718" alt="Licence : MIT"></a>
</p>

> [!WARNING]
> **En développement, pas stable.** Le mod est construit et testé sur les fichiers du jeu, mais **pas encore joué** :
> personne ne l'a encore vu fonctionner en jeu. Il n'a pas encore de release. Essayez-le seulement sur une partie
> sauvegardée, et [signalez ce que vous observez](https://github.com/LINDECKER-Charles/bloodborne-mod-madaras-forever/issues/new?template=bug_report.yml),
> que ça marche ou non.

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
avant la fin de la quête.

Il ne fait qu'ajouter des événements aux fichiers d'événements du jeu : il reste actif en ligne sous bbport. Il est
livré en paquet [bbmod](https://github.com/LINDECKER-Charles/bloodborne-formats/blob/main/docs/bbmod/STANDARD.md) :
fusionné avec vos autres mods bbmod dans `zz-bbmod`, par-dessus les fichiers que le jeu charge, au lieu de les
remplacer.

## Installer

<p align="center"><img src="docs/images/install.png" alt="Installation : récupérer la version de développement ou compiler depuis les sources, double-cliquer install-bbport.cmd ou glisser le dossier du jeu shadPS4 sur install-shadps4.cmd, garder zz-bbmod en dernier, puis lancer le jeu" width="100%"></p>

Pas de release tant que le mod est en développement. Deux façons de l'essayer :

- **Version de développement** — ouvrez la dernière exécution verte du
  [workflow CI](https://github.com/LINDECKER-Charles/bloodborne-mod-madaras-forever/actions/workflows/ci.yml?query=branch%3Amain)
  (connecté à GitHub), téléchargez son artefact `bb-madaras-forever-win-x64` et extrayez le zip qu'il contient où vous
  voulez — **pas** dans le dossier `mods` de bbport. Fermez le jeu, puis double-cliquez `install-bbport.cmd` (bbport)
  ou glissez le dossier du jeu lancé par shadPS4 (celui qui contient `eboot.bin`) sur `install-shadps4.cmd`.
- **Depuis les sources** — avec le SDK .NET 10 :

  ```sh
  git clone --recurse-submodules https://github.com/LINDECKER-Charles/bloodborne-mod-madaras-forever.git
  cd bloodborne-mod-madaras-forever
  dotnet run --project src/MadarasForever -c Release -- install bbport
  ```

L'outil a besoin de **votre propre dump** de Bloodborne (CUSA03173, version 1.09) et de Windows. Il trouve bbport
au-dessus du jeu que lance son launcher et affiche les dossiers retenus ; sinon, glissez votre dossier bbport (celui
qui contient `Bloodborne.exe`) sur le script, ou voyez la [ligne de commande](docs/TECHNICAL.fr.md#ligne-de-commande).
Gardez `zz-bbmod` en dernier dans « Mods & patches » de bbport, puis lancez le jeu.

> Windows peut signaler un éditeur inconnu : l'exécutable n'est pas signé. Il est compilé depuis ce dépôt par GitHub
> Actions et ne se connecte jamais à internet.

## Désinstaller

Fermez le jeu, puis double-cliquez `uninstall-bbport.cmd` ou `uninstall-shadps4.cmd` (ou lancez
`bb-madaras-forever uninstall bbport|shadps4`) : les événements du mod sont retirés et vos autres mods bbmod
refusionnés. `status-bbport.cmd` / `status-shadps4.cmd` montrent ce que contient la fusion.

## À savoir

<table>
  <tr>
    <td width="50%" valign="top"><b>Fichiers du jeu</b><br>Aucun dans ce dépôt : l'outil construit le mod depuis votre
    propre dump, et refuse d'écrire quoi que ce soit si votre jeu diffère de ce qu'il attend.</td>
    <td width="50%" valign="top"><b>En ligne</b><br>Seuls des fichiers d'événements locaux changent, rien n'est envoyé
    au serveur. Aucun patch de l'exécutable.</td>
  </tr>
  <tr>
    <td valign="top"><b>Autres mods</b><br>Les mods bbmod sont fusionnés ensemble dans <code>zz-bbmod</code>. Un mod
    qui remplace les mêmes fichiers d'événements hors bbmod peut prendre le dessus : gardez <code>zz-bbmod</code> en
    dernier.</td>
    <td valign="top"><b>Votre partie</b><br>Aucun drapeau propre : le mod ne fait qu'afficher la marque du jeu.
    Désinstallé, les règles du jeu s'appliquent de nouveau.</td>
  </tr>
</table>

## Fiche technique

Fonctionnement, garde-fous et limites, vérifications en jeu encore ouvertes, ligne de commande et développement :
**[docs/TECHNICAL.fr.md](docs/TECHNICAL.fr.md)**.

---

<sub>Projet de fan non officiel, sans lien avec FromSoftware ni Sony Interactive Entertainment. Bloodborne est une
marque de Sony Interactive Entertainment. Code sous [licence MIT](LICENSE). Les illustrations
montrent des images du jeu © FromSoftware / Sony Interactive Entertainment, via bloodborne-wiki.com, et le logo
Bloodborne Legendary Run appartient à son projet : ni les unes ni l'autre ne relèvent de la licence MIT
([crédits](docs/images/CREDITS.md)).</sub>
