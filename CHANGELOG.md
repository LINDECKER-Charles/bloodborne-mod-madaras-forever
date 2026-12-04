# Changelog

All notable changes to this project. Format: [Keep a Changelog](https://keepachangelog.com/en/1.1.0/); versions follow
[Semantic Versioning](https://semver.org/).

## [0.1.0] - Unreleased

In development, not stable: built and tested on the game files, not yet played.

### Added

- The Younger Madaras Twin stays summonable once Valtr's quest is over (the League's master, flag 6813): with the
  Impurity rune worn and as long as he is alive, his mark shows in the Forbidden Woods, at Byrgenwerth and in the
  Hunter's Nightmare, on the game's other conditions.
- `bb-madaras-forever` command-line tool: `install`, `uninstall` and `status` for bbport and shadPS4, through the
  bbmod merger, and `build`.
- The game is checked before anything is written: another version, or changed events, are refused.
- Self-contained Windows archive with double-click scripts (`install-bbport.cmd`, `install-shadps4.cmd`…).
