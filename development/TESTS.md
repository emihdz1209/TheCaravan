# Day 1 verification — 8 December 2026

## Build and environment

The official Unity Pipeline reported Editor **6000.4.4f1** at the existing project path. The scene built for **StandaloneWindows64**. Original Day 1 build ID `build_9793936fb395` reported **Succeeded**, 0 errors, 0 warnings, 368,885,034 bytes, and 82,334 ms. The local output is `Builds/Windows/The Caravan.exe`. Keep its data directory, DLLs and runtime directories together. The package is excluded from Git.

## Observed runs

| Handoff scenario | Evidence |
|---|---|
| A, K | New Game opened the painted arrival and original bank notice, then the counter. Verified in Editor Play Mode and the packaged player. The notice reads 1,250 principal, 150 interest, 1,400 total, ten days, caravan and donkey. Captures include the title, notice, counter and brewing room at 1280×720. |
| B | The Play Mode run navigated to the lab, journal and counter. The standalone run carried the Satyr's active order and bottled Youth back to the counter, then served it with the clock running. The model checks reloaded an accepted order and its bottle. |
| C, D | Dragon Tooth + Moss unlocked row 134. Play Mode delivered Growth to both the Elf and the woman. Model checks gave the Elf valid Healing, recorded row 146, posted the refund and rejected duplicate settlement. |
| E, F, G | Model checks brewed blank row 8 and explicit failure row 15 with no successful discovery. Row 6 resolved through Dry, row 16 through Crush. Extraction stacked with Dry and preserved the valid base result. Applying extraction to a failed mixture left it failed. Play Mode showed temporary Growth in the crucible. |
| H | The Play Mode UI brewed row 2 before welcoming any customer and opened the journal. Its discovery persisted through the final Continue. Model checks verified unchanged funds and served count for experiments. |
| I | Giving Growth to the woman showed “A daughter as small as a thumb.” A second Play Mode run refused all three visitors and showed “An empty flowerpot.” Both captures are in evidence. |
| J | The selected Play Mode route helped the Elf, declined the Satyr, helped the woman, restocked one item for two gold and continued to the positive newspaper with **113 gold**. The all-refusal route ended at 35. Model checks also exercised timeout, failed delivery, valid wrong delivery, reward items and double-click guards. |
| L | The final UI checks raycast each visible control at its centre, require the intended button to win the hit test and dispatch a pointer click. Compilation succeeded. The original Day 1 Editor console retained two messages from a timed-out **Unity Pipeline HTTP response** during screenshot capture. Both stacks end in the package's BasePipelineServer; the capture was repeated successfully. The packaged player's smoke-run log contained no error or exception. |

## Standalone restart

The release player was launched with a disposable `THE_CARAVAN_SAVE_DIRECTORY`. From New Game, the test declined the Elf, brewed and delivered Youth to the Satyr, and declined the woman. The ledger showed one visitor served and satisfied, zero coin earnings and 35 gold. The Satyr gave baby unicorn hair. The saved checkpoint recorded three distinct settlements, discovery 158, three Crystal Dew, three Pearl, and the unhelped newspaper flag. After the player was closed and launched again, Continue restored **An empty flowerpot**. The QA player was then closed.

## Reproduction

1. Run `python Tools/import_recipes.py --output <scratch-file>` and compare against the checked-in JSON. Verification produced identical SHA-256 digests, 288 unique keys, 145 named rows, 79 explicit failures and 64 blanks. Five paired result names differed as documented.
2. In Unity choose **The Caravan → Verify Day 1 model**. The same checks are available through Pipeline script eval as `CaravanModelChecks.Run()`. They use disposable save files.
3. Open DayOne, select a 16:9 Game view, enter Play Mode and start from the title. Run `development/VerifyDayOneUI.cs` through Pipeline script run, using the entry points `VerifyDayOneUI.Start`, `Processors`, `FilledTools`, `ClearTools`, `Counter`, `Request`, `TextFit`, `Brew`, `Finish`, then `Refusals` (all in the VerifyDayOneUI class). Run Finish before the Elf's service timer expires. The driver uses a temporary save path. Stop Play Mode afterward.

## Hands-on brewing and typography

Windows build `build_5360a3c4b2cf` succeeded with zero errors and zero warnings in 114.8 seconds. The build contains both SIL Open Font License notices in its StreamingAssets folder.

- In Play Mode a virtual mouse drove Unity's Input System through the normal EventSystem. Hovering the Effect button and Caterpillar icon animated their artwork while their centre hit points remained stationary. An off-target drop left the workbench empty.
- Dragged raw Caterpillar into the cauldron, Bone into the extractor, and Feather into the dryer. Dragging both tool outputs into the cauldron brewed temporary Wings (row 6). Sending Caterpillar through the mortar and adding raw Pearl brewed Cloak Object (row 16).
- All three tools held independent outputs simultaneously across save/load. Occupied-tool and conflicting-preparation checks preserved the original portions. A migrated version-one save with an unfinished dry and temporary recipe produced the original result.
- The click-only route still served the Elf and woman, bought one ingredient, and restored the positive paper with 113 gold. Refusing all three visitors restored the alternate paper with 35 gold.
- The 1280×720 Game view rendered every character of all 33 authored dialogue and reaction strings inside the dialogue text rectangle. Minimum rendered body size in that check was 15 pixels. Inspected the long Elf paragraph on the painted parchment and all three labeled product sprites in their collection trays.

## Day 1 audio, 10 December 2026

- The sound bank references 40 of the 53 supplied audio clips. Longer alternatives and cues for later narrative events remain in the source library. Music and ambience have separate looping sources and retain their playback positions when controls redraw.
- The Unity CLI drove a temporary save from the title through the Day 2 newspaper in Play Mode. It observed advancing audio samples for both music tracks, forest and fire ambience, hover and dialogue, the donkey and debt notice, an ingredient drag into the dryer, all three tools, cauldron drops, brewing, discovery, bottling, the journal, the service warning, the Elf’s reaction, refusal, coins received and spent, and the newspaper.
- The Day 1 playthrough reached the ledger after delivering temporary Growth to the Elf and declining the other two requests. The console reported zero errors and warnings.
- Windows build `build_46dce4a92b76` succeeded with zero errors and warnings. The build report lists all 40 referenced audio clips.

## Original guided Elf encounter, superseded 10 December 2026

- The model checks cover incomplete ingredients, failed and valid wrong brews, a single discovery and settlement, paid restock of depleted stock, a suitable potion made and reviewed before accepting, saving mid-lesson, Skip, legacy saves, and ordinary timing for later orders.
- The Play Mode driver completed the Elf lesson at 1280×720 through the real UI. It checked that the recipe page was empty before brewing, failed brewing added nothing, a wrong named brew earned its own entry, and the suitable brew opened its discovered entry. The clock stayed paused through the journal and handoff. The Satyr’s clock then ran normally, and the elderly woman’s order reused the discovery. A separate Skip run retained the selected ingredient and enabled the regular clock without paying or resolving the order.
- The Windows build `build_26170260c042` succeeded with zero errors and warnings. A mouse rehearsal in the packaged player reached the flower bloom in **86.8 seconds** from accepting the order, or **119.9 seconds** from welcoming the Elf including the authored dialogue. These elapsed times include tool interaction. The display stayed at 16:9 during the run.
- Closing and relaunching the Windows player with the same temporary save restored the Elf’s completed reaction, the Book’s closing line, and the original receipt. Continuing brought up the next visitor with 65 gold and one settlement. Neither player log contained an error or exception.
- For another rehearsal, launch the game and choose **New Game**. Use a separate save directory when retaining an existing journey.

Role, journal and delivery screenshots are under `development/evidence/tutorial-*.png`.

## First brewery visit, 10 December 2026

- The model suite passed the Day 1 recipe, customer and newspaper checks. It also tested entry before the Elf, skipping, backtracking, restoring a lesson page, loading the previous guided-order save format, and preserving a partially elapsed clock.
- At 1280×720, the Play Mode driver clicked through all 20 dialogue pages and checked the rendered scroll text for clipping. The background controls were disabled, the clock held its value, and the visible journal contained zero recipes. The final line appeared with the workbench already interactive.
- The player brewed, bottled and delivered to the Elf using the regular controls, served later customers, and reached the newspaper. A second first visit from the empty counter exercised Skip and then dragged ingredients through all three processors.
- Play Mode entry points in VerifyDayOneUI.cs are Start, TutorialBegin, TutorialOven, TutorialJournal, TutorialServe, TutorialContinueDay and TutorialSkip. The separate free-experiment path uses Start and Processors. Screenshots are in development/evidence/brewery-lesson-*.png.
- Windows build build_26f2372accd6 succeeded with zero errors and zero warnings. The final Editor console showed zero current errors and warnings. Pipeline history retained an earlier CaravanAudio.Update exception from before this change; it did not recur during either playthrough.

## Architecture milestone 1 · 20 December 2026

Verified in Unity 6000.4.4f1 using Unity CLI 1.4.0 and the connected Pipeline 1.0.1 Editor. All journeys used disposable save paths. The baseline at `d761662` passed the original model suite and brewery lesson through the newspaper. A real version 2 rehearsal save loaded after the refactor at the active Elf order with the brewery view, skipped tutorial, 35 gold and 13 stock entries.

| Check | Result |
|---|---|
| Compilation and dependencies | Recompile completed. The loaded `Caravan.Domain` assembly referenced only `netstandard`. |
| **The Caravan → Validate campaign** | Checked 98 scene texture bindings and the three authored visits. |
| **The Caravan → Verify Day 1 model** | Passed all 288 rows with and without extraction, 576 brews in total. The catalog retains 145 named and 143 failed rows. Also covered tool reservations, mutually exclusive preparation, wrong-potion discoveries, refunds, timeout, restocking, one-time payments, and both newspapers. |
| Save compatibility | Passed the old unbrewed mixture, legacy version 2 flags and receipts, active order, mid-lesson restore, corrupted primary with a usable backup, and locked staging file tests. The recovery test checked that the next write preserved the usable backup. |
| Content extension | A private fixture inserted a new guest and a conditional return visit, reversed recipe order, changed the visit order, and resumed the correct encounter by ID. Five visits produced two distinct Elf receipts. The blocked route produced three visits and the fallback story. Duplicate visit IDs were rejected. |
| `TutorialRoute` | The 1280 × 720 Game view displayed all 20 scroll lines plus the farewell. Controls and the order timer paused during reading. Back, journal preview, handoff, timed delivery, later orders, reuse of the discovery, newspaper and Skip passed. |
| `ServiceRoute` | Hover and real Input System drag checks passed for all processors. Three prepared outputs survived reload. All 33 dialogue and reaction strings fit, with 15 px the smallest rendered font. The mixed day with a purchase restored the positive story and 113 gold. Refusing every order produced the empty flowerpot story and 35 gold. Serving all three quickly gave 120 gold, the hair reward and the positive story. All three visitor layers, shadows, sway components and reaction poses were checked. |
| `Start` then `LockedSave` on Windows | Held the primary save open, advanced three times, observed the retry notice and released the file. The notice cleared and Continue data matched the latest dialogue position. |

During development an intermittent Windows sharing violation paused the Editor on `File.Replace`. After the retry fix, the deliberate lock test and both entire routes passed. Pipeline retained the original exception at cursor 1. The subsequent console query returned no new errors or warnings.

The Windows x64 build `build_f5f3a681fcbf` succeeded with zero errors and zero warnings. The packaged data contains `Caravan.Domain.dll`, the cast manifest, the Day 1 schedule, both story flags and the recipe catalog. Gameplay was exercised in Unity Play Mode. The packaged player was checked for these files and data. The final live Editor console reported zero errors and warnings.

Unity CLI workflow references used for these checks include `playmode-verification-loop.md` and `build-run-test.md`.

For repeatable UI checks, open DayOne in a fresh Play Mode session per route. Use the connected Editor’s `script run` command with `development/VerifyDayOneUI.cs` and entry point `VerifyDayOneUI.TutorialRoute` or `VerifyDayOneUI.ServiceRoute`. For the Windows lock test, invoke `VerifyDayOneUI.Start` followed by `VerifyDayOneUI.LockedSave` in one additional session. Exit Play Mode after each run.

## Milestone 2 · 20 December 2026

Unity 6000.4.4f1 compiled successfully and validated 98 artwork bindings and three Day 1 visits. The Editor model checks passed all four grades, the 30-second boundary, late delivery of a fast brew, an untimed pre-brew, a perfect Element alternative, mismatched duration, unrelated and failed potions, refusal and timeout. Both stock modes, zero-stock brewing, mode persistence, 576 formula checks, legacy saves and recovery passed. No new console errors or warnings. Play Mode and Windows packaging were skipped for this change.

## Milestone 3 · 20 December 2026

Unity CLI 1.4.0 drove the connected Unity 6000.4.4f1 Editor using isolated saves. Workflow references included `integration-advanced.md`, `playmode-verification-loop.md` and `build-run-test.md`.

- **Validate campaign** found 24 character definitions, five profiles, four regular orders, 98 artwork bindings and three authored visits. Compilation completed with no errors.
- **Verify Day 1 model** passed the existing 576 brewing cases and the new registry and scheduling checks. Across 128 seeded draws the suite observed all three counts and all four orders. A separate test day drew seven guests across two insertion points. The suite resumed each generated order with its timer, checked single 25-gold payments, no regular story flags, the final lore visit, and ten distinct receipts. It rejected an inverted range, unknown orders and a lore character in the random pool. A version 4 fixture retained the original schedule.
- **RegularRoute** used the title’s Continue button to restore the portrait and riddle orders. All five deliveries completed with correctly layered, animated portraits, a hair reward, 170 gold and the positive paper.
- **ServiceRoute** exercised the processors and stock toggle. All 65 scheduled and pooled dialogue, request and reaction strings fit the 1280 × 720 scroll. The smallest rendered font was 15 px. The purchase route restored 113 gold. Three refusals ended at 35 gold. A separate four-delivery journey earned a final balance of 145 gold.
- **TutorialRoute** checked the paused lesson, scroll fit, journal, timer release, Skip and later visits. The first automation connection closed during script reload. Waiting for Play Mode readiness allowed the checks to complete with no new console errors or warnings.

To repeat, start a fresh Play Mode session for each route and run the corresponding static method in `development/VerifyDayOneUI.cs` via Pipeline. The five-visitor fixture uses a temporary file and leaves the production random source untouched.

Windows x64 build `build_bd60e99233ad` succeeded with zero errors and zero warnings. Checked the packaged resources for the registry, visual profiles, traveller pose IDs, order templates and day configuration. Playtesting took place in the Editor. The Editor was returned to Edit Mode, with no new errors since the baseline console cursor.

## Milestone 4 · Relationships

Unity 6000.4.4f1 compiled the changes. Campaign validation resolved 98 art bindings, 24 characters, five profiles, four regular orders and three scheduled visits. Run **The Caravan → Verify Day 1 model** for the regression checks and additional schedules built in memory.

- Repeated visits across two profiles counted once per receipt. Three Good plus one Incredible fell short of loyalty. Four Good or two Incredible qualified. Five distinct loyal villains enabled the dark visit. Refusing a loyal villain and reloading during the reaction reduced the count to four, skipped the return and selected the alternate headline.
- Simulated visits checked Thumbelina’s prerequisite, all four Oz contacts before Dorothy, a wrong delivery, timeout, an ineligible opening visit and reloading an empty later day. The shipped story still ends at the morning paper.
- In fresh Play Mode sessions with disposable saves, **RegularRoute** and **PeopleRoute** restored two extra orders, served all five visitors and finished with 170 gold. Only the elderly woman appeared in the ledger. Continue restored the portrait and Incredible grade. [Game view at 1280 × 720](evidence/people-met.png)
- **ServiceRoute** passed drag and drop, workspace restore, 65 dialogue and reaction strings, the shop, both newspapers and both return states. A purchase left 113 gold, four refusals left 35 gold and four successes left 145 gold. **TutorialRoute** passed all 21 lines, paused clock, discovery reuse, later timers and Skip.
- Windows x64 build `build_e62edd856fc7` succeeded with zero errors and zero warnings. The packaged resources contain the CSV prerequisites, Dorothy’s four IDs, loyalty configuration and birth flag. Gameplay was exercised in the Editor. The standalone build was inspected without launching it.

## Milestone 5 · Ten days and separate demo

Unity 6000.4.4f1 compiled the changes. The campaign validator resolved 98 art bindings, 24 characters, five profiles and four regular requests. **The Caravan → Check ten-day content** found Day 1 complete, ten future day files outstanding across the two finales and 21 characters needing profiles.

- **Verify Day 1 model** passed the existing regressions and the private ten-day simulations. A saved newspaper opened the next day exactly once. Daily totals reset, a second-day random order appeared and gold, finite stock, flags, discoveries, tutorial state and relationships persisted. Reloading both Day 10 variants kept the selected schedule. Dorothy appeared with all four required contacts.
- Twenty Poor results plus a refusal allowed play. The next Poor result took precedence even with 1,800 gold. Dark reputation with 1,399 gold yielded Tramp. With 1,400 it yielded Dark Magician and zero remaining. Normal reputation with 1,425 yielded Magician and 25 remaining. Reloading each ending and issuing further commands left the outcome and balance unchanged.
- In separate Play Mode sessions, **CampaignRoute** opened Day 2 and displayed each ending from disposable Editor fixtures. [Dark Magician test capture](evidence/campaign-ending-test.png). **RegularRoute** checked that the demo newspaper offered no further day and finished at 170 gold. **ServiceRoute** passed both papers, 65 strings, brewing, purchases and refusals. **TutorialRoute** passed all 21 lines and timer checks.
- Windows x64 demo build `build_434b90bc752c` succeeded with zero errors and warnings. The packaged resources contained the demo selection and Day 1. The full calendar, Day 2 and dark finale keys and ending text were absent. The standalone executable was not playtested. The Editor returned to the previously paused newspaper and the original save hash was unchanged.

## Milestone 6 · Campaign workshop

Unity 6000.4.4f1 compiled the Editor scripts. The workshop opened with a valid report and no new console errors or warnings. Run **The Caravan → Verify campaign workshop** to repeat the isolated checks.

- Tested template creation, valid preview, scratch-file staging, replacement and recovery of the previous contents. No real day file was imported. The opening day target, duplicate JSON properties, incorrect field names and types were rejected.
- Tested duplicate visit IDs, absent art, missing reactions, invalid effects, unknown flag sources, early loyalty, mutually exclusive outcomes, conflicting relationships and an impossible villain threshold. The reference calendar allows at most six loyal villains by Day 9. Each has three opportunities.
- Verified deterministic seed replay and finite stock shortages across seven strategies. [Four sample reports](evidence/workshop-samples.txt) each cover 1,000 journeys at seed 42 with infinite stock. The ten unauthored schedules use estimated orders and 75-gold lore payments. These samples exercise the rules and do not predict player outcomes.
- Campaign validation and all model checks passed. **RegularRoute** completed five deliveries, restored the two randomized orders and reached the demo newspaper with 170 gold and no next-day control. The original paused newspaper was restored. Exiting Play Mode triggered the existing version 5 to 6 autosave migration. A field comparison with the backup confirmed identical gameplay data.
- All new code is under `Scripts/Editor`. No change to the live manifest, scenes, artwork or player build was required.

## Milestone 7 · Staged ten-day campaign

Unity 6000.4.4f1 compiled the changes. The existing model and workshop checks passed. **The Caravan → Verify staged campaign** reached all four outcomes in 185 transactions across four fresh journeys with no balance overrides. It also checked the 21st Poor service, the Queen's saved second request, the Prince's unpaid order, the Huntsman’s payment and refund, Dorothy’s eligibility and saved endings.

- The Editor menu launched the labeled rehearsal title. [Day 2 order by post](evidence/rehearsal-letter.png). Both UI tests used isolated temporary files with the real staged schedules and trial bindings. Run each from a fresh Play session via `development/VerifyDayOneUI.cs`.
- **DarkRehearsal** completed 58 visits and paid the debt with 1,925 gold left. The staged request, reaction and article body text fit the available boxes at 1280 × 720. A second run with an extra passerby completed 59 visits with 1,950 gold remaining.
- **NormalRehearsal** declined villains, exercised the royal decree and finished with 48 visits and 300 gold remaining. Both routes reached Dorothy and resumed through the newspaper and final screen.
- **RegularRoute** and **ServiceRoute** checked the Day 1 boundary, repeatable orders, 65 strings, brewing, both newspaper branches and the original ledger. [Seven simulation reports](evidence/rehearsal-samples.txt) compare the staged schedules under different strategies.
- Windows demo build `build_72d346a5edfe` succeeded with zero errors and warnings. Packaged resources contained the demo selection and Day 1. Checks for the full calendar, overlay, Day 2 and dark schedule, Huntsman, Prince and Dorothy visit IDs were negative. The player package was inspected without launching it. The original newspaper was restored in paused Play Mode.
