# Version Launcher — design (2026-12-20)

## Intent

A small splash window that lists every in-development version of the game and launches any of
them with one click, so the owner can playtest parallel mechanic experiments by feel: pick a
version, play it, close it, pick another. It also gives the agent a single, stable way to
launch versions during development sessions.

Why now: the project is entering its design phase, where multiple variants of the same mechanic
will exist as branches and only playtesting can decide between them.

## Goals

- One-click launch of any version; stale versions rebuild automatically (seconds via in-box `csc.exe`).
- Side-by-side runs must be distinguishable and save-safe: each version gets its own window title and save slot.
- Versions are real git branches (git worktrees) so promotion is a normal merge and "pick and choose" stays native git.
- Owner workflow: launcher stays open while a version runs; coming back from the game, the list is right there.
- Zero new dependencies: built exactly like the preview (`csc.exe`, WinForms), one source file at repo root.

## Non-goals (per owner)

- No compare/diff button, no multi-select compare launching.
- Remove never deletes branches — only the working copy. Nothing is lost by tidying the list.
- No automatic running of the 100-seed harness on launch: variants intentionally change expected outcomes.
- Godot-host launching is out of scope for now; comparison happens on the Windows preview.

## Constraints

- Game code stays shared `World.cs`/`View.cs`; the launcher never contains game logic.
- `Build.ps1`'s existing checks (`Checks.cs`, 100 seeds) must stay green and untouched.
- The repo is the main worktree; experiment worktrees live under `worktrees/` (gitignored).

## Approaches considered

1. **CLI verbs over git worktrees** — same mechanics, but the owner explicitly prefers buttons.
2. **Folder of loose copies with a manifest** — no git lineage; "pick and choose" becomes manual file surgery.
3. **GUI launcher over git worktrees (chosen)** — buttons for the owner, real branches underneath, built with tools the project already uses.

## Decisions

- `Launcher.cs` at repo root; builds `Launcher.exe` via `Build.ps1` with the in-box Framework 4.8 compiler.
- Version list = `main` (repo root) + each `worktrees/<name>` directory that is a git worktree.
- New version: dialog with a name (validated `^[A-Za-z0-9][A-Za-z0-9_-]*$`) and a base branch
  (dropdown of existing branches); runs `git worktree add ... -b <name> <base>`.
- Launch: if the version's `CultivationPreview.exe` is older than its sources (or missing),
  rebuild it in its worktree, then start it with `CULTIVATION_LABEL=<name>` in its environment.
- `Preview.cs` reads `CULTIVATION_LABEL`: empty → exactly today's title and save location;
  set → title "Cultivation · <name>" and save slot `%LOCALAPPDATA%\CultivationPreview\<name>\world.xml`.
  The hardcoded UTF-8 bullet becomes the ASCII `\u2022` escape so the title renders correctly
  regardless of compiler codepage (this also fixes a latent mojibake under the ANSI default).
- A `--list` console mode (versions + staleness, one per line) exists for automated and
  agent-side verification, since GUI clicking cannot be verified headlessly.
- New test harness `work/launcher-checks.exe` (`LauncherChecks.cs`) exercises the version logic
  (list/create/remove/staleness, slot folders) against a scratch git repo in `work/launcher-test`.

## Left to the builder

- Visual polish of the splash (game palette: deep/jade/gold/paper) — owner may request tweaks after first use.
- The GUI itself is not headlessly testable; it ships verified by compile, `--list`, and a
  human first-run check that is reported as unverified until the owner confirms.
