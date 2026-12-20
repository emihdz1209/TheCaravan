# Campaign workshop

Open **The Caravan → Campaign workshop** in Unity. This tool runs in the Editor. The demo and its save remain on Day 1. The workshop can run before the team has written all the encounters.

The [current rehearsal](REHEARSAL.md) supplies all scheduled days. Trial orders and postal portraits are applied in memory and reported separately. Validate again with approved profiles, effects and payments before release. The example reports at the bottom predate the staged schedules.

## Bring in a future day

1. Choose a day or either Day 10 schedule. Select **Export blank day JSON** and save the file outside Assets. The template uses the ordered roster from [the calendar](../Assets/_TheCaravan/Data/CaravanTenDays.json) and the opening day's timer and market settings. Blank dialogue, art and potion fields need author input.
2. Follow the [Day 1 example](../Assets/_TheCaravan/Data/Resources/CaravanDayOne.json). Keep stable day and visit IDs. Include the request, an exact valid potion name, at least one dialogue line, all five reactions, prices, a forest background and newspaper entries ending with an unconditional fallback. Add a profile override when a character has no default or uses a new form. See [cast and condition authoring](ARCHITECTURE.md).
3. Select **Preview day JSON**. Read the target path and the proposed contents. Fix errors in the source and preview it again. Preview only reads the draft. **Validate campaign** returns to checking the saved schedules.
4. **Import approved preview** rechecks the preview and asks before writing to the selected staged path under `Assets/_TheCaravan/Data/`. Replacing an earlier draft keeps its Unity metadata and creates a backup under `Library/CaravanDrafts`. The backup path appears on success. Keep approved files in source control because Unity can recreate Library.
5. Run **The Caravan → Validate campaign** on the active DayOne scene to check its live bindings. The workshop checks available textures by name. A texture on disk still needs a scene binding for release.

The workshop imports future day JSON only. The existing [character CSV](../Assets/_TheCaravan/Data/Resources/CaravanCharacters.csv), [profiles](../Assets/_TheCaravan/Data/Resources/CaravanProfiles.json) and [workbook adapter](../Tools/import_recipes.py) remain the sources for identities, illustrations and formulas. The importer cannot write to the opening day, a live Resources file or the calendar. Follow the [full release steps](ARCHITECTURE.md#ten-day-campaign) when the approved content is ready.

## Read the validation report

- **ERROR** blocks staging and simulation. Examples include invalid field spelling or type, missing reactions, duplicate visits, missing portraits, impossible orders, inconsistent schedules, contradictory conditions, a premature loyalty requirement or an unreachable headline.
- **CHECK** indicates incomplete evidence. An unfinished earlier day might supply a missing flag. Recheck after staging that day.
- The validator works forward through scheduled visits and examines the two finales separately. It gives every eligible earlier visit the benefit of every possible outcome. It tests whether required flags can coexist when each order has at most one result. This search covers up to 12 distinct required flags per condition with known prior schedules. It also compares possible visits with loyalty thresholds, finds missing prerequisites and checks earlier unconditional articles.
- An upper bound below a threshold proves that route impossible under the current calendar. Meeting the bound does not guarantee a route. The analysis allows independent choices that could conflict in play. It defers gold and customer-count bounds until all schedules are authored. The simulator's rare-visit list shows observed counts, not impossibility.

## Simulate journeys

Choose a strategy, journey count from 1 to 10,000, and a seed. **Run simulation** uses the game’s schedule, clock, brewing, service, relationship and settlement code in memory. The same seed and inputs replay the same draws. Stop early to keep completed journeys or export the report as text.

Missing schedules use their planned cast and the opening flower order in memory. Estimated regulars pay 25 and estimated lore characters pay the selected 50–125 amount, initially 75. These days have no extra random orders, tips, fines or new story flags. They are counted separately on the report. A malformed existing day blocks simulation. None of these estimates are imported. **Finite stock** models no restocking and counts orders declined for lack of ingredients.

| Strategy | Behavior |
|---|---|
| Beginner | 35% wrong, 60% slow success, 5% fast success |
| Expert | Correct and fast for every available customer |
| Completionist | Tries one new formula before each order and delivers slowly |
| Profit | Declines if base price plus possible tip is below 25, otherwise fast |
| Ethical | Declines registered villains and serves the others slowly |
| Dark Magician | Prioritizes speed for villains and serves others slowly |
| Random | 20% refusal, 30% wrong, 25% slow success, 25% fast success |

Slow attempts use 80% of the timer. Actual grades follow each order’s speed threshold and perfect Element rules. A shortage can replace any attempted delivery with a refusal. Earnings are the net change in gold before the bank payment. Declined payments exclude tips and downstream consequences. Daily traffic is averaged over journeys that reached that day.

See [seeded example reports](evidence/workshop-samples.txt). Treat comparisons as sensitivity tests of the assumed orders and prices. Re-run them with approved content before changing the economy.
