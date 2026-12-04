<p align="center">
  <a href="https://bloodborne-legendary-run.com"><img src="docs/images/blr-logo.png" alt="Bloodborne Legendary Run" width="128"></a>
</p>

<h1 align="center">Madaras forever</h1>

<p align="center">
  <i>A Bloodborne mod for <b>bbport</b> and <b>shadPS4</b> — by <a href="https://bloodborne-legendary-run.com">Bloodborne Legendary Run</a></i>
</p>

<p align="center"><b>English</b> · <a href="README.fr.md">Français</a></p>

<p align="center">
  <a href="https://github.com/LINDECKER-Charles/bloodborne-mod-madaras-forever/actions/workflows/ci.yml"><img src="https://github.com/LINDECKER-Charles/bloodborne-mod-madaras-forever/actions/workflows/ci.yml/badge.svg" alt="CI"></a>
  <a href="https://github.com/LINDECKER-Charles/bloodborne-mod-madaras-forever/releases/latest"><img src="https://img.shields.io/github/v/release/LINDECKER-Charles/bloodborne-mod-madaras-forever?color=8a0303&labelColor=131718" alt="Latest release"></a>
  <img src="https://img.shields.io/badge/Bloodborne-PS4%201.09-8a0303?labelColor=131718" alt="Bloodborne PS4 1.09">
  <img src="https://img.shields.io/badge/runs%20on-bbport%20%C2%B7%20shadPS4-9c7c4a?labelColor=131718" alt="Runs on bbport and shadPS4">
  <a href="LICENSE"><img src="https://img.shields.io/badge/license-MIT-dbd9d5?labelColor=131718" alt="License: MIT"></a>
</p>

<p align="center"><img src="docs/images/banner.png" alt="Madaras forever — the Younger Madaras Twin stays summonable once Valtr's quest is over" width="100%"></p>

<p align="center">
  The Younger Madaras Twin stays summonable once Valtr's quest is over.<br>
  <b>Becoming the League's master no longer costs you your summon.</b>
</p>

<p align="center"><img src="docs/images/how-it-works.png" alt="In the game, ending Valtr's quest and taking the Master's Iron Helm makes Madaras' summon mark disappear for good; with the mod, wear the Impurity rune, his mark is back in the Forbidden Woods, at Byrgenwerth and in the Hunter's Nightmare, ring the Old Hunter Bell and he comes" width="100%"></p>

In the game, taking the Master's Iron Helm at the end of Valtr's quest makes you the League's master, and the game
then never shows Madaras' summon mark again, in any New Game+: the save is locked. With the mod, as long as you wear
the Impurity rune and Madaras is alive, his mark shows again in the **Forbidden Woods**, at **Byrgenwerth** and in the
**Hunter's Nightmare**, on the game's other conditions (Old Hunter Bell, the area's boss alive, room for a summon).
Ring the bell there and he comes, as before the quest ended. Confirmed in game on bbport and shadPS4.

It only adds events to the game's event files, so it stays active online under bbport. The tool ships it as a
[bbmod](https://github.com/LINDECKER-Charles/bloodborne-formats/blob/main/docs/bbmod/STANDARD.md) package: merged with
your other bbmod mods into `zz-bbmod`, on top of the files the game loads, instead of replacing them.

## Install

<p align="center"><img src="docs/images/install.png" alt="Two ways to install: ready to use from GitHub or Nexus Mods, or with the tool from GitHub" width="100%"></p>

Requires **bbport** or **shadPS4** and Bloodborne PS4 (CUSA03173, patch 1.09). Pick **one target per game**: bbport
also loads shadPS4's `<game>-mods` folder. Two ways:

### 1. Ready to use, from GitHub or Nexus Mods

The mod already built for patch 1.09: `bb-madaras-forever-<version>-ready-1.09.zip` from the
[latest release](https://github.com/LINDECKER-Charles/bloodborne-mod-madaras-forever/releases/latest), or the same
file on [Nexus Mods](https://www.nexusmods.com/bloodborne/mods/861). It is a plain archive, no executable: the game's
three event files of the Forbidden Woods, Byrgenwerth and the Hunter's Nightmare, with the mod's events added.

- **bbport**: extract it into bbport's `mods` folder so that you get `mods\MadarasForever\dvdroot_ps4`, then restart
  the game: bbport enables the new folder by itself.
- **shadPS4**: copy `MadarasForever\dvdroot_ps4` into `<game>-mods` so that you get `<game>-mods\dvdroot_ps4`, the
  folder next to the game folder (for `D:\Games\CUSA03173`: `D:\Games\CUSA03173-mods`), then restart the game.

It replaces whole event files: another mod that replaces the same ones (a mod of these three areas' events) overrides
it, or is overridden. With such mods, take the tool.

### 2. With the tool, from GitHub

The tool builds the mod from **your own dump** and merges it with your other
[bbmod](https://github.com/LINDECKER-Charles/bloodborne-formats/blob/main/docs/bbmod/STANDARD.md) mods into
`zz-bbmod`, on top of the files the game loads. Windows only.

1. **Extract** `bb-madaras-forever-<version>-win-x64.zip` from the
   [latest release](https://github.com/LINDECKER-Charles/bloodborne-mod-madaras-forever/releases/latest) anywhere —
   **not** into bbport's `mods` folder.
2. **Close the game**, then **double-click** the script for your target; it shows the folders it uses.
   - **bbport**: `install-bbport.cmd`. It finds bbport above the game its launcher plays; otherwise, drop your bbport
     folder (the one holding `Bloodborne.exe`) onto the script.
   - **shadPS4**: drop the game folder shadPS4 runs (the one holding `eboot.bin`) onto `install-shadps4.cmd`.
3. **Start the game.** Under bbport, keep `zz-bbmod` last in "Mods & patches".

The tool refuses to install over the ready-to-use file (its events are already there): remove that one first. See the
[command line](docs/TECHNICAL.md#command-line) for every option.

> Windows may warn about an unknown publisher: the executable is not code-signed. It is built from this repository by
> GitHub Actions and never connects to the internet. Other systems:
> [build from source](docs/TECHNICAL.md#development). To check the download:
> [verify a release](SECURITY.md#verify-a-release).

## Uninstall

- **Ready to use**: delete `mods\MadarasForever` (bbport), or the three files you copied into
  `<game>-mods\dvdroot_ps4\event` (shadPS4), then restart the game.
- **With the tool**: close the game, then double-click `uninstall-bbport.cmd` or `uninstall-shadps4.cmd` (or run
  `bb-madaras-forever uninstall bbport|shadps4`): the mod's events are removed and your other bbmod mods merged
  again. `status-bbport.cmd` / `status-shadps4.cmd` show what the merge holds.

Your save keeps nothing of the mod: the game's own rules apply again.

## Good to know

<table>
  <tr>
    <td width="50%" valign="top"><b>Game files</b><br>None in this repository: the tool builds the mod from your own
    dump, and refuses to write anything if your game differs from what it expects. The ready-to-use file is built the
    same way, from patch 1.09.</td>
    <td width="50%" valign="top"><b>Online</b><br>Only local event files change, nothing is sent to the server. No
    executable patch.</td>
  </tr>
  <tr>
    <td valign="top"><b>Other mods</b><br>With the tool, bbmod mods are merged together into <code>zz-bbmod</code>.
    A mod that replaces the same event files outside bbmod can override it: keep <code>zz-bbmod</code> last.</td>
    <td valign="top"><b>Your save</b><br>No flag of its own: the mod only shows the game's own mark. Uninstalled, the
    game's rules apply again.</td>
  </tr>
</table>

## Technical sheet

How it works, its safety checks and limits, what was checked in game, the command line and development:
**[docs/TECHNICAL.md](docs/TECHNICAL.md)**.

---

<sub>Unofficial fan project, not affiliated with or endorsed by FromSoftware or Sony Interactive Entertainment.
Bloodborne is a trademark of Sony Interactive Entertainment. Code under the [MIT license](LICENSE). The illustrations
show game imagery © FromSoftware / Sony Interactive Entertainment, via bloodborne-wiki.com, and the Bloodborne
Legendary Run logo belongs to its project: neither is covered by the MIT license
([credits](docs/images/CREDITS.md)).</sub>
