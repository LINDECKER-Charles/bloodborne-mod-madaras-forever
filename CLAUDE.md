# Bloodborne — Madaras forever

Mod Bloodborne (PS4 1.09, bbport en ligne et shadPS4) : une fois la quête de Valtr finie (drapeau 6813, « maître de
la Ligue », jamais remis à zéro, même en NG+), le jeu n'offre plus jamais l'invocation de Madaras. Le mod la rend :
rune de la Ligue portée et tant que Madaras est en vie, sa marque apparaît aux trois endroits où le jeu l'offre
(Bois interdits m27, Byrgenwerth m32, Cauchemar du chasseur m34). Livré au standard bbmod (paquet `madaras-forever`
fusionné dans `zz-bbmod`), généré par un outil C# depuis les fichiers que le jeu charge. Voir `README.md`.

- Fonctionnement et preuves : `docs/TECHNICAL.md` (et sa traduction `docs/TECHNICAL.fr.md`, à tenir à jour ensemble,
  comme `README.md` et `README.fr.md`). Journal, dans le dépôt voisin :
  `..\bloodborne-mod-auto-from-storage\kb\journal\2026-12-04-madaras-forever.md`.
- Formats et standard bbmod (`Bloodborne.Formats`, `Bloodborne.Modding`, `docs/bbmod/`) : sous-module
  `lib/bloodborne-formats`. Toute évolution s'y fait (worktree dans le dossier voisin
  `..\bloodborne-formats-worktrees`), jamais dans une copie ; ne pas pousser le sous-module sans accord.
- Identifiants réservés au registre bbmod (`src/MadarasForever/ModIds.cs`) : événements `12709990-12709999` (m27),
  `13209990-13209999` (m32), `13409990-13409999` (m34). Aucun drapeau propre : l'événement n'écrit que le drapeau et
  l'effet de la marque du jeu (`MarkFlag`, `MarkSfx` de `SummonSpot`), jamais autre chose (test `MarkEventTests`).
- Invariant : l'événement du mod ne fait rien tant que 6813 est éteint (l'événement de marque du jeu gère alors la
  marque). Ne jamais lui faire écrire avant d'avoir attendu le groupe `Show`, qui exige 6813 allumé.
- `GameCheck` refuse d'écrire si le jeu diffère de ce que le mod reproduit (appels de l'événement 0, événement de
  marque du jeu une fois paramétré, événement 12700909 de la mort de Madaras). Le mettre à jour avec le mod.
- Base de connaissance partagée (locale, gitignorée) : `..\bloodborne-mod-auto-from-storage\kb\`. Y consigner
  chaque fait nouveau ([vérifié] / [hypothèse]).
- Ne jamais versionner de fichier du jeu, d'extrait binaire du jeu ni de sortie générée. Lecture seule sur le dump et
  sur bbport, hors de la fusion `zz-bbmod` que l'outil écrit par la bibliothèque.
- Instructions d'événement : recopier l'encodage d'une instruction du jeu et le citer (`Events/EventCode.cs`, test
  `EventCodeTests`).
- Après modification : `dotnet build BloodborneMadarasForever.slnx` (warnings = erreurs) et
  `dotnet test BloodborneMadarasForever.slnx` (avec `BB_GAME_DIR` ou `gameDir` de `local.settings.json` vers le jeu,
  sinon les tests du jeu sont ignorés). Archive : `.\release\package.ps1` (dans `artifacts/`).
- Publieur Nexus (`release/nexus`) : `python -m unittest discover --start-directory release/tests --top-level-directory .`
  et `python -m release.nexus check --version <version>`.
- Release : une `<Version>` nouvelle arrivée sur `main` est publiée par la CI (tag `v*` immuable). Le fichier Nexus
  prêt à l'emploi (les trois EMEVD fusionnés pour la 1.09) : `.\release\ready.ps1 -Version <version> -Game <dump>
  -Upload` sur le poste, une fois la release publiée ; jamais en CI, jamais sur le dump ni son `-mods`. Voir
  `docs/nexus/README.md`.

## commit

Carte `chemin → scope` (Conventional Commits en français). Les tests prennent le scope du code testé.

| Chemin | Scope |
|---|---|
| `src/MadarasForever/Events/**`, `src/MadarasForever/ModIds.cs` | `events` |
| `src/MadarasForever/Packaging/**` | `package` |
| `src/MadarasForever/Deployment/**` | `deploy` |
| `src/MadarasForever/` (autres fichiers) | `cli` |
| `release/**` | `release` |
| `README*.md`, `CHANGELOG.md`, `CONTRIBUTING.md`, `SECURITY.md`, `CLAUDE.md`, `docs/**` | `docs` |
| `.github/workflows/**`, `.github/dependabot.yml` | `ci` (sans scope) |
| `lib/bloodborne-formats` (sous-module) | `build(deps)` |
| `*.slnx`, `Directory.*.props`, `global.json`, `nuget.config`, `.gitignore`, `.gitattributes`, `.gitmodules`, `local.settings.example.json`, `LICENSE`, `.github/ISSUE_TEMPLATE/**` | `build` / `chore` (sans scope) |
