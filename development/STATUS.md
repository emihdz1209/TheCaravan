# Day 1 prototype

The playable entry point is `Assets/_TheCaravan/Scenes/DayOne.unity`. The original SampleScene is retained. The scene binds supplied artwork and creates its two service views, menus and book through uGUI. The model owns the active order, its clock, inventory, journal, settlements, and save checkpoint. The screens share that model.

| Milestone | Result |
|---|---|
| Baseline and source recovery | Baseline 3aed2ff, reference recovery ca6cffc. |
| Illustrated shell | Painted menu and bank notice, arrival, navigation, responsive 16:9 stage, Credits and Continue. |
| Recipe system | Reproducible workbook import, 288 rows, dry/crush/extract, inventory, click and drag selection, free experiments, bottled results and journal. |
| Day 1 | Elf, clockmaker Satyr and elderly woman. Each has dialogue, a distinct request, settlement and reaction. |
| Consequence | End-of-day ledger, optional restock, two newspaper branches and local save recovery. |
| Architecture | The [authoring guide](ARCHITECTURE.md) covers the engine-independent rules, campaign definitions, save adapter and Unity presentation. |
| Milestone 2 | Four service grades, customer-specific Element alternatives and saved infinite stock mode, enabled by default. |
| Milestone 3 | CSV registry, five portrait profiles, four regular order templates, configurable traffic and persistent schedules. |
| Milestone 4 | People met, persistent lore relationships, return rules, loyalty, villain reputation and conditional visits and headlines. The elderly woman is the first playable lore contact. Automated scenarios exercise later visits. |
| Milestone 5 | Ten-day progression, normal and dark Day 10 schedules, four endings, separate saves and an Editor content check. Only Day 1 ships in the demo. |
| Milestone 6 | [Campaign workshop](WORKSHOP.md) for future day imports, narrative checks and repeatable simulations. All tools are Editor-only. |
| Milestone 7 | [Ten-day Editor rehearsal](REHEARSAL.md), 60 staged positions across both final schedules, conditional newspapers, royal decree, second request and four earned endings. |
| Verification | See TESTS.md and the captured Game views under evidence. |

The slice ends at the Day 2 newspaper. The opening uses the supplied Donkey illustration. The game includes music, ambient sound and interaction cues. The newspaper uses a supplied customer pose. Days 2–10 are playable in the dedicated rehearsal with 21 postal identities and 20 distinct trial order bindings. Final art and writing approval remain outstanding.

Playtest defaults in CaravanDayOne.json are 35 starting gold, four of each material in limited mode, two gold per restock, a 60-second service window, and a five-gold fast-service tip for the scripted Elf or Satyr with at least 30 seconds remaining. The book pauses the service clock. The elderly woman's reward is 50 gold with no tip. Zero to two additional visitors each offer 25 gold. Cash effects are posted together when an encounter settles, with separate payment, refund, fine and tip entries.

