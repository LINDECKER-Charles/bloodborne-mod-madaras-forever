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
  <img src="https://img.shields.io/badge/status-in%20development-8a0303?labelColor=131718" alt="Status: in development">
  <img src="https://img.shields.io/badge/Bloodborne-PS4%201.09-8a0303?labelColor=131718" alt="Bloodborne PS4 1.09">
  <img src="https://img.shields.io/badge/runs%20on-bbport%20%C2%B7%20shadPS4-9c7c4a?labelColor=131718" alt="Runs on bbport and shadPS4">
  <a href="LICENSE"><img src="https://img.shields.io/badge/license-MIT-dbd9d5?labelColor=131718" alt="License: MIT"></a>
</p>

> [!WARNING]
> **In development, not stable.** The mod is built and tested on the game files, but **not yet played**: nobody has
> seen it work in game. There is no release yet. Try it only on a save you have backed up, and
> [report what you see](https://github.com/LINDECKER-Charles/bloodborne-mod-madaras-forever/issues/new?template=bug_report.yml),
> whether it works or not.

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
Ring the bell there and he comes, as before the quest ended.

It only adds events to the game's event files, so it stays active online under bbport. It ships as a
[bbmod](https://github.com/LINDECKER-Charles/bloodborne-formats/blob/main/docs/bbmod/STANDARD.md) package: merged with
your other bbmod mods into `zz-bbmod`, on top of the files the game loads, instead of replacing them.

## Install

<p align="center"><img src="docs/images/install.png" alt="Install: get the development build or build from source, double-click install-bbport.cmd or drop the shadPS4 game folder onto install-shadps4.cmd, keep zz-bbmod last, then start the game" width="100%"></p>

There is no release while the mod is in development. Two ways to try it:

- **Development build** — open the latest green run of the
  [CI workflow](https://github.com/LINDECKER-Charles/bloodborne-mod-madaras-forever/actions/workflows/ci.yml?query=branch%3Amain)
  (signed in to GitHub), download its `bb-madaras-forever-win-x64` artifact and extract the zip it holds anywhere —
  **not** into bbport's `mods` folder. Close the game, then double-click `install-bbport.cmd` (bbport) or drop the
  game folder shadPS4 runs (the one holding `eboot.bin`) onto `install-shadps4.cmd`.
- **From source** — with the .NET 10 SDK:

  ```sh
  git clone --recurse-submodules https://github.com/LINDECKER-Charles/bloodborne-mod-madaras-forever.git
  cd bloodborne-mod-madaras-forever
  dotnet run --project src/MadarasForever -c Release -- install bbport
  ```

The tool needs **your own dump** of Bloodborne (CUSA03173, patch 1.09) and Windows. It finds bbport above the game its
launcher plays and shows the folders it uses; otherwise, drop your bbport folder (the one holding `Bloodborne.exe`)
onto the script, or see the [command line](docs/TECHNICAL.md#command-line). Keep `zz-bbmod` last in bbport's
"Mods & patches", then start the game.

> Windows may warn about an unknown publisher: the executable is not code-signed. It is built from this repository by
> GitHub Actions and never connects to the internet.

## Uninstall

Close the game, then double-click `uninstall-bbport.cmd` or `uninstall-shadps4.cmd` (or run
`bb-madaras-forever uninstall bbport|shadps4`): the mod's events are removed and your other bbmod mods merged again.
`status-bbport.cmd` / `status-shadps4.cmd` show what the merge holds.

## Good to know

<table>
  <tr>
    <td width="50%" valign="top"><b>Game files</b><br>None in this repository: the tool builds the mod from your own
    dump, and refuses to write anything if your game differs from what it expects.</td>
    <td width="50%" valign="top"><b>Online</b><br>Only local event files change, nothing is sent to the server. No
    executable patch.</td>
  </tr>
  <tr>
    <td valign="top"><b>Other mods</b><br>bbmod mods are merged together into <code>zz-bbmod</code>. A mod that
    replaces the same event files outside bbmod can override it: keep <code>zz-bbmod</code> last.</td>
    <td valign="top"><b>Your save</b><br>No flag of its own: the mod only shows the game's own mark. Uninstalled, the
    game's rules apply again.</td>
  </tr>
</table>

## Technical sheet

How it works, its safety checks and limits, the in-game checks still open, the command line and development:
**[docs/TECHNICAL.md](docs/TECHNICAL.md)**.

---

<sub>Unofficial fan project, not affiliated with or endorsed by FromSoftware or Sony Interactive Entertainment.
Bloodborne is a trademark of Sony Interactive Entertainment. Code under the [MIT license](LICENSE). The illustrations
show game imagery © FromSoftware / Sony Interactive Entertainment, via bloodborne-wiki.com, and the Bloodborne
Legendary Run logo belongs to its project: neither is covered by the MIT license
([credits](docs/images/CREDITS.md)).</sub>
