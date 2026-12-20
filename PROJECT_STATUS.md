# PROJECT_STATUS.md — Cultivation Session Handoff

Status snapshot and navigation aid for the next session. Not a transcript, not a design record — for those see the linked docs below. This file never overrides the source code or the design record.

**Companion documents:**
- **`AGENTS.md`** — stewardship rules in force (creative ownership, implementation discipline, documentation duties). Read first.
- **`DESIGN.md`** — the authoritative record of established creative direction and deferred design questions.
- **`README.md`** — how to build/run, plus the "Prototype boundaries" section cataloguing current placeholders.
- **`docs/specs/`** — design records for project tooling (first: version launcher, `2026-12-20-version-launcher-design.md`).
- **Source code** — `Cultivation/World.cs` (simulation), `Cultivation/View.cs` (shared abstract UI), hosts: `Cultivation/Preview.cs` (WinForms) and `Cultivation/Main.cs` (Godot).

## Current state

**Cultivation** — xianxia life simulation; player directs an individual's life across decades (cultivation, trades, exploration, relationships, legacy). Standalone desktop, 2D interface-driven.

First playable foundation exists and is fully verified on both hosts; **no gameplay development beyond the transferred prototype has started yet.** Dual-host architecture: shared C# simulation + shared abstract UI, hosted by a Windows Forms preview (.NET Framework 4.8, `Build.ps1`) and a Godot 4.5.1 .NET host. XML persistence per host.

Repo: **https://github.com/ConfusedGamz/Cultivation** (private, SHA-256, branch `main`), canonical working copy `C:\Users\confu\Cultivation`, fully synced, clean tree. Push credentials already stored in Windows Credential Manager — `git push` works non-interactively.

## Completed work

- **Transferred foundation verified intact** (file hash checks during migration; original verification record preserved in git history at commit `230c6db` as `Verification.txt`).
- **Windows preview rebuild:** `Build.ps1` → `100 seeds passed. Resumed road encounters: 43`.
- **Godot host verification:** headless import/build 0 errors; 9/9 in-engine harness (world gen, cultivation math, save/load incl. RNG state, gather, travel, encounter continue, chronicle modal); OS-level real-cursor click test incl. resize stretch-mapping; pixel parity vs Windows render (0 mismatches); .NET 9 determinism identical to Framework 4.8 (seeded `System.Random` is portable — only unseeded usage changed in .NET 6).
- **Windows export pipeline:** Godot mono 4.5.1 export templates installed; `export_presets.cfg` + `Cultivation.sln` committed (the .sln is **required** — csproj alone silently omits all C# from the export); headless export 0 errors/0 warnings; exported exe smoke-tested. Output in `Cultivation/build/windows/` (gitignored, reproducible via `godot --headless --export-release "Windows Desktop"`).
- **GitHub migration:** history pushed and verified; legacy transfer artifacts retired (design content preserved verbatim in `DESIGN.md`, everything retrievable from git history); `AGENTS.md` adopted; README factually corrected (build/run instructions, host-verification status).
- **Commit sequence on `main`:** `230c6db` foundation → `a75f9be` export preset + sln → `bf02a03` .uid files → `a246971` AGENTS.md + PROJECT_STATUS.md → `1b390bd` artifact retirement/DESIGN.md migration → `3b720ed` PROJECT_STATUS rewrite → `d313dd2` launcher design doc → launcher implementation.
- **Version launcher (2026-12-20):** `Build.ps1` now also builds `Launcher.exe` — a splash window listing `main` plus every branch checked out under `worktrees/` (git worktrees, gitignored). One-click Launch rebuilds a stale preview in its worktree and starts it with its own window title and save slot; New version… creates a worktree/branch from a chosen base; Remove selected deletes working copies only (branches always kept); `Launcher.exe --list` is the headless mode for agents/scripts. Owner workflow: pick a version, play, close — the launcher stays open. Design: `docs/specs/2026-12-20-version-launcher-design.md`.

## Verified vs. merely implemented

**Verified by automated evidence:** sim math, cross-runtime determinism, save/load, input hit-mapping, render parity, export pipeline, exported-exe launch/responsiveness. Launcher: version-logic harness (`work/launcher-checks.exe`: worktree create/list/remove, branch retention on remove, staleness, name validation, per-label save slots), full `Build.ps1` run green after the `Preview.cs` change (100 seeds / 43 encounters unchanged), real-repo worktree round-trip via `--list`, GUI process starts without crash.

**Implemented but NOT verified (needs human eyes):**
- Godot host font metrics vs preview (Segoe UI/Georgia vs `ThemeDB.FallbackFont`) — text overflow/wrapping unconfirmed.
- Live playtest feel — no recorded owner feedback yet.
- Launcher GUI button interaction — logic is harness-verified and the window starts, but no human has clicked New version/Launch/Remove yet.

**Known cosmetic quirk:** editor-run game window briefly shows an empty title (exported exe is fine — titled "Cultivation").

## Incomplete work

Nothing mid-flight; all started tasks are finished. The three items above (font check, playtest, launcher first-run) are flagged-but-unscheduled, awaiting human eyes. Gameplay development itself has not begun — that is the next phase, pending owner direction.

## Decisions made and rationale

| Decision | Rationale |
|---|---|
| Repo at `ConfusedGamz/Cultivation`, private, SHA-256 | Owner's deliberate choices (account switch mid-migration; SHA-256 matches GitHub's current default object format). Local repo was re-initialized as SHA-256 to match. |
| `AGENTS.md` as stewardship charter, this file as session snapshot | Separates durable rules (AGENTS.md) from volatile status (this file), per owner's structure. |
| Design content lives in `DESIGN.md`, handoff transcript retired | Keeps established creative direction verbatim without legacy transfer scaffolding; full history remains in git. |
| Commit Godot `.uid` files | Stable script resource IDs; recommended by Godot 4.x guidance. |
| Export output gitignored | ~250 MB and reproducible from source; repo stays lean. |
| Game logic in shared `World.cs`/`View.cs` only | Both hosts inherit all gameplay changes; no host-specific duplication. |
| Preserve 100-seed determinism harness (`Checks.cs`) | The regression guard for the shared sim across both runtimes. |
| Versions = git worktrees + GUI launcher; Remove keeps branches | Owner chose buttons over CLI; loose copies rejected (no git lineage). Branch retention makes tidying lossless. |
| `Preview.cs` reads `CULTIVATION_LABEL` (unset = exactly previous behavior); title separator now the ASCII `\u2022` escape | Per-version titles/save slots require host-awareness; the escape also fixes latent ANSI-codepage mojibake of the raw UTF-8 bullet under `csc.exe`. |

## Open questions (owner's call — do not decide unilaterally)

- **Next gameplay milestone direction is undecided.** Candidates were discussed — character creation; second tier/bottleneck; autonomous NPC choices; favor consequences — but **none is chosen.** Await owner direction.
- `DESIGN.md` §5 deferred design areas (heavenly/demonic overlay, rhythm/QTE practice, combat/endings, method creation, succession, institution automation, art direction, scope).
- Whether the repo should become public (currently private).

## Recommended next steps

1. Owner gives gameplay direction for the next milestone (the open question above).
2. Implement in shared `World.cs`/`View.cs`; keep both hosts building and running; keep placeholders labeled as placeholders (see README "Prototype boundaries").
3. After any sim change: run `Build.ps1` (100-seed checks and launcher checks both run) and the in-engine harness before claiming success.
4. When convenient for the owner: visual check of Godot font rendering, and a live playtest — the two unverified items.
5. Update this file after substantive work; commit with messages describing verified state; push.

## Conventions & environment

- Never modify creative content (names, values, mechanics) without owner approval; distinguish suggestions from established direction (see `AGENTS.md`).
- Windows machine; Godot editor at `C:\Users\confu\Godot\Godot_v4.5.1-stable_mono_win64\`; .NET SDK 9; git 2.47.1 (SHA-256 support).
- `.gitignore` excludes `.godot/`, `build/`, `bin/`, `obj/`, `*.exe`, `*.tmp`, `work/`.
- No blockers.
