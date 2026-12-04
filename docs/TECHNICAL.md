# How Madaras forever works

**English** · [Français](TECHNICAL.fr.md)

Everything below was read in the files of Bloodborne 1.09 (CUSA03173), unless marked otherwise: **[seen by the
player]** for what the player saw in game, **[inferred]** for what follows from how an event is written, **[not yet
seen in game]** for what remains to check. Event and flag numbers are the game's.

## The lock

The Younger Madaras Twin is offered as an NPC summon in three maps. In each, the map's event 0 starts two events:

| Map | Mark event (slot) | Summon event (slot) | Mark flag | Mark effect | Taken by |
|---|---|---|---|---|---|
| Forbidden Woods, `m27_00_00_00` | 12704401 (0) | 12704410 (1) | 12704441 | 2703911 | — (6001, always off) |
| Byrgenwerth, `m32_00_00_00` | 13204401 (0) | 13204410 (1) | 13204441 | 3203911 | Mensis Scholar Damian (13204420) |
| Hunter's Nightmare, `m34_00_00_00` | 13404404 (0) | 13404410 (4) | 13404444 | 3403914 | Henriett (13404421) |

- The **summon event** brings Madaras in when the player rings the Old Hunter Bell at the spot, while the **mark flag**
  is on. It checks nothing else about the League.
- The **mark event** raises the mark flag and shows the mark (a map effect) while all of these hold: the Old Hunter
  Bell (goods 4312) owned, Madaras neither summoned nor dismissed, the area's boss alive, fewer than 2 clients of type
  0, the Impurity rune worn (special effect 6142 on the player), the spot not taken by another summon, **and flag 6813
  off**. When any of them stops holding, it lowers the flag and removes the mark.
- **Flag 6813** goes on in the Forbidden Woods' event 12700902: the player takes the Master's Iron Helm (item lot
  43100) where Valtr stood, once his quest is over (Valtr's state 1791). This makes the player the League's master:
  common event 6815 then gives the player special effect 6150 while the rune is worn, and the Hunter's Nightmare
  offers Valtr, Beast Eater (13404403, 13404406), who require 6813 **on**.
- No event and no talk script sets 6813 off: besides 12700902, only the readers above refer to it (the talk-script
  scan finds Valtr's state flags in his own script, and no test of 6813 anywhere). New Game+ keeps it **[seen by the
  player]**: once the quest is over, Madaras' mark never appears again, in any cycle.
- Special effect 6150 stays out of the summon: besides common event 6815, only Valtr's NPC rows (NpcParam 6501-6505)
  carry it. Madaras' rows (6540-6542, 6545) and the summon events do not refer to it.

## What the mod adds

One event per map (12709990, 13209990, 13409990), started at the end of the map's event 0. It **drives the game's own
mark** (the mark flag and the mark effect), so the game's summon event brings Madaras in unchanged:

1. wait 10 frames;
2. wait until the game's conditions hold, **except** that 6813 must be **on** (where the game wants it off), and
   Madaras must be alive (flag 12700909 off);
3. raise the mark flag, show the mark;
4. wait until those conditions, plus the mark flag still on, stop holding (in multiplayer state 0, as the game);
5. lower the mark flag, remove the mark, start over. It also starts over when the player rests, as the game's does.

Its instructions are written by `MarkEvent`; each layout is copied from an instruction of the game (`EventCodeTests`).

### Two mark events on one mark

- While 6813 is off, the mod's event waits at step 2 and writes nothing: the game's mark event alone owns the mark.
- While 6813 is on, the game's mark event waits forever for its own conditions (6813 off). The only thing it does is
  at its start (map load or rest): lower the mark flag and remove the mark, once, a few frames at most. The mod's
  event waits 10 frames before it shows the mark, and if the mark flag is lowered under it anyway, step 4 sees it,
  and the event starts over and shows the mark again. The two never fight: the game's event goes idle for good.
- The mod writes nothing else: no flag of its own, no change to any event of the game (bbmod forbids it).

### "As long as Madaras is alive"

Once the Master's Iron Helm is taken (12700902) or Valtr is dead (his state 1790), a hostile Madaras (entity 2700930,
NpcParam 6545) roams the Forbidden Woods (event 12700910). Event 12700909 awards the Madaras Whistle (item lot 43840)
when he dies. It starts by jumping over its body once it is over, and does not restart: its own flag stays on from
his death on **[inferred]**. The mod reads that flag (12700909) in all three maps; the game itself reads flags of
other maps (for example m27's 12704400 reads m24_01's 12410803).

## Safety

- `GameCheck` refuses to build if the game differs from what the mod reproduces: the event 0 lines that start the mark
  and summon events with the arguments above, the game's mark event (once its parameters copy those arguments in) line
  for line, and event 12700909 (run once, death of 2700930, lot 43840). Another version of the game, or a mod that
  changed these events, gets an error and nothing is written.
- The package adds events only, through the bbmod merger: the game's events stay byte for byte as they were, event 0
  gets one line more (tested on the merged files).
- Uninstalling removes the events. A save made while the mark was on keeps the mark flag on: the game's mark event
  lowers it at its start, as it does for any save.

## Limits

- While 6813 is off, the game's own rules apply unchanged. For example the game does not check that Madaras is alive:
  the mod cannot change that (bbmod adds events, it never modifies the game's).
- In the cycle where the quest ends, the hostile Madaras of the Forbidden Woods and the summonable one can both be
  around, as long as the hostile one lives.
- Whether New Game+ clears 12700909 is the game's business: the mod follows it. **[not yet seen in game]**
- Seamless co-op: `<game>-mods` event files win over the merge, as for every bbmod mod.

## Checked in game **[seen by the player]**

Confirmed in game on bbport and shadPS4, with the mod built from patch 1.09:

1. Quest over (6813 on), Impurity rune worn, Old Hunter Bell owned, Shadows of Yharnam alive: the mark shows in the
   Forbidden Woods, and ringing the bell summons Madaras.
2. Rune taken off: the mark goes; worn again: it comes back. Rest at a lamp: it comes back after a moment.
3. Same at Byrgenwerth (boss alive, Damian not summoned) and in the Hunter's Nightmare (boss alive, Henriett not
   summoned).
4. Kill the hostile Madaras in the Forbidden Woods: the mark no longer shows anywhere.

## Command line

Close the game first. For bbport, `install` and `uninstall` refuse to run while a program started from its folder is
running.

```sh
bb-madaras-forever install bbport|shadps4      # build the package from your game and merge it into zz-bbmod
bb-madaras-forever status bbport|shadps4       # what the bbmod merge holds, and whether it is current
bb-madaras-forever uninstall bbport|shadps4    # remove the package and merge the other bbmod mods again
bb-madaras-forever build --game <dump> --out <folder>   # write <folder>\madaras-forever without installing it
```

Options, for `bbport`: `--bbport <folder>` (holds `Bloodborne.exe`), `--game <dump>` (holds `dvdroot_ps4`),
`--mods <folder>`. For `shadps4`: `--game <folder>`, the game folder shadPS4 runs (holds `eboot.bin`).
`bb-madaras-forever --help` lists everything.

Folders come from the command line, then `local.settings.json` (beside the executable, else in the working folder;
see `local.settings.example.json`), then detection:

- **bbport**: its folder is the nearest one above the game of its launcher (`%APPDATA%\bbport-launcher\settings.json`,
  of which only `game_dir` and `mods_dir` are read), else above the tool. Its mods folder is the launcher's
  `mods_dir`, else `<bbport>\mods`.
- **shadPS4**: no detection. Name the game folder with `--game`, or `shadps4GameDir` in `local.settings.json`. It is
  never deduced from `gameDir`: bbport loads `<game>-mods` too.

## Development

Requires the .NET 10 SDK or newer, and the formats submodule: clone with `--recurse-submodules` (or
`git submodule update --init`).

```sh
dotnet build BloodborneMadarasForever.slnx   # warnings are errors
dotnet test BloodborneMadarasForever.slnx    # tests on game files are skipped without a dump (BB_GAME_DIR or local.settings.json)
dotnet run --project src/MadarasForever -- status bbport
```

| Folder | Content |
|---|---|
| `lib/bloodborne-formats` | Submodule ([bloodborne-formats](https://github.com/LINDECKER-Charles/bloodborne-formats)): the game's formats (`Bloodborne.Formats`) and the bbmod standard (`Bloodborne.Modding`). |
| `src/MadarasForever/Events` | The mark event, the game check and the identifiers it relies on. |
| `src/MadarasForever/Packaging` | The bbmod package (`madaras-forever`). |
| `src/MadarasForever/Deployment` | Finding bbport, its game and its mods folder. |
| `release/` | Release packaging (`package.ps1`), the files shipped next to the executable, the ready-to-use file (`ready.ps1`, `ready/`) and the Nexus Mods publisher (`nexus/`, Python). |

`release/package.ps1` builds the self-contained Windows archive into `artifacts/`; CI builds it on every push and
pull request, and publishes it as a GitHub release when the version changes on `main`. The ready-to-use file needs the
game: the maintainer builds it from that release (`release/ready.ps1`) and adds it to the release, and from there to
Nexus Mods. See [CONTRIBUTING.md](../CONTRIBUTING.md#releases) and [docs/nexus/README.md](nexus/README.md).

## Legal

Unofficial fan project, not affiliated with or endorsed by FromSoftware or Sony Interactive Entertainment. Bloodborne
is a trademark of Sony Interactive Entertainment. This repository contains **no game file**: the tool builds the mod
on your machine from your own copy of the game. The files it generates (the `madaras-forever` package, the
`zz-bbmod` merge) and the ready-to-use file (three event files of patch 1.09, with the mod's events added) contain
FromSoftware data: do not redistribute them; link the mod's page instead.

Code under the [MIT license](../LICENSE). The Bloodborne Legendary Run logo belongs to its project and is not covered
by the MIT license (see [docs/images/CREDITS.md](images/CREDITS.md)).
