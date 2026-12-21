# Main menu, options, and playthrough save management — design (2026-12-21)

## Intent

The game currently boots straight into a generated world with one save slot per host. This
feature adds a real front end: a main menu, an options screen, and a save system where each
playthrough is a container holding multiple saves, so the player can resume any point of any
playthrough at will.

Owner decisions (established in conversation, 2026-12-21):

- Playthroughs are never named by the player. The main menu offers **New Game, Continue,
  Load, Options, Quit**.
- The **Load** screen groups saves by playthrough (sublists), one group per playthrough.
- **New Game** starts character creation — that phase is explicitly **out of scope here** and
  will slot in later; for now New Game generates a fresh world and enters it.
- Save rows show: slot number per playthrough, in-game day, current location, time spent
  playing that save, and the real-world save timestamp. (All feasible: day/location live in
  `World`; playtime is a counter we track ourselves.)

Owner amendments (2026-12-21, approval message):

- Playthrough display names iterate: "Playthrough 1", "Playthrough 2", ... from a persistent
  counter (numbers are never reused when a playthrough is emptied and removed). Eventually the
  label will be the created character's name once character creation exists.
- Autosave: yes — per-playthrough Autosave slot, overwritten on an interval. Interval default
  1 minute for testing; production target 5-10 minutes. Configurable in the Gameplay tab.
- Save performance is a design principle (see "Save performance" below).
- Legacy import retained (mostly for test convenience).

## Save performance (owner requirement: saves must stay quick and never become cumbersome)

The game will eventually hold large per-character data (belongings, algorithms, faction state).
Principles chosen now, so the format can grow without a rewrite:

- One save = one full world snapshot (single atomic file, no index). Loading inherently needs
  the whole world; this stays optimal for load no matter how big the world gets.
- Today saves are tiny (single-digit KB XML) and browsing deserializes each file for
  metadata; the cost is negligible and the list is always truthful (no index to drift).
- Revisit trigger (documented deliberately): when worlds grow so that listing a playthrough
  folder deserializes slowly or saves take noticeable seconds, add a small header read (peek
  only the first XML element or a sidecar with Day/Location/PlayMinutes) — a contained change
  inside the Store, invisible to the UI. Revisit if e.g. save+browser latency exceeds ~100ms.
- Do not pre-optimize now: measure first when real content exists.

## Save storage detail (amended)

- Playthrough folders are numbered (`playthroughs/1`, `playthroughs/2`, ...) from a persistent
  counter file, so labels stay stable and never shift when other playthroughs are removed.
- The autosave is a dedicated file per playthrough (`autosave.xml`), shown as an "Autosave"
  row in the browser; it is loadable like any save, never takes a slot number, and is
  overwritten on each interval tick.

## Autosave mechanics

- The shared View exposes `Tick()`; hosts drive it on a short timer (WinForms Timer /
  Godot Timer node). While in game, the View saves to the current playthrough's autosave
  slot when the configured interval elapsed. Autosaving accrues playtime like a manual save.
- Gameplay tab holds: Autosave Off / every 1 / 5 / 10 minutes (cycle control).

## User-facing behavior

### Main menu (shown at boot)

```
┌──────────────────────────────────────────┐
│              CULTIVATION                  │
│                                           │
│         [ New Game ]                      │
│         [ Continue ]        (dimmed if    │
│         [ Load ]             no saves)   │
│         [ Options ]                       │
│         [ Quit ]                          │
└──────────────────────────────────────────┘
```

- **Continue** loads the most recent save of the most recent playthrough.
- **Load** opens the playthrough browser (below).
- **Options** opens the options screen (below). Reachable from both the main menu and in-game.
- **Quit** closes the game.

### Load / save browser

```
┌─ LOAD ───────────────────────────────────────────────┐
│ Playthrough · started 21 Dec 2026 · seed 004123      │
│   Save 1   Day 37   Jade Ford     2h 14m   14:02 ✓    │
│   Save 2   Day 5    Reed Ferry    3h 41m   12:55  ✗  │
│ Playthrough · started 20 Dec 2026 · seed 099871      │
│   Save 1   Day 12   Old Shrine     1h 03m   09:31  ✗  │
│                            [ Back ]                   │
└──────────────────────────────────────────────────────┘
```

- Rows are grouped per playthrough, newest playthrough first; saves within a playthrough
  newest first (slot numbers are per playthrough).
- Click a row to load it. The ✗ deletes (with a confirm modal). ✓ marks the save that is
  currently loaded, if any.
- The same browser doubles as the **in-game Save** screen, but save-side: rows overwrite
  their slot, plus a final **[ New save ]** row that appends the next slot number.

### In-game

- The top bar's separate Save / Load / New world buttons are replaced by a single **Menu**
  button opening an overlay: Save, Load, Options, Return to Main Menu, Resume. Chronicle
  stays a top-bar button.
- **Return to Main Menu** saves nothing implicitly and warns that unsaved progress is lost.
- Main menu or load never deletes a playthrough with the data still on disk — deletion is
  per save row only. (An "empty playthrough" disappears from the list when its last save is
  deleted; the folder is removed.)

## Storage layout (per host, per version)

Roots unchanged in spirit: preview `%LOCALAPPDATA%\CultivationPreview\[version-label]`,
Godot `user://` globalized. Under each root:

```
settings.xml
world.xml            (legacy slot, see migration)
playthroughs/
  count.txt          (persistent next-playthrough number, never reused)
  1/                 (folder = playthrough number)
    save-01.xml
    save-02.xml ...
    autosave.xml
```

- Save file = the serialized `World`, exactly as today (atomic tmp+replace). No index file;
  metadata (day, location, playtime) is read by deserializing each save — worlds are small.
- Real-world timestamp = file write time.
- Legacy migration: on first run with no `playthroughs/` folder, an existing `world.xml` is
  imported as a new playthrough with one save, then the legacy path is retired.
- Playthrough display shows start date and seed (both stored in the save / derivable).
- Versions (launcher labels) keep separate roots, as today — saves are per version.

## Playtime tracking

- `World` gains `double PlayMinutes` and a non-serialized session anchor
  (`XmlIgnore`). `World.Load` stamps "session started now"; `World.Save` adds elapsed
  session time to `PlayMinutes` before serializing. Quitting without saving doesn't count
  that session — acceptable and simple; noted here deliberately.

## Options screen

Tabs as the owner listed; stored in `settings.xml` at the host root, loaded at boot,
written on change.

- **Gameplay** — empty for now (future home of immersion/info toggles, per DESIGN.md §4).
- **Display** — window mode: Windowed / Fullscreen (applied by each host immediately).
- **Audio** — Music and Effects volume sliders (stored now, take effect when audio exists).
- **Controls** — placeholder note that the game is mouse-driven; keybindings come later.

Tabs with no live settings are still shown, labeled as future, so the structure is stable.

## Architecture

- `View` gains a first-class screen state (`Menu`, `Game`, plus menu sub-screens: main,
  load/save browser, options). All rendering stays shared drawing primitives; hosts are
  unchanged except:
  - `Main.cs` globalizes the playthroughs/settings paths and applies display settings
    (Godot `DisplayServer` window mode).
  - WinForms preview applies window mode in `Preview.cs` (borderless + maximized).
- `World.cs` changes are additive: playtime fields, and `Save`/`Load` unchanged in
  signature. The 100-seed `Checks.cs` harness must stay green untouched; new checks cover
  browser logic, migration, slot numbering, playtime accumulation, and settings round-trip.
- Alternatives considered:
  - Menus as stacked modals reusing the existing modal system — rejected; the main menu is
    a screen, not a dialog, and input routing differs.
  - An index/manifest file per playthrough — rejected; an index can drift from reality,
    and deserializing tiny XML saves is cheap and always truthful.
- Development happens on `main` (foundational plumbing that every future mechanic needs);
  the modular version-branch workflow starts with the mechanics work that follows
  (character creation etc.).

## Out of scope

- Character creation (New Game goes straight to world gen until that phase is designed).
- Autosave (unrequested; can be a later Options toggle).
- Renaming saves/playthroughs, playthrough deletion beyond empty-folder cleanup.
