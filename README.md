# Cultivation • First playable
Run Build.ps1 in PowerShell to build the Windows Forms preview (CultivationPreview.exe) on Windows with .NET Framework 4.8. This unsigned preview uses Windows Forms to host the same C# simulation, layout, drawing commands and controls as the Godot project. It runs without the editor. It is not an exported Godot binary.

## Try a short run
1. Launch the preview. From the main menu choose **New Game** (or **Continue** to resume the autosave, **Load** to pick a specific save, **Options** for settings).
2. Cultivate seven days at Reed Ferry. Check your Qi and the three members of Pine Sect.
3. Select a question mark and choose Explore. The route estimate uses distance divided by travel speed, rounded up to days.
4. Compare the new site's Qi gain with the ferry. Cultivate for 30 days. Interruption is possible away from home. Choose Continue to complete the remaining days. Gathering always takes two days.
5. Open Chronicle (top bar) to inspect older developments. Use the top-bar **Menu** to **Save** (a new numbered save), **Load**, open **Options**, or return to the main menu. A new playthrough starts with an autosave, and autosave fires every minute during play for testing.

Saves are grouped by playthrough under %LOCALAPPDATA%\CultivationPreview\playthroughs\<n>\ (numbered folders with save-XX.xml and autosave.xml; count.txt tracks the next number). Godot uses the same layout under user://. A legacy world.xml is imported to playthrough 1/save-01 on first run.

## Version launcher
Build.ps1 also builds Launcher.exe, a small window for testing parallel versions. Each version is a git branch checked out in its own worktree under worktrees/ (gitignored). New version… asks for a name and a starting branch. Launch rebuilds that version's preview when its sources are newer than its exe, then starts it with its own window title and save slot (%LOCALAPPDATA%\CultivationPreview\<name>); main keeps the default title and slot. Remove selected deletes working copies only, branches are kept, and promoting a version to main is a normal merge. Launcher.exe --list prints versions and build state for scripts and agents.

## Godot project
Use Godot 4.5.1 .NET edition with .NET 9 SDK. Import Cultivation/project.godot, build the C# solution and run Main.tscn with F5. First build needs access to the Godot .NET packages. This host has been verified on Godot 4.5.1 .NET: headless import and build, in-engine checks, real-cursor input tests and pixel parity against the Windows render. A Windows Desktop export preset is included in export_presets.cfg; matching .NET export templates are required to export.

World.cs holds the serializable simulation. Store.cs manages playthroughs, saves, settings, and legacy import. View.cs handles shared drawing, input, and the screen flow (main menu, load browser, options, game). Main.cs connects these to Godot. Preview.cs is the separate Windows host. Checks.cs exercises 100 generated worlds, offscreen controls, and the save system. Run Build.ps1 from the extracted folder in PowerShell to rebuild the preview and run checks.

## Prototype boundaries
All names, art, encounter writing, rates and balance are temporary. Seven sites vary in layout, properties and identity within a fixed regional pattern. Unvisited site positions are visible. Only the first cultivation tier is represented, with a repeating stage counter every 100 Qi. Favor is recorded without further effects. Three people advance and sect membership changes weekly using simple rolls. No strategic NPC planning, lineage, succession, combat, method creation or higher breakthroughs yet. The small simulation steps through days and has not been scaled to centuries.
