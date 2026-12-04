# Changelog

All notable changes to this project. Format: [Keep a Changelog](https://keepachangelog.com/en/1.1.0/); versions follow
[Semantic Versioning](https://semver.org/).

## [1.0.0] - 2026-12-04

First public release.

### Added

- The Younger Madaras Twin stays summonable once Valtr's quest is over (the League's master, flag 6813): with the
  Impurity rune worn and as long as he is alive, his mark shows in the Forbidden Woods, at Byrgenwerth and in the
  Hunter's Nightmare, on the game's other conditions. Confirmed in game on bbport and shadPS4.
- `bb-madaras-forever` command-line tool: `install`, `uninstall` and `status` for bbport and shadPS4, through the
  bbmod merger, and `build`.
- The game is checked before anything is written: another version, or changed events, are refused.
- Self-contained Windows archive with double-click scripts (`install-bbport.cmd`, `install-shadps4.cmd`…).
- Ready-to-use file for patch 1.09 (`bb-madaras-forever-1.0.0-ready-1.09.zip`, no executable): the three event files
  with the mod's events, to extract into bbport's `mods` folder or copy into shadPS4's `<game>-mods`, on the GitHub
  release and on Nexus Mods.
