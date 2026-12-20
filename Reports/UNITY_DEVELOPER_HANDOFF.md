# The Caravan • Unity developer handoff

This is the working handoff after milestone 7. The last implementation commit is `5a61af5`. The accompanying project notes are at `7ffe550`. This documentation pass changes no game files.

## Start here

1. Read [the project instructions](../AGENTS.md), [the original handoff](../THE_CARAVAN_HANDOFF.md) and [startup notes](../START_CODEX.md). Follow the source review instructions there. Use the [current source manifest](SOURCE_MANIFEST.md) for paths, priorities and changes since that handoff.
2. Read [decisions](../development/DECISIONS.md), [architecture](../development/ARCHITECTURE.md), [workshop](../development/WORKSHOP.md) and [rehearsal](../development/REHEARSAL.md). The [mechanics report](01-Game-Mechanics.docx) explains the player experience. The [architecture proposal](02-Modular-Architecture.docx) includes possible future tools. Those proposals still need approval.
3. Work in the existing project at `C:\Users\emili\Unity Projects\TheCaravan`. Use Unity **6000.4.4f1** with Universal 2D. The checked-in [version](../ProjectSettings/ProjectVersion.txt) supersedes the earlier 6.3 note. Open [DayOne](../Assets/_TheCaravan/Scenes/DayOne.unity). Keep the original scene, art, audio, workbook, import settings and Unity metadata.
4. Check `git status -sb` and the active Editor before editing. The previous session left the newspaper paused in Play Mode. Confirm the current state first. Preserve the user's unsaved edits and recovery material. Do not refresh the generated scene, stop an active session or overwrite saves just to inspect content. Keep unrelated changes out of commits.

## Keep the two experiences separate

| Entry | Expected result | Save |
|---|---|---|
| Ordinary Play or Windows demo | The Elf, Satyr, zero to two extra passersby, elderly woman, evening ledger and first morning paper. The demo ends there. | `caravan-day1-v1.json` under Unity's persistent data folder |
| Edit Mode → The Caravan → Play ten-day rehearsal | The title identifies the rehearsal. Days 2–9 and one Day 10 route use the real game screens, trial orders and letters where portraits are missing. | `Library/CaravanRehearsal/journey.json`, disposable when Library is rebuilt |
| Future full release | Reserved. Requires approved content, a separate build and regression checks. | `caravan-campaign.json` under the persistent data folder |

Leave [the shipped selector](../Assets/_TheCaravan/Data/Resources/CaravanCampaign.json) in `demo` mode. Keep the ten-day calendar, draft days and rehearsal substitutions outside Resources. The two Day 10 schedules are alternatives. Together with Days 2–9 they contain 60 positions, including three shared IDs across the two finales. A player sees just the visits they qualify for on their chosen route.

Use an isolated QA save folder for destructive tests. The save store reads `THE_CARAVAN_SAVE_DIRECTORY` from the Unity process environment. Setting it in a shell after the Editor has started does not redirect that Editor. Check the actual destination before choosing New Game. Preserve the main file and any backup or temporary save. Version 6 records visit history, the queue, choices, discoveries, stock, money and journey progress. Test old saves before changing identifiers or the save format.

## Follow a change through the game

All paths in this table are relative to [Assets/_TheCaravan](../Assets/_TheCaravan/).

| Change | Begin here | Keep stable |
|---|---|---|
| Character and relationships | `Data/Resources/CaravanCharacters.csv`, `Scripts/Domain/CaravanRegistry.cs` and `CaravanRelationships.cs` | One ID per person. The CSV defines identity and entry requirements. Each save holds that player's history. |
| Portrait and movement | `Data/Resources/CaravanProfiles.json`, `Scripts/CaravanGame.cs`, `CaravanSway.cs` and `CaravanAudio.cs` | One profile can serve several poses. A visit can override a default appearance. |
| Customer, price or story beat | Day file, `CaravanStory.cs`, `CaravanVisitFlow.cs` and `CaravanOrders.cs` in the domain | A visit has its own ID. Each day and visit pair settles once, including after Continue. |
| Random traffic | `CaravanRegularOrders.json`, the day's `regularPool` and `CaravanRegularPool.cs` | Draw once and keep the resulting queue. A regular never becomes a loyal villain. |
| Brewing and journal | `CaravanRecipes.json`, domain recipes, workbench, inventory, lesson and session classes | Keep workbook row numbers. Only a successful formula reveals its journal entry. |
| Campaign and endings | `Data/CaravanTenDays.json`, `Scripts/Domain/CaravanTenDays.cs` and `CaravanCampaign.cs` | Save the selected day and ending. Preserve decision order and charge the bank debt once. |
| Loading and display | `Scripts/CaravanContent.cs`, `CaravanModel.cs`, `CaravanSaveStore.cs`, `CaravanGame*.cs`, `CaravanPanels.cs` and `CaravanStations.cs` | Keep Unity and file access outside the plain C# domain. Use the same rules for the UI and the workshop. |

### Bring a new customer to the counter

1. Choose a stable character ID. Add a UTF-8 registry row with `id,name,kind,profileId,villain,requiresSatisfied`. Use `regular` or `lore`. Separate required satisfactory contacts with `|`. Leave an unavailable profile blank during rehearsal.
2. Add original art under `Art` with unique texture names. The five keys are `introduction`, `request`, `correct`, `refused` and `failed`. A wrong delivery, failed potion and timeout use the last pose. Configure the reaction voice and the top-left placement box in 1920 × 1080 coordinates. Check forest, curtain, visitor, Book, counter and controls in that order. Verify the shadow, sway and text in motion.
3. When new textures need binding, save and back up intended scene edits before using **The Caravan → Create or refresh Day One scene**. Review the resulting scene diff. For Pinocchio use one character ID, a puppet profile and a donkey override for both Day 10 variants.
4. Add the visit to the correct day and calendar. Check `characterId`, visit ID, reactions, term of payment, `acceptedEffect`, optional `perfectRows` and `requireTemporary`. Add any outcome flags. Put the most specific news entry first and a fallback last. Check both a journey that reaches the visit and one that skips it.
5. Run validation and the relevant playthroughs. Update [decisions](../development/DECISIONS.md) for any new assumption and [test evidence](../development/TESTS.md) for checks actually performed.

### Preserve these rules

- **Brewing.** One Target and one Effect are required. An Element is optional. Drying selects Additive, crushing selects Enchantment and both cannot apply together. Extraction on a different ingredient can accompany either preparation. It makes a valid brew temporary. A blank outcome stays Failed Potion. A valid wrong potion still teaches the journal. Default stock is infinite. Preserve finite stock as a playable option.
- **Time and service.** Pause during the first brewery lesson and journal reading. Day 1 allows 60 seconds. A correct brew within the first 30 seconds or the order's exact approved Element match can earn Incredible. Temporary requirements still apply. Evaluate speed when brewing and tips at delivery. A refusal is neutral for complaints. Wrong delivery, failed delivery and timeout are Poor. Apply each order’s specific terms including the Satyr's ingredient reward.
- **People.** Poor service or final refusal prevents later lore visits and removes loyalty. Four Good or two Incredible visits qualify separately. Six villains have three chances each before Day 10, so only the Incredible route can qualify them in time. The Stepsister arrives on the final day. Thumbelina requires her mother's success and the normal schedule. Dorothy requires the Wizard of Oz, Lion, Tin Man and Scarecrow on either route.
- **Second requests.** The Queen may ask again on Day 7. A Day 9 refusal of the Prince triggers a compulsory unpaid attempt, including zero tip. Save the reconsideration state without counting another customer.
- **Endings.** Resolve Scammer after the reaction to the 21st Poor service. Five loyal villains at the transition from Day 9 select dark Day 10. At the bank, less than 1,400 gold gives Tramp. Otherwise pay once and check current loyalty again. Five or more gives Dark Magician, fewer gives Magician. A final-day loss of loyalty can change the ending.

## Verify in Unity

From the project root, use the connected official Unity CLI. Verify the returned project path and Editor state. If tools have changed, inspect `unity --help` and the available commands first.

```powershell
unity command editor status --format json
```

After code changes, use Edit Mode and check the final compile result and Console. Run the following checks with a clean compilation. They exercise the rules without requiring a player save.

```powershell
unity command script recompile --format json
unity command script recompile_status --format json
unity command script eval --format json -- --code 'return CaravanSceneAuthoring.ValidateCampaign();'
unity command script eval --format json -- --code 'return CaravanModelChecks.Run();'
unity command script eval --format json -- --code 'return CaravanWorkshopChecks.Run();'
unity command script eval --format json -- --code 'return CaravanModelChecks.CheckStaged();'
```

Use **The Caravan → Check ten-day content** for remaining production gaps. Open **Campaign workshop** to inspect schedules, reachable branches and simulated journeys. A route missing from a random sample may still be possible.

For UI checks, start a fresh DayOne Play session at the title for each [driver](../development/VerifyDayOneUI.cs) route. Example for the staged dark journey follows.

```powershell
unity command script run --timeout 210 --format json -- --file development/VerifyDayOneUI.cs --entry VerifyDayOneUI.DarkRehearsal
```

| Check | Evidence to collect |
|---|---|
| `TutorialRoute`, `ServiceRoute`, `RegularRoute` | Timer pauses and resumes. Processing, discovery, service feedback and queue recovery work. Ordinary Play ends at the first paper. |
| `NormalRehearsal`, `DarkRehearsal` | Check a missing portrait, conditional returns, a saved second request, final lineup and bank receipt. Record which ending actually appeared. |
| Rule boundaries | Compare 20 and 21 complaints, 1,399 and 1,400 coins, four and five loyal villains. Reload a reaction and an ending. Confirm no duplicate payment. |
| Release packaging | Inspect packaged resources and launch the Windows build separately. Ordinary New Game and Continue must both stay on Day 1. |

**Evidence boundary.** [Earlier tests](../development/TESTS.md) report all four staged outcomes, two UI journeys and a successful Windows demo build `build_72d346a5edfe`. The package was inspected without launching the executable. No fresh Unity compilation, playthrough or build was performed for these reports.

## Next review

Keep the 20 provisional order choices and their prices as agreed. Eleven return fees are trials. The [review sheet](../development/REHEARSAL.md) lists them. The Editor fills unresolved values in memory from [the rehearsal file](../Assets/_TheCaravan/Data/CaravanRehearsal.json). Do not silently promote Wisdom to Courage, confirm Dorothy's storm, or invent a heart creation formula.

A useful next step after approval is one fully illustrated Day 2 in rehearsal. Finish Fairy, Giant, Goblin and Huntsman, then test whether refusing the Huntsman removes Days 5 and 8. There are 21 people awaiting artwork and 22 profiles because Pinocchio changes form. The proposed portrait preview, story editing forms and ending editor are future work. Keep the public demo on Day 1 throughout.
