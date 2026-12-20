# The Caravan

Open `Assets/_TheCaravan/Scenes/DayOne.unity` in Unity **6000.4.4f1** and press Play, or launch `Builds/Windows/The Caravan.exe` with its companion files alongside it.

Choose **New Game** to meet the talking book and read Papa Bear's notice. At the counter, welcome a visitor or open the brewing room to experiment. Each brew needs an Effect and a Target from the cupboard. An Element is optional.

Drag a raw ingredient straight into the cauldron, or drop it on the dryer, mortar, or extractor first. Pick up the dried ingredient, powder, or extract from the tool and drop it into the cauldron. You can also click an ingredient and then its destination. Brew, bottle, return to the counter, and decide whether to give the potion. The book records named formulas as soon as you make them. Between customers, experiments take as long as you like.

**Infinite stock** starts on. Switch it off in the brewery cupboard to use finite quantities and unlock the evening market. The game remembers your choice. Receipts show Poor, Refused, Good or Incredible service. A correct potion brewed in the first 30 seconds or a perfect Element match earns Incredible service.

New journeys have the three scripted visitors plus zero to two random passersby before the elderly woman. Each successful extra order pays 25 gold. Complete or refuse all visits to reach the ledger. **Continue** resumes the latest checkpoint with the same orders. The game saves under Unity's local persistent data directory. For QA, setting `THE_CARAVAN_SAVE_DIRECTORY` on the player process redirects saves to a separate folder.

On the first visit to the brewing room, the talking Book walks through the ingredient shelves, oven, mortar, extractor, and journal. Use **Next** and **Back** to read at your own pace. **Back to the table** finishes the lesson and **Skip tutorial** dismisses it early. An accepted order's clock pauses while the Book speaks and resumes when you regain control. Continue restores the line you were reading.

Open **People met** on the evening ledger or the next morning’s paper to see the lore characters you’ve served or turned away. Each page shows their latest reaction, service grade, visit counts and whether they may return. Day 1 introduces the elderly woman. Regulars stay out of this record.

## Content and verification

**Ten-day Editor rehearsal** — With DayOne open in Edit Mode choose **The Caravan → Play ten-day rehearsal**. Check the title for the rehearsal label. Stop Play Mode to return to the Day 1 demo. The [rehearsal guide](development/REHEARSAL.md) covers the separate save, outstanding artwork, trial formulas and balance findings.

Open **The Caravan → Campaign workshop** in Unity to preview and stage future day JSON, check story conditions and simulate up to 10,000 journeys at a time. The [workshop guide](development/WORKSHOP.md) explains the checks, estimated orders and seven strategies.

The playable **demo** ends at the Day 2 morning paper. The [ten-day plan](Assets/_TheCaravan/Data/CaravanTenDays.json) stays outside Resources. In Unity, **The Caravan → Check ten-day content** lists the schedules and character profiles still needed. See [campaign authoring](development/ARCHITECTURE.md#ten-day-campaign) for the future release workflow and ending rules.

- [Architecture and authoring guide](development/ARCHITECTURE.md) covers character art, regular traffic, returning visitors, story conditions and save compatibility. Use **The Caravan → Validate campaign** with DayOne open to check references.
- In [Data/Resources](Assets/_TheCaravan/Data/Resources), edit `CaravanCharacters.csv` for the cast, `CaravanProfiles.json` for poses, placement and voices, and `CaravanRegularOrders.json` for random requests.
- `CaravanDayOne.json` holds scripted visits, timing, prices, rewards and stock settings. Set `regularPool.min` and `regularPool.max` to control extra visitors on new journeys.
- `Tools/import_recipes.py` converts the December workbook into the runtime recipe catalog. Run `python Tools/import_recipes.py` from the repository root. The optional `--overrides` accepts separately approved result-name changes by workbook row.
- `Assets/_TheCaravan/Scenes/DayOne.unity` references the original textures. The Editor menu **The Caravan → Create or refresh Day One scene** refreshes those bindings.
- `development/DECISIONS.md`, `development/TESTS.md` and `development/STATUS.md` contain source decisions, verification evidence and scope.

