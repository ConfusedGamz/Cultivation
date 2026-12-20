# Cultivation • First playable
Run Build.ps1 in PowerShell to build the Windows Forms preview (CultivationPreview.exe) on Windows with .NET Framework 4.8. This unsigned preview uses Windows Forms to host the same C# simulation, layout, drawing commands and controls as the Godot project. It runs without the editor. It is not an exported Godot binary.

## Try a short run
1. Cultivate seven days at Reed Ferry. Check your Qi and the three members of Pine Sect.
2. Select a question mark and choose Explore. The route estimate uses distance divided by travel speed, rounded up to days.
3. Compare the new site's Qi gain with the ferry. Cultivate for 30 days. Interruption is possible away from home. Choose Continue to complete the remaining days. Gathering always takes two days.
4. Open Chronicle to inspect older developments. Save manually before generating a new world. Load restores the saved world, including any pending choice. There is one slot. Closing the game discards unsaved progress.

The preview stores its slot in %LOCALAPPDATA%\CultivationPreview\world.xml. Godot uses user://world.xml separately.

## Version launcher
Build.ps1 also builds Launcher.exe, a small window for testing parallel versions. Each version is a git branch checked out in its own worktree under worktrees/ (gitignored). New version… asks for a name and a starting branch. Launch rebuilds that version's preview when its sources are newer than its exe, then starts it with its own window title and save slot (%LOCALAPPDATA%\CultivationPreview\<name>); main keeps the default title and slot. Remove selected deletes working copies only, branches are kept, and promoting a version to main is a normal merge. Launcher.exe --list prints versions and build state for scripts and agents.

## Godot project
Use Godot 4.5.1 .NET edition with .NET 9 SDK. Import Cultivation/project.godot, build the C# solution and run Main.tscn with F5. First build needs access to the Godot .NET packages. This host has been verified on Godot 4.5.1 .NET: headless import and build, in-engine checks, real-cursor input tests and pixel parity against the Windows render. A Windows Desktop export preset is included in export_presets.cfg; matching .NET export templates are required to export.

World.cs holds the serializable simulation. View.cs handles shared drawing and input. Main.cs connects these to Godot. Preview.cs is the separate Windows host. Checks.cs exercises 100 generated worlds and offscreen controls. Run Build.ps1 from the extracted folder in PowerShell to rebuild the preview and run checks.

## Prototype boundaries
All names, art, encounter writing, rates and balance are temporary. Seven sites vary in layout, properties and identity within a fixed regional pattern. Unvisited site positions are visible. Only the first cultivation tier is represented, with a repeating stage counter every 100 Qi. Favor is recorded without further effects. Three people advance and sect membership changes weekly using simple rolls. No strategic NPC planning, lineage, succession, combat, method creation or higher breakthroughs yet. The small simulation steps through days and has not been scaled to centuries.
