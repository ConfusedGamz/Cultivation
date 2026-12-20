# Cultivation | Project handoff

19 December 2026 · First playable foundation · Working title

## Start here

The player directs an individual’s life in a Chinese-inspired xianxia/wuxia world. They choose how to spend decades, potentially much longer, cultivating, learning a trade, exploring, developing relationships and shaping groups. The world changes independently. Each save should tell a distinct history that can continue through another character. A solitary cultivator, a mortal and a sect founder are all valid lives.

The first playable tests one small part of that vision. A Windows preview runs the shared simulation and interface. **Godot is the selected engine. Its host is still unverified.** No player feedback on the build has been recorded. The owner has requested a transfer, with no further feature selected.

### Instructions to the incoming agent

The owner explicitly wants creative control. Preserve their intent across iterations. Help define parameters, identify tradeoffs and surface conflicts. Ask about consequential decisions in groups, avoid prolonged questioning about small details, and increase fidelity as the owner narrows the vision. Label proposals, examples and temporary implementation choices. Obtain direction before treating changes to the creative premise as settled. The owner has already chosen the platform, engine, presentation and general time model.

Read sections 1–4 for the owner's direction. Section 5 identifies possibilities and unresolved choices. Sections 6–8 describe actual code, verification and a suggested engineering starting point. If a value in the preview differs from the design, the preview is experimental.

## 1. Priority and experience

| Rank | Owner's priority | What it contributes |
|---|---|---|
| 1, tied | Character strategy and life simulation | Play as an individual and direct the groups or lineages they develop. Most decisions change the character or their surroundings, including relationships, assets and regions. |
| 2 | Narrative simulation | Authored encounters give a run its particular character. Earlier decisions shape the possibilities available now and later. |
| 3, close to 2 | Exploration | Discovery, luck, danger, opportunities, quests, journeys, territory, allies and enemies make runs differ. |
| 4 | Institution management | Substantial optional depth. Precise management should reward meticulous players. Automation should let others focus elsewhere. |

The owner's references indicate particular interests. Crusader Kings III informs optional continuation through another person. SPORE informs creating personal skills. Dwarf Fortress informs the chronicle and lasting consequences of a particular save. The 4X comparison concerns independent decisions by other actors. These are points of reference for an original game.

## 2. Lives, relationships and legacy

- Choose a preset background and origin. Suggested beginnings include sect upbringing, wilderness, bandits and a common villager or serf. The starting list is open.
- Cultivation has first priority. A complete mortal playthrough is a secondary requirement. A villager might lack a cultivation method. Farming, woodworking and trade illustrate possible pursuits. Mortals and those who organize their communities belong in the world.
- Pursue advancement alone, join an existing sect, learn or invent skills, create a family or sect, or develop a network of disciples, friends and associates. The character relationship web should support legacy. There is no compulsory institution or universally correct path.
- Bloodlines can transmit skills or special passive traits. Influence can also reach unrelated people, groups, professions and entire regions. Long-lived characters may witness new generations rise.
- Optionally continue in the same save as another individual, potentially a close relation or a specific chosen person. Eligibility, timing and control transfer remain open. The player can experience a single life without being forced into succession.
- Wealth, influence, reputation and territory management for both mortals and cultivators are under consideration. Depth is unsettled.

## 3. World, time and presentation

**Platform.** Standalone desktop application in Godot. The intended presentation is 2D and interface-driven. Use a world or regional map, a character interface and central panels for dialogue, decisions and exploration encounters. The owner wants to avoid 3D. No final visual style, map geometry or layout has been selected.

**Activities.** The player chooses a pursuit, invests time and sees personal and world outcomes. Some tasks have a preset duration. Others allow a duration choice, such as cultivation, training, skill or profession practice and carousing. A slider or preset list could work. Travel time derives from route distance divided by travel speed. Long activities can be interrupted while in progress. The simulation should accommodate decades. The exact time unit, update cadence and rounding are open.

**World generation.** Generate the world at the beginning of the save. Its undiscovered areas exist and develop before the player reaches them. Travel can target known destination activities or uncover the map. Random encounters and discoveries complement existing geography. Individuals generally vary between runs. Some named sects, heroes or villains might recur. The identity of those constants and how they recur remain open.

**Independent action.** People and groups should have access in principle to the same kinds of achievements as the player. They make decisions over elapsed time. Sects may expand, wage war, pursue dangerous cultivators, confront calamities, fall, be absorbed or arise anew. Individuals, groups and generations can become powerful without player involvement. The owner allows grouping, role tags and ethical dispositions to reduce computational work. Full daily decision trees for every inhabitant would be excessive.

**Calculated randomness.** Circumstances determine which prewritten events are eligible. An eligible event can still fail its roll. Decisions change future possibilities. A hostile sect member potentially offering a bounty was an illustration only. Interactions should leave consequences in the same persistent world. Simulation update order and the exact event implementation remain open.

## 4. Cultivation direction

**Potential and elements.** Spiritual potential is largely innate. Cultivation draws on elements associated with feng shui, alongside heavenly and demonic aspects. Their exact interaction remains open. An element can influence many areas of life, including mental practices, precision, weapons, Qi crafting, arrays and longevity. Water for mental techniques and metal for precision were examples. Benefits, drawbacks, combinations and affinities should matter.

Low potential permits attempts at slower progress. Extreme disadvantages can make progress practically negligible. A conversion or synergy method might mitigate the disadvantage. A rare interaction with a powerful individual, being, anomaly or chance event might change talent itself. The distinction matters when designing methods.

**Visibility.** Default to showing potentials on the character screen so players can plan. Optional immersion toggles could require appropriate sensory abilities or assessment by another cultivator to reveal information. Rerolling or randomizing potential during creation is under consideration.

**Practice.** Choose a method learned from someone, acquired through an event or manual, or created personally. A method has an elemental distribution, potentially a specialization or synergy such as Fire–Earth. Choose duration and provide resources proportional to it. Local Qi density, elemental suitability, scarcity, danger and interruptions can change the outcome.

**Progression.** All methods use the same tier ladder. Within a tier, stage counts, difficulty, resource demands, bottlenecks and ultimate potential can vary. Four versus eight stages of Qi Condensation was illustrative. Some paths may start quickly and stall, others progress steadily to a lower ceiling, and very difficult paths may reach exceptionally high. Cross-method stage equivalence is deliberately unresolved.

**Qi and longevity.** The owner describes Qi stored in meridians and the dantian, plus pure or true Qi as life force that can also supply power. Low tiers modestly extend mortal lifespan. High tiers can approach immunity to aging. The resource accounting is open. Advanced transitions may cause internal chaos, injuries, shattered meridians or death.

The owner supplied the following genre reference. Exact names, transformations and playable limits remain open.

| Reference tier | Intended sense of progression in the example |
|---|---|
| Qi Condensation | Circulate Qi while still mostly mortal |
| Foundation Establishment | Integrate Qi into the body, improve strength and longevity, exceed mundane limits |
| Core Formation / Golden Core | Form a core in the central dantian, with a major dangerous bottleneck |
| Nascent Soul | Extend beyond the body, project the soul and potentially survive bodily destruction |
| Soul / Deity Transformation | Begin fusing and transforming body and soul |
| Void Refinement | Refine essence and soul and deepen understanding of laws or Dao |
| Body Integration / Body Fusion | Deeply unify physical body and soul |
| Mahayana / Grand Ascension | Reach the peak of mortal-plane development |
| Tribulation Transcendence | Survive heavenly trials to ascend |
| Possible later tiers | Human, Earth, True or Golden Immortal and potentially higher ranks |

## 5. Decisions to preserve for later

Heavenly and demonic aspects might overlay elemental practices or become incompatible specialties. Rhythm or quick-time inputs during cultivation were explicitly deferred. Combat, failure and endings, method creation rules, succession mechanics, exact institutional automation and the final art direction remain undecided. Earlier suggestions for a world-generation order, prehistory and different levels of simulation detail are engineering options. No production scope, budget or release date was approved.

## 6. What is in the archive

The root contains the original eleven project files plus this handoff, a screenshot, a continuation prompt and a verification record. Extract the entire archive before running anything.

| File | Role |
|---|---|
| CultivationPreview.exe | Unsigned Windows Forms preview using .NET Framework. It runs without the Godot editor. |
| README.md | Original playtest and build notes |
| Cultivation/project.godot, Main.tscn, Main.cs | Godot application settings, Node2D scene, mouse input and drawing adapter |
| Cultivation/Cultivation.csproj | Godot.NET.Sdk 4.5.1 targeting net9.0 |
| Cultivation/World.cs | Generated sites, activity resolution, weekly updates, encounter state, history, XML persistence |
| Cultivation/View.cs | Shared 1200 × 760 interface, drawing operations, hit regions and modal screens |
| Preview.cs | Windows Forms host, scaling, drawing and mouse handling |
| Build.ps1, Checks.cs | Windows preview build and automated checks |
| Preview.png | Offscreen Windows preview render for test seed 32 |

### Play and verify

On Windows with .NET Framework 4.8, run CultivationPreview.exe. Cultivate for seven days, select an unknown marker and Explore. Compare Qi gains at the destination. Gather if short of provisions. Try a 30-day session. An interruption is possible. Save during a choice, continue, then load and compare the result. Open Chronicle to inspect history.

There is one manual slot per host. The preview writes to %LOCALAPPDATA%\\CultivationPreview\\world.xml and Godot uses user://world.xml. New World preserves the previous manual slot until Save overwrites it. Closing discards unsaved progress. The package includes no personal save. Test fixtures are regenerated by the checks.

### Current behavior and shortcuts

- Seven sites use jittered positions in a fixed pattern. Three start known. Unknown positions are visible. Names, rates and risks vary. The river and mountains are decoration. Direct travel ignores terrain. Distance is rounded up from half the screen distance. Default speed is 32 li/day.
- Every run begins at Reed Ferry with 45 provisions, Metal potential 45–90 and one displayed method, Iron Thread. This is a fixed example. There is no character creator or method selector.
- Practice options are 1, 7, 30 or 90 days. Each day costs one provision. Gathering yields 15 in two days. Daily gain uses integer division of (site rate × potential + 49) by 50. Every 100 Qi advances the displayed stage indefinitely in Qi Condensation. No higher tier or aging is implemented.
- Three named individuals gain random Qi weekly. Pine Sect membership changes by −1 to +3, with a floor of one. These rolls demonstrate elapsed time. There are no autonomous strategic choices yet.
- Travel may trigger a courier encounter. Giving three provisions adds one favor with no downstream effect yet. Practice outside the starting site can prompt a choice to end early for six provisions or continue. Rolls occur on nonfinal days. An activity may be interrupted repeatedly.
- World.Advance loops through days synchronously. It stores the current task, goal, days left, encounter, random state and history. XML saves preserve these values. No large-scale performance or save migration tests exist.
- The current build lacks lineage, relationships beyond the favor counter, professions, combat, skill creation, real faction politics, generational change, succession and institution management. All visual styling, stories, names, values and balance choices are provisional.

## 7. Rebuild and verification

Run `.\\Build.ps1` from the extracted root in Windows PowerShell. It uses the .NET Framework compiler under Framework64, rebuilds the preview executable and runs Checks.cs. Use a working copy to keep the distributed executable intact. Keep shared C# compatible with that compiler if maintaining both hosts.

The original build and the handoff rebuild both passed 100 seeds with 43 resumed road encounters. Checks cover seven days of safe cultivation, travel, discovery, days and food after a longer retreat, and selected saved state after continuing road encounters. An offscreen test clicks cultivation, save, gather and load. It does not validate every branch, a live window or the Godot adapter. See Verification.txt for hashes.

## 8. Suggested first engineering task

Verify the selected Godot host before expanding features. The original environment could not download Godot. Use Godot 4.5.1 .NET and a .NET 9 SDK with package restore available. Import Cultivation/project.godot, build the C# project and launch Main.tscn. Check input alignment after resizing, fonts and overflow, map travel, an interrupted action and save/load against the preview. Matching export templates are needed for a Godot Windows export. No exported Godot binary or successful Godot test is claimed.

Keep the Windows build as a comparison while validating Godot. Report technical fixes separately from creative choices. The next gameplay milestone belongs to the owner.
