# The Caravan · Campaign architecture

Open `Assets/_TheCaravan/Scenes/DayOne.unity`. The scene still provides the painted stage, audio, input and story screens. Its counter, brewery and journal share one journey. A new journey starts with the Elf and ends at the following morning’s paper.

## Working with the cast and story

The [campaign manifest](../Assets/_TheCaravan/Data/Resources/CaravanCampaign.json) names the cast, profiles, regular orders and day resources. Keep IDs stable across edits. The game uses them in saved journeys.

| To change | Edit |
|---|---|
| Character name, identity, regular or lore classification | [CaravanCharacters.csv](../Assets/_TheCaravan/Data/Resources/CaravanCharacters.csv) |
| Portrait artwork, voice and placement | [CaravanProfiles.json](../Assets/_TheCaravan/Data/Resources/CaravanProfiles.json) → `profiles` |
| Random requests and reactions | [CaravanRegularOrders.json](../Assets/_TheCaravan/Data/Resources/CaravanRegularOrders.json) → `orders` |
| Daily range, possible orders and insertion points | [CaravanDayOne.json](../Assets/_TheCaravan/Data/Resources/CaravanDayOne.json) → `regularPool` |
| Time of day, dialogue, request, price or rewards | [CaravanDayOne.json](../Assets/_TheCaravan/Data/Resources/CaravanDayOne.json) → `customers` |
| Which customer comes next | Visit order and optional `when` conditions in the day file |
| Newspaper headline, story or illustration | Ordered `news` entries in the day file |
| Formula source | [Workbook importer](../Tools/import_recipes.py) and its override file option. Preserve row IDs for journal entries. |

### Add or adjust a character

1. Put the original textures under `Assets/_TheCaravan/Art`. Give each texture a unique filename across that tree. Keys use the exact name without the extension. Save any open scene changes and use **The Caravan → Create or refresh Day One scene** to bind new art.
2. In the UTF-8 CSV, use one row per character with `id,name,kind,profileId,villain,requiresSatisfied`. Use `regular` or `lore` for kind. Regulars always use `false` and an empty final column. A blank profile reserves a character for later. In the profiles file, give the profile a matching ID, a reaction sound set (`male` or `female`), and keys for `introduction`, `request`, `correct`, `refused` and `failed`. Wrong deliveries, failed brews and timeouts share the last pose. Multiple poses can reference one illustration.
3. Set `x` and `y` from the top left of the 1920 × 1080 stage. `width` and `height` define the box. The image keeps its proportions and sways from the bottom. The drawing order stays forest, curtain, visitor, Prof. Glossaric, counter, then controls.
4. Copy a visit record in the day file. Use a unique visit `id` for that day and set `characterId` to the character’s permanent ID. Keep the same character ID for return visits. An optional visit `profileId` selects another appearance, so Pinocchio could have puppet and donkey profiles while sharing one identity. Set the forest `background`, dialogue and five reactions. `acceptedEffect` uses the exact name of a valid potion. Set `requireTemporary` only when the order requires extraction.
5. Open DayOne and run **The Caravan → Validate campaign**. Check the pose, text wrapping and receipt in Play Mode. The validator checks references and basic content structure. It cannot evaluate the composition of an illustration or the reachability of every story path.

### Configure regular traffic

Day 1 keeps the scripted gardener, clockmaker and elderly woman. This block in the day file adds zero, one or two passersby with equal probability between the clockmaker and the woman.

```json
"regularPool": {
  "min": 0,
  "max": 2,
  "afterVisits": ["satyr"],
  "orders": ["thorn", "riddle", "encore", "portrait"]
}
```

- The inclusive range counts extra visitors. Set both values to zero to disable draws or both to the same positive number for a fixed count. For a busier day try `min` 2 and `max` 4.
- Each entry in `afterVisits` names a scheduled visit ID. Each guest draws an insertion point from this list. The position remains available even if its scripted visitor is skipped by a story condition. Scheduled visits keep their relative order.
- Copy a template from the regular orders file, assign a unique order ID and add that ID to the day’s `orders`. Only regular characters with a usable profile qualify. Successful random orders pay 25 gold. No tips, fines, story conditions or consequences apply to these templates. Scripted visits keep their own terms.
- Each draw removes that order from the pool until all options have been used. Consecutive guests at the same insertion point use different characters when possible. Keep the `regular-` visit prefix reserved for the scheduler.
- Version 5 saves record the selected order IDs, insertion points and generated visit IDs when a journey begins. Continue restores them. Edits to ranges and eligible lists affect new journeys. Retain referenced templates and anchor IDs for existing saves. Versions 1–4 resume with the three original visits.

### Connect a choice to a branch

The elderly woman’s successful order records a fact. The paper uses the same fact to choose its lead story.

```json
"consequences": [
  { "outcome": "correct", "flags": ["thumbelina.born"] }
]
```

```json
"when": { "all": ["thumbelina.born"], "satisfied": ["lady"] }
```

- Use one consequence per outcome. The supported outcomes are `correct`, `wrong`, `failed`, `refused` and `timeout`. A consequence may also set `reward` for a named receipt item such as the Satyr’s hair. The day’s existing price, refund, fine, and tip rules still determine coins.
- Facts persist for the journey. A condition passes when every flag in `all` is present and every flag in `none` is absent. Either list can be omitted. Spelling and case must match.
- Keep the Day 1 Elf first for the tutorial. On opening and after each reaction the game scans forward to the next eligible unsettled visit. If several visits qualify, the player sees each in order. Skipped visits do not count on the ledger. With no eligible visitors the day goes straight to its summary.
- The paper selects the first matching article. Keep an unconditional article last. The original empty flowerpot story is the fallback for Day 1.

### Schedule a returning lore character

Copy the original visit, assign a fresh visit ID and keep the same `characterId`. The new visit can use a different pose set, request or price. The character must still be eligible when the slot is reached. A character who received Poor service or a refusal never returns in that journey. Their final reaction still plays. A scheduled regular may reappear regardless of past service.

Use the CSV for prerequisites common to **every** appearance. For example, the last column on Dorothy’s row contains `lion|tin-man|scarecrow|wizard-of-oz`. Each must have received Good or Incredible service and remain in good standing. Thumbelina requires `lady`. Registering a character alone never schedules them.

Use `when` on an individual visit or newspaper article for a particular scene. Every supplied condition must pass, including each ID within a list.

| Condition | Example | When it passes |
|---|---|---|
| Satisfied | `"satisfied": ["lady"]` | At least one success and no Poor or Refused result |
| Loyal | `"loyal": ["toad"]` | A loyalty threshold has been reached and the relationship is still open |
| Lost | `"lost": ["huntsman"]` | The Huntsman received Poor service or a refusal. Give this scene to another visitor. |
| Reputation | `"reputation": "dark"` | At least five distinct villains are currently loyal. Use `"normal"` for fewer. |

The campaign manifest’s `loyalty` object sets the counts. Four Good visits or two Incredible visits qualify. Three Good and one Incredible fall short. The CSV’s `villain` column marks which loyal people count toward dark reputation. Conditions use the current history each time a slot is checked. To keep a branch fixed after a specific decision, record a story flag in that decision's consequences.

The **People met** page uses the latest visit's profile for each lore identity. Version 5 saves already store the full history. Changing thresholds or villain classifications also affects existing journeys on load. Keep the CSV as shared authoring data. Player progress belongs in the local save.

## Code boundaries

| Responsibility | Owner |
|---|---|
| Load resource names and validate art bindings | `CaravanContent`, `CaravanSceneAuthoring` |
| Construct the Unity journey and select the save path | `CaravanModel`, `CaravanSaveStore` |
| Route player commands and checkpoint changes | `CaravanSession` |
| Validate definitions and create fresh state | `CaravanCampaign` |
| Resolve character identities and visual profiles | `CaravanRegistry` |
| Derive lore history, return eligibility, loyalty and story conditions | `CaravanRelationships` |
| Draw guests and merge them into scheduled visits | `CaravanRegularPool`, `CaravanCampaign.Schedule` |
| Dialogue, eligible visits, timer and first brewery lesson | `CaravanVisitFlow`, `CaravanLesson` |
| Workbook lookup, portions, stock and discoveries | `CaravanRecipes`, `CaravanWorkbench`, `CaravanInventory` |
| Delivery evaluation, settlement, rewards and flags | `CaravanOrders` |
| Draw the stage, animate sprites, play audio and dispatch input | `CaravanGame` and its Unity components |

The [domain assembly](../Assets/_TheCaravan/Scripts/Domain) has no engine references. Pass a campaign, a fresh or restored state and the lesson length to `CaravanSession`. An optional checkpoint callback lets the host persist completed commands. Without the callback the same rules run entirely in memory. Views read state and issue commands through the session.

The save file retains the existing `caravan-day1-v1.json` filename. Version 3 identifies the current day and visit by ID and stores character IDs on receipts. Continue migrates earlier versions in memory and writes the new format at the next checkpoint. A valid backup can restore an invalid primary. Keep old IDs and workbook row meanings intact, or add a save migration when changing them. Reordering preserves the active ID and avoids replaying settled visits. New visits inserted before the active one are skipped for that journey.

If a checkpoint cannot be written, the active game keeps the newest complete snapshot in memory and retries every half second. A delay longer than one second displays a notice. Keep the player open until the notice disappears. Closing during an unresolved write can lose progress since the last successful checkpoint.

## Milestone 2

Optional `perfectRows` on a visit lists valid workbook rows with an Element that satisfy this specific order exceptionally well. Each must still satisfy any temporary requirement. The other path to Incredible service is brewing a correct potion before the speed cutoff, inclusive. The receipt keeps its original outcome for story flags and a separate grade for future relationships. Version 4 saves also retain the brew’s speed credit and the infinite stock toggle.

## Ten-day campaign

The [Editor rehearsal](REHEARSAL.md) loads staged schedules through `CaravanDrafts` and applies `CaravanRehearsal.json` in memory. It binds the resulting campaign and save store to a fresh title in that Play session only. Ordinary Play and exported players retain the demo manifest. Replace unresolved effects and prices, add missing profiles and approve the draft writing before using the full release steps.

An optional `secondRequest` permits one reconsideration after declining an encounter. That first choice saves the follow-up without issuing a receipt. Setting `compulsory` removes further refusal and waives the fee and tip after a decree. The Queen has a follow-up, while only the Prince has a decree.

The active [manifest](../Assets/_TheCaravan/Data/Resources/CaravanCampaign.json) has `"mode": "demo"` and loads exactly one day. The morning paper has no next-day button. The session also rejects progression commands in the demo. The [ten-day calendar](../Assets/_TheCaravan/Data/CaravanTenDays.json) lives outside Resources. It describes the scheduled cast, the alternate finale, ending rules and provisional closing text. No simulated orders are shipped.

### Prepare a day without changing the demo

Use the [Campaign workshop](WORKSHOP.md) to export a template, preview proposed changes, validate dependencies and import the draft. The manual file workflow below uses the same schema.

1. Read the calendar row. Its `resource` gives the filename without the extension. Its `roster` lists the scheduled character IDs in order, including conditional returns. Random passersby are additional.
2. Stage the new file in `Assets/_TheCaravan/Data` beside the calendar. For example, start `CaravanDay02.json` from [the existing day schema](../Assets/_TheCaravan/Data/Resources/CaravanDayOne.json). Assign a stable, unique day ID and number 2. Provide a distinct visit ID per encounter, profiles, approved orders and dialogue, shop settings and newspaper entries. Update the roster if the writers change the order. Both finales use number 10 with distinct day IDs.
3. Use the [relationship conditions](#schedule-a-returning-lore-character) for individual branches. A scheduled lore character still needs to qualify. Use a different visit profile for Pinocchio’s donkey appearance while retaining the same character ID.
4. Run **The Caravan → Check ten-day content** in Unity. It checks staged days against the calendar, registry, recipes and orders. Eleven files cover ten days because Day 10 has two versions. The check reports missing profiles and schedules. Complete the illustrated scenes and verify each branch separately.
5. For the future full release only, move the calendar and approved day files with their metadata into `Assets/_TheCaravan/Data/Resources` in Unity. Keep the existing Day 1 file there. Set the manifest’s `mode` to `full` and run **The Caravan → Validate campaign** with DayOne open to verify the scene bindings. Missing full content fails validation. Keep the demo version on `demo` with the future data outside Resources.

### Progress and save rules

- Day 1 includes the opening tutorial and counts toward the ten days. Days 1–9 close at the ledger. In the full game the following newspaper offers **Open Day N**. Opening a new day saves the chosen schedule and first eligible visit together. A day without eligible visitors opens its ledger.
- Gold, inventory mode and quantities, prepared materials, bottles, discoveries, flags, tutorial status and service history persist. Daily sales, purchases, served and satisfied counts, dialogue, timer and speed credit reset. Only the first day supplies starting gold and stock. Random orders are drawn once per journey and restored by ID.
- After Day 9, five currently loyal villains select `CaravanDay10Dark`. Otherwise the game opens `CaravanDay10`. A later change in loyalty can affect the ending while the selected schedule stays fixed.
- Version 6 uses `caravan-day1-v1.json` for the demo and `caravan-campaign.json` for full play. Versions 1–5 still load in the demo. A mode marker guards against mixing files. Continue restores the exact day, receipt, newspaper or final page without another charge.

### Endings in priority order

| Stars | Ending | Trigger |
|---|---|---|
| 0 | Scammer | The 21st Poor result across all visitors ends play after that reaction. Refusal never counts. |
| 1 | Tramp | The final ledger has less than 1,400 gold. The bank repossesses the caravan and Donkey. |
| 2 | Dark Magician | The debt is covered and at least five villains are still loyal at settlement. |
| 3 | Magician | The debt is covered and fewer than five villains are loyal at settlement. |

On Day 10 **Meet the bank** settles the ending directly from the closing ledger. Only paid endings deduct the debt, exactly once. The calendar owns `poorLimit`, `debt` and the four ending texts. The manifest owns loyalty thresholds. Keep the bank notice consistent with any future edits.
