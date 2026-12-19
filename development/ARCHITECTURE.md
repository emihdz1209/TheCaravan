# The Caravan · Milestone 1

Open `Assets/_TheCaravan/Scenes/DayOne.unity`. The scene still provides the painted stage, audio, input and story screens. Its counter, brewery and journal share one journey. A new journey starts with the Elf and ends at the following morning’s paper.

## Working with the cast and story

Both JSON files live in [Data/Resources](../Assets/_TheCaravan/Data/Resources). Keep IDs stable across edits. The game uses them in saved journeys.

| To change | Edit |
|---|---|
| Name, voice, sprites or size | [CaravanCampaign.json](../Assets/_TheCaravan/Data/Resources/CaravanCampaign.json) → `characters` |
| Time of day, dialogue, request, price or rewards | [CaravanDayOne.json](../Assets/_TheCaravan/Data/Resources/CaravanDayOne.json) → `customers` |
| Which customer comes next | Visit order and optional `when` conditions in the day file |
| Newspaper headline, story or illustration | Ordered `news` entries in the day file |
| Formula source | [Workbook importer](../Tools/import_recipes.py) and its override file option. Preserve row IDs for journal entries. |

### Add or adjust a character

1. Put the original textures under `Assets/_TheCaravan/Art`. Give each texture a unique filename across that tree. Keys use the exact name without the extension. Save any open scene changes and use **The Caravan → Create or refresh Day One scene** to bind new art.
2. Copy one character record in the campaign file. Give it a permanent `id`, display `name` and one of the existing reaction sound sets (`male` or `female`). Set `introduction`, `request`, `correct`, `refused` and `failed` in `portrait`. Wrong deliveries, failed brews and timeouts share the last pose. Multiple poses can reference one illustration.
3. Set `x` and `y` from the top left of the 1920 × 1080 stage. `width` and `height` define the box. The image keeps its proportions and sways from the bottom. The drawing order stays forest, curtain, visitor, Prof. Glossaric, counter, then controls.
4. Copy a visit record in the day file. Use a unique visit `id` for that day and set `characterId` to the character’s permanent ID. Keep the same character ID for return visits. Set the forest `background`, dialogue and five reactions. `acceptedEffect` uses the exact name of a valid potion. Set `requireTemporary` only when the order requires extraction.
5. Open DayOne and run **The Caravan → Validate campaign**. Check the pose, text wrapping and receipt in Play Mode. The validator checks references and basic content structure. It cannot evaluate the composition of an illustration or the reachability of every story path.

### Connect a choice to a branch

The elderly woman’s successful order records a fact. The paper uses the same fact to choose its lead story.

```json
"consequences": [
  { "outcome": "correct", "flags": ["thumbelina.born"] }
]
```

```json
"when": { "all": ["thumbelina.born"] }
```

- Use one consequence per outcome. The supported outcomes are `correct`, `wrong`, `failed`, `refused` and `timeout`. A consequence may also set `reward` for a named receipt item such as the Satyr’s hair. The day’s existing price, refund, fine, and tip rules still determine coins.
- Facts persist for the journey. A condition passes when every flag in `all` is present and every flag in `none` is absent. Either list can be omitted. Spelling and case must match.
- Keep the opening visit unconditional. After a reaction the game scans forward to the next eligible unsettled visit. Use complementary conditions for mutually exclusive visits. If several visits qualify, the player sees each in order. Skipped visits do not count on the ledger.
- The paper selects the first matching article. Keep an unconditional article last. The original empty flowerpot story is the fallback for Day 1.

## Code boundaries

| Responsibility | Owner |
|---|---|
| Load resource names and validate art bindings | `CaravanContent`, `CaravanSceneAuthoring` |
| Construct the Unity journey and select the save path | `CaravanModel`, `CaravanSaveStore` |
| Route player commands and checkpoint changes | `CaravanSession` |
| Validate definitions and create fresh state | `CaravanCampaign` |
| Dialogue, eligible visits, timer and first brewery lesson | `CaravanVisitFlow`, `CaravanLesson` |
| Workbook lookup, portions, stock and discoveries | `CaravanRecipes`, `CaravanWorkbench`, `CaravanInventory` |
| Delivery evaluation, settlement, rewards and flags | `CaravanOrders` |
| Draw the stage, animate sprites, play audio and dispatch input | `CaravanGame` and its Unity components |

The [domain assembly](../Assets/_TheCaravan/Scripts/Domain) has no engine references. Pass a campaign, a fresh or restored state and the lesson length to `CaravanSession`. An optional checkpoint callback lets the host persist completed commands. Without the callback the same rules run entirely in memory. Views read state and issue commands through the session.

The save file retains the existing `caravan-day1-v1.json` filename. Version 3 identifies the current day and visit by ID and stores character IDs on receipts. Continue migrates earlier versions in memory and writes the new format at the next checkpoint. A valid backup can restore an invalid primary. Keep old IDs and workbook row meanings intact, or add a save migration when changing them. Reordering preserves the active ID and avoids replaying settled visits. New visits inserted before the active one are skipped for that journey.

If a checkpoint cannot be written, the active game keeps the newest complete snapshot in memory and retries every half second. A delay longer than one second displays a notice. Keep the player open until the notice disappears. Closing during an unresolved write can lose progress since the last successful checkpoint.

## Milestone 2

Optional `perfectRows` on a visit lists valid workbook rows with an Element that satisfy this specific order exceptionally well. Each must still satisfy any temporary requirement. The other path to Incredible service is brewing a correct potion before the speed cutoff, inclusive. The receipt keeps its original outcome for story flags and a separate grade for future relationships. Version 4 saves also retain the brew’s speed credit and the infinite stock toggle.

The campaign lists day resources in order. Only the opening day is playable. Advancing across days, relationship scores, generated customers and endings remain future work.
