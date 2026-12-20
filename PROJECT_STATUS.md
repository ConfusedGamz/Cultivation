# PROJECT_STATUS.md — Cultivation Development Handoff

> Concise handoff snapshot for agents resuming work. The authoritative records are:
> **`DESIGN.md`** (established creative direction and open design questions, migrated verbatim from the original transfer handoff) and
> **the actual source code**. This file never overrides either. Stewardship rules: **`AGENTS.md`**.

## Current state

First playable foundation of **Cultivation** (xianxia life simulation; player directs an individual's life across decades — cultivation, trades, exploration, relationships, legacy). Standalone desktop, 2D interface-driven. Dual-host architecture: shared C# simulation (`Cultivation/World.cs`) and shared UI (`Cultivation/View.cs`) hosted by both a Windows Forms preview (`Preview.cs`, .NET Framework 4.8, `Build.ps1`) and a Godot 4.5.1 .NET host (`Cultivation/Main.cs`). XML persistence per host (`%LOCALAPPDATA%\CultivationPreview\world.xml` vs `user://world.xml`). Repository: **https://github.com/ConfusedGamz/Cultivation** (private, SHA-256, branch `main`). No gameplay development has started yet — everything in the repo is the verified transferred foundation plus build/export tooling.

## Completed work (verified)

- **Transfer integrity:** all files hash-match `Verification.txt` (re-checked before every commit batch this session).
- **Windows preview rebuild:** `Build.ps1` → `100 seeds passed. Resumed road encounters: 43` (matches handoff record).
- **Godot 4.5.1 host verification** (handoff §8 task, done in throwaway copies, never modifying game files): headless import/build 0 errors; 9/9 in-engine C# harness (world gen, cultivation math, save/load incl. RNG state, gather, travel, encounter continue, chronicle modal, 1200×760 screenshot); OS-level real-cursor click test incl. resize stretch-mapping; pixel parity vs Windows render (0 mismatches); .NET 9 determinism identical to Framework 4.8 (seeded `System.Random` is portable across hosts).
- **Windows export:** export templates (mono 4.5.1) installed to `%APPDATA%\Godot\export_templates\4.5.1.stable.mono\`; `Cultivation/export_presets.cfg` ("Windows Desktop" preset) + `Cultivation/Cultivation.sln` (required for C# exports — the transfer had csproj but no sln; without it the export silently omits all C# code) committed; headless export 0 errors/warnings; exported exe smoke-tested (launches, responsive, titled "Cultivation"). Output: `Cultivation/build/windows/` (gitignored, reproducible).
- **Version control:** local repo at `C:\Users\confu\Cultivation` → GitHub `ConfusedGamz/Cultivation`. Credential for git push stored in Windows Credential Manager. Godot `.uid` files committed per Godot guidance.
- **`AGENTS.md`** adopted (development philosophy/stewardship rules) — this session, owner-provided.
- **Migration cleanup (2026-12-20):** legacy transfer artifacts removed (`Cultivation-Handoff.md`, `Start-Here.txt`, `Verification.txt`, `Preview.png`); the authoritative design content survives verbatim in `DESIGN.md` (§1–§5); all removed files remain retrievable from git history.

## Verification vs. implementation (important distinctions)

- **Verified by automated tests:** sim math, determinism, save/load, input mapping, render parity, export pipeline, exported-exe launch.
- **NOT verified / needs human eyes:** Godot host font metrics vs preview (Segoe UI/Georgia vs `ThemeDB.FallbackFont`) — text overflow/wrapping differences unconfirmed; live playtest feel (no recorded feedback yet).
- Known cosmetic quirk: editor-run game window briefly has an empty title (exported exe is fine — it is titled "Cultivation").

## Established decisions (summary only — see `DESIGN.md`)

Authoritative: Godot 4.5.1 standalone desktop; 2D interface-driven presentation; activity+duration time model (travel = distance/speed rounded up); world gen at save start, undiscovered areas develop; calculated randomness via eligibility rolls; shared tier ladder for all cultivation methods; potentials largely innate with elemental/demonic/heavenly aspects. Priority order: 1(t) character strategy + life simulation, 2 narrative simulation, 3 exploration, 4 institution management (optional). Prototype placeholders currently standing in for many of these (fixed Reed Ferry start, Metal potential 45–90, Iron Thread only, 7 fixed sites, 3 hardcoded individuals, courier favor with no downstream effect, etc.) are provisional examples, not design decisions — the README's "Prototype boundaries" section catalogues their current state.

## Open questions (owner's call, not the agent's)

- **Next gameplay milestone direction is undecided.** Candidate directions were discussed (character creation; second tier/bottleneck; autonomous NPC choices; favor consequences) but **no decision is established** — do not treat any of them as chosen.
- DESIGN.md §5 deferred design areas (heavenly/demonic overlay, rhythm/QTE practice, combat/failure/endings, method creation rules, succession, institution automation, art direction, production scope).
- Whether the GitHub repo should become public (currently private).

## Blockers

- None. (Historical, resolved: GitHub auth now via stored PAT credential; export templates installed.)

## Development context / conventions

- Game code changes go in shared `World.cs`/`View.cs` (both hosts inherit). Never modify creative content (names, values, mechanics) without owner approval.
- Determinism guard-rail: `Checks.cs` 100-seed harness (both runtimes produce identical results — preserve this).
- Verification culture: claims of "works" require actually running something; prefer in-engine or OS-level tests for host behavior.
- Repo hygiene: `.godot/`, `build/`, `bin/obj`, `*.exe` ignored; commit messages describe verified state; never commit secrets.
- Machine: Windows, Godot editor at `C:\Users\confu\Godot\Godot_v4.5.1-stable_mono_win64\`, .NET SDK 9 installed, git 2.47.1. Canonical working copy: `C:\Users\confu\Cultivation`.
