# PROJECT_STATUS.md — Cultivation Session Handoff

Status snapshot and navigation aid for the next session. Not a transcript, not a design record — for those see the linked docs below. This file never overrides the source code or the design record.

**Companion documents:**
- **`AGENTS.md`** — stewardship rules in force (creative ownership, implementation discipline, documentation duties). Read first.
- **`DESIGN.md`** — the authoritative record of established creative direction and deferred design questions.
- **`README.md`** — how to build/run, plus the "Prototype boundaries" section cataloguing current placeholders.
- **`docs/specs/`** — design records for project tooling: `2026-12-20-version-launcher-design.md`, `2026-12-21-main-menu-save-system-design.md`.
- **Source code** — shared sim/UI layer in `Cultivation/` (`World.cs`, `View.cs`, `Store.cs`); hosts `Cultivation/Main.cs` (Godot) and `Preview.cs` (WinForms, repo root); `Checks.cs` harness and `Build.ps1` at repo root.

## Current state

**Cultivation** — xianxia life simulation; player directs an individual's life across decades (cultivation, trades, exploration, relationships, legacy). Standalone desktop, 2D interface-driven.

First playable foundation is verified on both hosts. **The main menu, options screen, and save-file management are implemented and verified by harness + build** (this milestone, 2026-12-21). **Character creation is the next phase and has not started.** Dual-host architecture unchanged: shared C# simulation + shared abstract UI, hosted by a Windows Forms preview (.NET Framework 4.8, `Build.ps1`) and a Godot 4.5.1 .NET host. XML persistence per host.

Repo: **https://github.com/ConfusedGamz/Cultivation** (private, SHA-256, branch `main`), canonical working copy `C:\Users\confu\Cultivation`, fully synced. Push credentials already stored in Windows Credential Manager — `git push` works non-interactively.

## Completed work

- **Transferred foundation verified intact** (file hash checks during migration; original verification record preserved in git history at commit `230c6db` as `Verification.txt`).
- **Windows preview rebuild:** `Build.ps1` → `100 seeds passed. Resumed road encounters: 43`.
- **Godot host verification:** headless import/build 0 errors; 9/9 in-engine harness (world gen, cultivation math, save/load incl. RNG state, gather, travel, encounter continue, chronicle modal); OS-level real-cursor click test incl. resize stretch-mapping; pixel parity vs Windows render (0 mismatches); .NET 9 determinism identical to Framework 4.8.
- **Windows export pipeline:** Godot mono 4.5.1 export templates installed; `export_presets.cfg` + `Cultivation.sln` committed (the .sln is **required** — csproj alone silently omits all C# from the export); headless export 0 errors/0 warnings; exported exe smoke-tested. Output in `Cultivation/build/windows/` (gitignored, reproducible).
- **GitHub migration:** history pushed and verified; legacy transfer artifacts retired; `AGENTS.md` adopted; README factually corrected.
- **Version launcher (2026-12-20):** `Build.ps1` also builds `Launcher.exe` — a splash window listing `main` plus every branch checked out under `worktrees/` (git worktrees, gitignored). One-click Launch rebuilds a stale preview and starts it with its own window title and save slot; New version… creates a worktree/branch; Remove selected deletes working copies only (branches kept). Design: `docs/specs/2026-12-20-version-launcher-design.md`.
- **Save system + menus (2026-12-21):** new shared `Store.cs` with numbered playthrough folders (`playthroughs/<n>/save-XX.xml` + `autosave.xml`), a `count.txt` counter that is never reused, legacy `world.xml` migration, and `settings.xml`. `World.cs` gains playtime accrual (`PlayMinutes` + `[XmlIgnore] SessionStart`). `View.cs` rewritten around first-class `Screen` state (MainMenu / Load / Options / Game) with an in-game pause overlay (Save / Load / Options / Return to main menu / Resume), a load browser grouped by playthrough, options tabs (Gameplay / Display / Audio / Controls), and autosave driven by `Tick()`. Hosts wired for `Root`, quit/window-mode callbacks, and a 1 s autosave timer. Design: `docs/specs/2026-12-21-main-menu-save-system-design.md`.

## Verified vs. merely implemented

**Verified by automated evidence:** sim math, cross-runtime determinism, save/load, input hit-mapping, render parity, export pipeline, exported-exe launch/responsiveness. Launcher: version-logic harness (`work/launcher-checks.exe`), full `Build.ps1` run green, real-repo worktree round-trip, GUI process starts. Save system: `StoreChecks()` in `work/checks.exe` (settings defaults + round-trip; playtime accrual ~1.5 min and anchor reset, with `SessionStart` absent from XML; playthrough allocation 1/2/3; save/load round-trip incl. overwrite and autosave slot 0; `NextSlot`; `List` metadata; delete + empty-folder cleanup; legacy `world.xml` → playthrough 1/save-01 migration with `world.xml` retired to `world.xml.legacy`; offscreen surface click-through New Game → Cultivate (Day 7) → Save → Load back to Day 7). Full `Build.ps1` green (100 seeds / 43 encounters / Store checks / Launcher checks). `dotnet build` 0 warnings 0 errors. Godot headless `--build-solutions --quit` completes `[DONE] dotnet_build_project`.

**Implemented but NOT verified (needs human eyes):**
- The new main menu / options / load-browser GUI in both hosts — logic and click coordinates are harness-verified, but no human has clicked through the real windows yet.
- Godot host font metrics vs preview (Segoe UI/Georgia vs `ThemeDB.FallbackFont`) — text overflow/wrapping unconfirmed.
- Live playtest feel — no recorded owner feedback yet.
- Launcher GUI button interaction — logic harness-verified and window starts, but no human has clicked New version/Launch/Remove yet.

**Known cosmetic quirk:** editor-run game window briefly shows an empty title (exported exe is fine — titled "Cultivation").

## Incomplete work

- **Character creation** — the next phase, explicitly out of scope for the save-system milestone. Will populate playthrough names (currently "Playthrough 1/2/3…", later the created character's name) and flow from the New Game button.
- Font check, live playtest, launcher first-run, and menu/options/browser first-run — all flagged-but-unscheduled, awaiting human eyes.

## Decisions made and rationale

| Decision | Rationale |
|---|---|
| Repo at `ConfusedGamz/Cultivation`, private, SHA-256 | Owner's deliberate choices. Local repo re-initialized as SHA-256 to match. |
| `AGENTS.md` as stewardship charter, this file as session snapshot | Separates durable rules from volatile status. |
| Design content lives in `DESIGN.md` | Keeps established creative direction verbatim; full history remains in git. |
| Commit Godot `.uid` files | Stable script resource IDs; recommended by Godot 4.x. |
| Export output gitignored | Reproducible from source; repo stays lean. |
| Game logic in shared `World.cs`/`View.cs`/`Store.cs` only | Both hosts inherit all gameplay changes; no host-specific duplication. |
| Preserve 100-seed determinism harness (`Checks.cs`) | The regression guard for the shared sim across both runtimes. |
| Versions = git worktrees + GUI launcher; Remove keeps branches | Owner chose buttons over CLI; branch retention makes tidying lossless. |
| `Preview.cs` reads `CULTIVATION_LABEL`; title separator uses the ASCII `\u2022` escape | Per-version titles/save slots require host-awareness; the escape also fixes ANSI-codepage mojibake of the raw UTF-8 bullet. |
| Playthroughs = numbered folders + `count.txt` (never reused); saves = `save-XX.xml` + `autosave.xml`; no index file | Metadata read by deserializing small saves = always truthful; one save = one snapshot, cheap to list and load. |
| Autosave slot 0, 1-minute interval for testing | Continue always has something to resume; owner will raise to 5–10 min later. |
| Playthrough name = "Playthrough N" for now | Will become the created character's name once character creation exists. |
| Legacy `world.xml` migrated to playthrough 1/save-01; original retired to `world.xml.legacy` | Preserves existing test saves without hand-migration. |
| `Store.cs` moved into `Cultivation/` | Godot csproj default globbing only compiles that folder; keeps shared sim-layer code together. |
| `<EnableSourceControlManagerQueries>false</EnableSourceControlManagerQueries>` in csproj | Works around a pre-existing SHA-256 `objectformat` + .NET SDK 9 git-info build failure. |

## Open questions (owner's call — do not decide unilaterally)

- **Character creation design** (the next milestone): what the player configures and how it maps to `World` fields.
- Next gameplay milestone direction beyond character creation is undecided (second tier/bottleneck, autonomous NPC choices, favor consequences, etc. were discussed but none chosen).
- `DESIGN.md` §5 deferred design areas (heavenly/demonic overlay, rhythm/QTE practice, combat/endings, method creation, succession, institution automation, art direction, scope).
- Whether the repo should become public (currently private).

## Recommended next steps

1. Owner gives direction on character creation (the next milestone).
2. Implement in the shared layer (`World.cs`/`View.cs`/`Store.cs`); keep both hosts building and running; keep placeholders labeled as placeholders.
3. After any sim change: run `Build.ps1` and the Godot headless build before claiming success.
4. When convenient: human eyes on the new menu/options/browser GUI and on Godot font rendering, plus a live playtest.
5. Update this file after substantive work; commit with messages describing verified state; push.

## Conventions & environment

- Never modify creative content (names, values, mechanics) without owner approval; distinguish suggestions from established direction (see `AGENTS.md`).
- Windows machine; Godot editor at `C:\Users\confu\Godot\Godot_v4.5.1-stable_mono_win64\`; .NET SDK 9; git 2.47.1 (SHA-256 support).
- `.gitignore` excludes `.godot/`, `build/`, `bin/`, `obj/`, `*.exe`, `*.tmp`, `work/`, `worktrees/`.
- No blockers.
