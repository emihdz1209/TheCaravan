# Day 1 prototype

The playable entry point is `Assets/_TheCaravan/Scenes/DayOne.unity`. The original SampleScene is retained. The scene binds supplied artwork and creates its two service views, menus and book through uGUI. The model owns the active order, its clock, inventory, journal, settlements, and save checkpoint. The screens share that model.

| Milestone | Result |
|---|---|
| Baseline and source recovery | Baseline 3aed2ff, reference recovery ca6cffc. |
| Illustrated shell | Painted menu and bank notice, arrival, navigation, responsive 16:9 stage, Credits and Continue. |
| Recipe system | Reproducible workbook import, 288 rows, dry/crush/extract, inventory, click and drag selection, free experiments, bottled results and journal. |
| Day 1 | Elf, clockmaker Satyr and elderly woman. Each has dialogue, a distinct request, settlement and reaction. |
| Consequence | End-of-day ledger, optional restock, two newspaper branches and local save recovery. |
| Verification | See TESTS.md and the captured Game views under evidence. |

The slice ends at the Day 2 newspaper. The remaining days, ending balance, dedicated donkey art, original sound and a bespoke newspaper illustration remain future work. No audio track is supplied. The opening uses the wagon, the book and narration for the donkey. The newspaper uses a supplied customer pose.

Playtest defaults in CaravanDayOne.json are 35 starting gold, four of each material, two gold per restock, a 60-second service window, and a five-gold fast-service tip for the Elf or Satyr with at least 30 seconds remaining. The book pauses the service clock. The elderly woman's reward is 50 gold with no tip. Cash effects are posted together when an encounter settles, with separate payment, refund, fine and tip entries.

