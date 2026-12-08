# Day 1 verification — 8 December 2026

## Build and environment

The official Unity Pipeline reported Editor **6000.4.4f1** at the existing project path. The scene built for **StandaloneWindows64**. Final build ID `build_9793936fb395` reported **Succeeded**, 0 errors, 0 warnings, 368,885,034 bytes, and 82,334 ms. The local output is `Builds/Windows/The Caravan.exe`. Keep its data directory, DLLs and runtime directories together. The package is excluded from Git.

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
| L | The final UI checks raycast each visible control at its centre, require the intended button to win the hit test and dispatch a pointer click. Compilation succeeded. The final Editor console retained two messages from a timed-out **Unity Pipeline HTTP response** during screenshot capture. Both stacks end in the package's BasePipelineServer; the capture was repeated successfully. The packaged player's smoke-run log contained no error or exception. |

## Standalone restart

The release player was launched with a disposable `THE_CARAVAN_SAVE_DIRECTORY`. From New Game, the test declined the Elf, brewed and delivered Youth to the Satyr, and declined the woman. The ledger showed one visitor served and satisfied, zero coin earnings and 35 gold. The Satyr gave baby unicorn hair. The saved checkpoint recorded three distinct settlements, discovery 158, three Crystal Dew, three Pearl, and the unhelped newspaper flag. After the player was closed and launched again, Continue restored **An empty flowerpot**. The QA player was then closed.

## Reproduction

1. Run `python Tools/import_recipes.py --output <scratch-file>` and compare against the checked-in JSON. Verification produced identical SHA-256 digests, 288 unique keys, 145 named rows, 79 explicit failures and 64 blanks. Five paired result names differed as documented.
2. In Unity choose **The Caravan → Verify Day 1 model**. The same checks are available through Pipeline script eval as `CaravanModelChecks.Run()`. They use disposable save files.
3. Open DayOne, select a 16:9 Game view, enter Play Mode and start from the title. Run `development/VerifyDayOneUI.cs` through Pipeline script run, using the entry points `VerifyDayOneUI.Start`, `Counter`, `Brew`, `Finish`, then `Refusals` (all in the VerifyDayOneUI class). Run Finish before the Elf's service timer expires. The driver uses a temporary save path. Stop Play Mode afterward.

