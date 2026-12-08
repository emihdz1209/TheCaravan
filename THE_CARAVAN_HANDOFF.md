# THE CARAVAN — Codex / Unity implementation handoff

**Prepared:** 8 December 2026  
**Purpose:** Implement a playable **Unity 6.3 LTS / Universal 2D** prototype using the team's actual design documents, recipe workbook, supplied art and UI references.  
**Status:** Implementation brief, **not** a claim that every rule or every ten-day story branch is finalized.  
**Developer authority:** The project team explicitly approves Codex development. The team wants the agent to inspect and reason from the actual files and assets rather than merely copy this summary.

---

## 0. START HERE — mandatory agent workflow

You are the **Unity prototype implementation agent** for *The Caravan*, an illustrated, choice-driven fantasy alchemy and shop-management game. Work in the Unity project the user has created. Do **not** create a second unrelated Unity project.

1. Read this handoff **fully** and read `AGENTS.md` if present.
2. Recursively inventory the actual Unity project, its imported assets, scripts, scenes, packages and Git status. If an asset, scene, or working mechanic already exists, assess and extend it; do not overwrite it casually.
3. Read the **original context materials** in `DesignReferences/`, not just this handoff. Inspect the **entire** main narrative document, **all five worksheets** of the December 6 Excel file, the reference images, and any additional assets provided in the workspace. The original sources contain dialogue, scene intentions, layout details and constraints not exhaustively repeated here.
4. Use the **official Unity agent plugin / Unity CLI / MCP integration actually installed**. Discover available commands rather than assuming a specific third-party MCP server. Work through the running Editor to create scenes, prefabs, inspect layouts, compile, run and test whenever possible.
5. Create `development/STATUS.md`, `development/DECISIONS.md`, `development/TESTS.md` and a small implementation task list. Record assumptions, especially where sources disagree. Implement a cohesive **Day 1 vertical slice** first.
6. Preserve source content and artistic intent. Prefer data-driven game rules, reusing assets, and testable progression. Do not claim a feature works until it has been verified in Unity.
7. Give short, clear progress updates and describe what was built, what was tested, what remains, and any design decisions that require human approval. Do not spend the whole session planning without producing an actual playable result.

**Autonomy rule:** Infer ordinary presentation and technical choices where context/assets support them (layout spacing, reasonable transitions, button highlights, dragging/selection affordances, animation timing, scrolling, responsive canvases, class structure). **Do not silently invent or redefine** canonical potion effects, character motivations, moral consequences, customer requirements, pricing/ending thresholds or an entirely new art direction. If an unresolved choice blocks work, implement a clearly tagged, reversible *prototype default* and record it.

**Git:** inspect state, use Unity `.gitignore`, keep `.meta` files alongside Unity assets, take a baseline commit before substantial changes, make small incremental commits, do not destructively reset or force-push.

---

## 1. Canonical sources and precedence

Review these paths in the supplied project starter pack (or equivalent original files located in the project workspace):

| Priority | Source | What to use it for |
|---|---|---|
| 1 | **This handoff's explicit `CONFIRMED` decisions** and latest team instructions | Overrides obsolete text in older documents |
| 2 | `DesignReferences/RecipeWorkbook/potion (updating 1206).xlsx` | **Current canonical** ingredient taxonomy, 288 combination rows, resulting effects, book layout notes, preparation-role glossary |
| 3 | `DesignReferences/UIConcepts/` and actual art files found in the Unity project | Screen layout, typography character, palette, actual sprites, layer order, affordances, visual continuity |
| 4 | `DesignReferences/Documents/The caravan MAIN DOC (1).pdf` | Opening story, 10-day schedule, characters, actual Day 1 dialogue, prices, outcomes, newspaper branches and endings, except superseded mechanics |
| 5 | `DesignReferences/Documents/Recepies.pdf`, `Ingredients.pdf`, `Mechanism.pdf`, `Copy of Ingredient & Recipe (update 1019).pdf` | **LEGACY only**: explain intended effects and older designs; never override new formulas |
| 6 | `DesignReferences/recipe_migration_review_legacy.md` if present | Historical audit / crosswalk **only**. Several items in it have since been resolved and are superseded by this handoff |

**Never use `potion_recipes.csv` from an earlier upload as the authority.** The correct December 6 Excel workbook supersedes it.

**Precedence when two documents conflict:** newest explicit team decision > current workbook for formulas > current visual assets for presentation > detailed narrative scene > older high-level narrative summary > legacy reference. Log each notable conflict and resolution.

**Asset-first requirement:** inspect image dimensions, transparency, slices, draw order, available fonts and texture formats. Reuse original illustrations wherever possible. Do not recreate the supplied title-screen artwork, debt parchment or reference layouts as generic stock Unity controls if supplied assets can be used. If a particular referenced asset is only a **concept drawing**, faithfully reconstruct its layout with Unity UI primitives and available art instead of embedding illegible handwritten sketch labels as final UI.

---

## 2. Game identity, story and player experience

### Pitch

*The Caravan* is a whimsical, somewhat dark fairy-tale alchemy/shop-management game with hands-on potion making and branching consequences. The player is an apprentice traveling with a precious donkey and a sarcastic talking magical book (the boss) in a portable caravan potion shop.

On arriving in Fairy Tale Land, they receive a **Golden Locks Bank** notice from **Papa Bear**: principal **1,250 Gold Coins** plus **150 interest** equals **1,400 Gold Coins due in ten in-game days**, or the caravan and donkey will be repossessed. Customers include ordinary elves, satyrs, goblins, fairies and giants, plus recognizable fairy-tale figures. Some lucrative orders may help villains hurt other people. Revenue, inventory management and moral choices shape outcomes and newspapers.

### Tone

Cozy storybook purple/teal fantasy visual style; playful absurdity and cheeky book/donkey humor; money stress and occasionally dark/ironic outcomes. Avoid a gritty RPG aesthetic or unrelated visual redesign.

### Design pillars

1. **Understand, prepare and discover magic:** consistent formulas; discovery rewards learning, not random luck.
2. **Skillful service:** tactile, efficient tasks inspired by *Papa's Pizzeria* and *Potion Craft*.
3. **Meaningful choices:** a potion can be mechanically valid yet morally wrong or not what a customer wanted.
4. **A persistent world:** newspapers, returning characters and conditional appearances refer back to previous service decisions.
5. **A ten-day debt challenge:** a stable day/economy core capable of later data expansion, but initially a one-day prototype.

Course grounding (design rationale, not extra features): **agency** through material vs formal constraints; **procedurality/procedural rhetoric** through the systems' economic/moral consequences; **cognitive enjoyment/eureka** through learned ingredient logic; **intrinsic/extrinsic motivation** via discovery vs coins/tips; **flow** through increasing manageable task difficulty; **empathy** through customer context; **if–then branching** and cause/effect newspapers. The game should *demonstrate*, not merely name, these principles.

### Inspirations and boundaries

- *Papa's Pizzeria*: order → hands-on preparation → feedback/tips → mastery.
- *Potion Craft*: learnable alchemy and experimentation.
- *Papers, Please*: constrained survival and moral consequences.
- *Good Pizza, Great Pizza*: recurring customers and day-to-day story flags.

Do not copy proprietary graphics, audio, characters' modern protected adaptations, gameplay code, or exact interfaces from these games. Reinterpret public-domain fairy-tale archetypes using original designs; avoid Disney-specific visual interpretations.

---

## 3. Target prototype and full-game separation

### MUST: complete vertical slice

- **16:9 illustrated main menu:** Continue, New Game, Credits. `Continue` should be disabled or explain unavailable save until a save exists.
- **Opening:** caravan/donkey/book arrival + readable Papa Bear's 1,400 Gold Coin / 10-day bank notice, using the supplied painted parchment reference.
- **Customer counter:** three Day 1 visitors, dialogue, accepted/refused service and final sell/give decision, current order, funds and timer where relevant.
- **Brewing station:** visual cauldron with ingredients, preparation actions, brew, bottle/serve; the same active-order and money state when returning to the counter. Allow **independent experiments with no active customer**.
- **Actual December 6 data-driven recipe resolution:** minimum Effect+Target and optional Element+preparation modifier. Named result vs Failed Potion; independent temporary-extraction status (details below).
- **Persistent recipe journal:** discovered named recipes recorded even if wrong for order; undiscovered recipes not supplied by the talking book.
- **Customer resolution:** correct / valid-but-wrong / failed / refused; clear reactions and accounting; significant story flags.
- **End of Day 1:** summary screen, basic ingredient restocking choice, and a follow-up newspaper view that changes based on the Thumbelina decision. It is acceptable for a one-day slice to enter a **preview of Day 2 news** rather than fully implement Day 2.
- **A working save/load strategy**, including story flags, balance, inventory and recipe discoveries.
- **Playable Windows/editor build** and simple automated/manual acceptance tests.

### LATER: full ten-day release

All 10 day schedules, ~40–50 customer appearances/conditional visits, complete fairy-tale storylines, all special illustrations/animated cutscenes, full shop balancing, Dorothy conditional visit, final Papa Bear ending calculator and multiple endings. Make the architecture extensible, **but do not fill unfinished dialogue or price tables by guessing.**

### Optional polish only if core loop already works

Audio, subtle UI animation, FX, extra character portraits, advanced brewing motion, more journal pages, richer cutscenes. Avoid unnecessary physics, character walking, free-roaming worlds, networking or monetization.

---

## 4. UI / art references and scene layout

The supplied image set comprises:

1. **`main_menu_reference.jpg`** (1599 × 899): forest-purple painterly background, hand-lettered *The Caravan* title, large lilac-bordered **Continue / New Game / Credits** buttons at left, teal/purple decorated wagon at right. This sets visual identity and target aspect ratio. Preserve as closely as available source assets allow.
2. **`bank_notice_reference.jpg`** (1599 × 899): scroll of parchment, heading **Golden locks bank**, body shows **1250 + 150 = 1400 coins**, **TEN (10) DAYS**, repossession of caravan **including donkey**, signature **Papa BEAR** with paw print. Forest background; readable text, not rendered so small that text is illegible.
3. **`customer_counter_concept.jpg`** (1106 × 715): counter scene; center customer portrait; **book** at left; **timer top**; right vertical UI/order/potion column; **dialogue along bottom**; products/money near counter; **button to move to cooking**; explicitly marked draw/layer order from background to customer to counter to foreground money/UI.
4. **`brewing_station_concept.jpg`** (902 × 563): second view of **same caravan counter UI**, cauldron and tool on left, ingredients at right, **timer top**, vertical order/potion column, dialogue along bottom, **button to return to caravan**.

**Implement this as two major views connected by transitions**. Menus, debt scroll, newspaper, end-of-day and journal can be panels or scenes at the agent's discretion. Maintain persistent state across them. The counter is a static interactive service tableau, **not** an explorable 3D space.

### Concrete default UI engineering

- Unity **Universal 2D URP** + **uGUI Canvas** + **TextMeshPro**, desktop mouse first.
- Canvas `Screen Space - Overlay`; reference resolution **1920×1080**, `CanvasScaler` scale-with-screen-size. Account for the 1599×899 menu art and proportionally narrower hand sketches. Keep anchors responsive.
- Prefer image/sprite-driven panels, nine-sliced frames and clear hover/selected feedback. Do not force pixel-art filters onto the painted style.
- Keep **dialogue readable**; use suitable locally available fonts or normal system-safe typefaces (do not distribute proprietary font files).
- The book is a character and opens the journal, but **does not divulge undiscoved recipes or supply formula hints**.
- Clearly show selected materials, optional element, applied preparation, temporary flag, brew result, current customer desired outcome and inventory availability.
- UI interactions must function and have meaningful button states; no purely decorative clickable-looking buttons.

### Source files vs concepts

If the original title screen or bank art is complete, use the actual visual assets. For the two handwritten sketches, recreate a proper in-game interface with supplied sprites and UI elements; do **not** present a photo of the sketch as the game scene.

---

## 5. Revised potion model — authoritative mechanics

### 5.1 Data source and 288 combinations

The workbook `potion (updating 1206).xlsx` contains five sheets:

- `original`: older abstract matrix (reference).
- **`potion_effect`**: result name, `Effect`, `Targets`, optional `Elements`, optional `Modifiers`, and `notes`. **Authoritative recipe-result naming**.
- **`potion_ingredient`**: same combinations mapped to *physical* materials and `Modifiers (p)` preparation labels. **Authoritative physical material mapping**, but see action-prep override below.
- **`Ingredients`**: glossary mapping Effects/Targets/Elements and **preparation actions**.
- **`Book design`**: two-page book layout: LEFT ingredient name/category, notes and automatic discovery text; RIGHT recipe name/ingredients/abstract effect.

Rows 2–289 define **288 combinations**: 4 Effects × 6 Targets × (no element or three element choices) × (no recipe modifier or two named recipe modifiers) = 288. The data currently includes **145 named results**, **79 explicitly `FAILED POTION`**, and **64 blank results**.

**CONFIRMED OVERRIDE: BOTH blank result and explicit FAILED POTION mean `Failed Potion`.** Thus 143 failing combinations total. There is no third `unknown` gameplay outcome in this workbook. `Undiscovered` in the journal means a **valid named potion not yet created by the player**, not an undecided data row.

Do **not** mistake a named result that the customer did not ask for as a failed brew. Separate (1) formula validity, (2) whether it meets customer's request, (3) craftsmanship/quality, (4) narrative ethics.

### 5.2 Physical material mappings

| Recipe category | Abstract role | Actual material |
|---|---|---|
| Effect | Transmutation | Caterpillar |
| Effect | Enhancement | Dragon Tooth |
| Effect | Restoration | Crystal Dew |
| Effect | Curse | Bat Wing |
| Target | Body | Bone |
| Target | Appearance | Pearl |
| Target | Mind | Rosemary |
| Target | Magic | Crystal |
| Target | Voice | Shell |
| Target | Nature | Moss |
| Element (optional) | Feather | Feather |
| Element (optional) | Nightshade | Nightshade |
| Element (optional) | Sunflower | Sunflower |

- A normal recipe always needs one **Effect** material and one **Target** material.
- A recipe may also use zero or one **Element** material (Feather, Nightshade, Sunflower).
- A recipe may also specify **one recipe-defining Modifier**, but **modifiers are preparation actions, not consumable fourth ingredients**. Older wording describing 'up to 4 ingredients' refers to up to four **recipe components/roles**; the active physical materials normally total 2–3, plus optional preparation.
- Prevent two Effects, two Targets, invalid repetitions, unlisted elements and missing mandatory components unless actual data later adds a justified rule.
- No reliance on random outcome selection: each supported formula produces its defined result. Timed actions can influence customer feedback/tips, but **do not randomly change the formula into unrelated magic**.

### 5.3 Preparation actions and temporary effects

**CONFIRMED latest team interpretation:** ingredients may be **dried**, **crushed/ground with a mortar**, or **distilled/extracted**. Modifiers are **preparation operations**, not independent inventory materials. The team's `Ingredients` worksheet contains these roles:

| Action / role | Proposed physical interaction | Mechanical meaning |
|---|---|---|
| `Additive` | **Dry** in dryer; material darkens | Workbook **recipe-defining modifier** (`potion_effect.Modifiers=Additive`) |
| `Enchantment` | **Crush/grind** with mortar | Workbook **recipe-defining modifier** (`Modifiers=Enchantment`) |
| `Temporary` | **Extraction/distillation**; produces liquid | Can make **any otherwise valid potion temporary** |

**IMPORTANT DISCREPANCY:** `potion_ingredient` column `Modifiers (p)` describes `Enchantment` as `Extract`, while `Ingredients` lists it as mortar/powder. Latest user says the **worksheet preparation description is correct**, and separately clarifies that extraction makes **any** potion temporary. Therefore implement **Enchantment as mortar/crush and Temporary as extraction**, treat the conflicting `Extract` label in the recipe row as obsolete/needs confirmation, and record this explicit resolution in `DECISIONS.md`. Keep the source workbook unchanged; implement mapping overrides in the importer/adapter.

**Independent duration rule:** The team says **any potion may be made temporary using extraction**. In the current workbook, `Temporary` is not a third listed recipe-lookup modifier; to avoid losing the 288-row matrix, resolve the base recipe first and apply `temporary=true` independently as a post/preparation property. In the prototype, treat the temporal effect as a recognized label/state; **do not invent a universal numerical duration or end-of-effect cutscene.** Log any assumption about how extraction combines with a recipe-defining dry/crush action, particularly for four-component recipes. The UI should make this distinction understandable.

Whether a particular action targets a specific ingredient or the entire concoction is **not rigorously specified**. Infer a natural interaction from provided cauldron/tools art, choose the simplest consistent reversible implementation, document it, and verify both modifier types resolve the correct workbook rows.

### 5.4 Formula examples (Excel row numbers)

| New result | Abstract combination | Physical composition / action | Workbook row |
|---|---|---|---|
| `Shapeshifting` | Transmutation + Body | Caterpillar + Bone | 2 |
| `Wings` | Transmutation + Body + Feather + Additive | Caterpillar + Bone + Feather + **Dry** | 6 |
| `Cloak Object` | Transmutation + Appearance + Enchantment | Caterpillar + Pearl + **Crush** (latest mapping) | 16 |
| `Waking potion` | Transmutation + Mind + Sunflower | Caterpillar + Rosemary + Sunflower | 35 |
| `Sleeping Potion` | Transmutation + Mind + Nightshade | Caterpillar + Rosemary + Nightshade | 32 |
| `Change Weather` | Transmutation + Nature | Caterpillar + Moss | 62 |
| `Beauty` | Enhancement + Appearance | Dragon Tooth + Pearl | 86 |
| `Intelligence` | Enhancement + Mind | Dragon Tooth + Rosemary | 98 |
| `Wisdom` **in workbook** | Enhancement + Mind + Sunflower | Dragon Tooth + Rosemary + Sunflower | 107 |
| `Fertility/Growth` | Enhancement + Nature | Dragon Tooth + Moss | 134 |
| `Healing` | Restoration + Body | Crystal Dew + Bone | 146 |
| `Youth` | Restoration + Appearance | Crystal Dew + Pearl | 158 |
| `Restore lost voice` | Restoration + Voice | Crystal Dew + Shell | 194 |
| `Storm` | Curse + Nature + Feather + Additive | Bat Wing + Moss + Feather + **Dry** | 282 |

**Result-name duplicates:** different rows sometimes share a visible potion name. Use a **stable combination key** or stable source-row ID for recipes and distinguish display name vs discovered-formula ID. The journal may group multiple ways to reach one effect, but do not use only display names as unique identifiers.

**Result-name mismatches:** some textual `Resulting Potion` cells differ between `potion_effect` and `potion_ingredient` (observed around rows 155, 157, 188, 190, 220). Use `potion_effect` for outcome strings; physical ingredient columns by aligned row; generate a validation report rather than silently overwriting inconsistent source data.

### 5.5 Confirmed legacy-to-current story mapping

This is a **semantic migration by resulting effect**, not a literal mapping from old herb names:

| Legacy intention | New status | New formula / remarks |
|---|---|---|
| Healing Potion | `Healing` | Crystal Dew + Bone, row 146 |
| Beauty Potion | `Beauty` | Dragon Tooth + Pearl, row 86 |
| Brain Potion | `Intelligence` | Dragon Tooth + Rosemary, row 98 |
| Magic-Enhancing Potion | `Stronger Magic` | Dragon Tooth + Crystal, row 110 |
| Awaking Potion | `Waking potion` | Caterpillar + Rosemary + Sunflower, row 35 |
| Sleeping Potion | `Sleeping Potion` | Caterpillar + Rosemary + Nightshade, row 32 |
| Shapeshifting / generic bodily Transformation | `Shapeshifting` | Caterpillar + Bone, row 2 |
| Voice Restoration | `Restore lost voice` | Crystal Dew + Shell, row 194 |
| Wing-Growing Potion | `Wings` | Caterpillar + Bone + Feather + Dry, row 6 |
| **Heart Creation** | **CONFIRMED REPLACED with `Cloak Object`** | Caterpillar + Pearl + Enchantment (crush), row 16. **Do not implement a heart-creation potion.** |
| **Courage** | **PROPOSED remap of `Wisdom` → `Courage`**, not yet changed in file | Candidate row 107 (Dragon Tooth + Rosemary + Sunflower). User said *maybe* change Wisdom to Courage because enhanced Mind can be bravery. Keep as a configurable alias/override pending final approval; do not remove Intelligence (row 98). |
| **Homecoming** | **CONFIRMED story change to a weather/tornado potion for Dorothy** | Exact formula/name **not finalized**. `Storm` row 282 is candidate; `Change Weather` row 62 another. Do not assert that 'Storm' is canonical simply because it seems closest. Full Dorothy encounter is future expansion. |
| Old `Sundew Elixir` / Thumbelina | **Agreed revision:** `Fertility/Growth` | Dragon Tooth + Moss, row 134. The woman uses it **on her tulip seed / soil**, leading by narrative logic to Thumbelina. Do not require unicorn hair, prepared potions as ingredients, or special 'child creation' recipe. |
| Old elf `Blooming Seeds` | `Fertility/Growth` | Dragon Tooth + Moss, row 134; may be referred to by a story-facing alias only if clear. |
| Old satyr `Long Dew Draught` | Closest `Youth` | Crystal Dew + Pearl, row 158. An extraction may mark it temporary. Aging/lifespan text is story flavor, not a guarantee of a numerical duration. |

**Do not automatically remap** old generic clothing curse, life-creation, home relocation, or voice impersonation mechanics to unrelated workbook outcomes. Preserve original narrative intents and note unimplemented variants.

### 5.6 Recipe-book discovery — CONFIRMED

- The player may **experiment with ingredients without an active customer**.
- The **talking book does not reveal formulas** or tell the player which specific ingredients to use. This **supersedes the older Day 1 script**, where the book displays full recipes and tells the player steps.
- **Successfully making a named, mechanically valid recipe permanently records the discovered formula** in the book.
- If a customer asked for a different effect, the potion is **still permanently discovered** even though the customer may reject it.
- A `Failed Potion` result is **not** a named recipe discovery (optionally record failed trials as non-instructive history if inexpensive, but do not reveal undiscovered correct formulas).
- The `Book design` worksheet proposes left page = ingredient information, right page = recipe information. Before discovery, show meaningful mystery/locked indicators; after discovery, show ingredient names, formula and result, with handwritten-feeling annotations if feasible.
- Save discoveries across sessions and transitions.
- The book may make **personality comments, tutorials about controls or navigation**, or simply act as a journal, but not give the answer to an undiscovered recipe.

**Important gameplay trade-off:** customer potion request / result is not equal to formula discovery. Preserve both dimensions in the data model.

---

## 6. Day 1 scripted vertical slice — three customers

The main PDF includes complete *draft* Day 1 dialogue on its later pages. **Read and use the actual dialogue** instead of inventing generic dialogue. Rewrite only sentences superseded by the new recipe rules or by the team's 'no book hints' decision, while maintaining tone and characterization. Dialogue content is copyright owned by the student team; do not freely replace it. Flag conflicts.

### Opening

- The caravan enters Fairy Tale Land with donkey and book, illustrated cutscene / dialogue.
- A magic Golden Locks Bank scroll arrives with the 1,400-coin ten-day warning and Papa Bear signature/paw.
- The book, as the boss, may sarcastically prod the player to start work **without disclosing recipes**.
- The player encounters three customers in this order: **Elf → Satyr → elderly woman from Thumbelina**.

### Customer 1 — Elf: gardening / flowers (recommended Day 1 canonical scene)

- The *detailed Day 1 character dialogue* asks for a potion **to make a flower bloom**, demonstrating that the Elf is an insecure gardener trying to impress family.
- The earlier short high-level intro describes the Elf as sick and requesting healing. This contradicts detailed dialogue. **Implement the more fully authored gardening scene for this slice**, and log the high-level 'sick elf' as superseded unless the team later overrides.
- Requested **result**: `Fertility/Growth` (Dragon Tooth + Moss; row 134). Old `Blooming Seeds` material lists and stirring counts are legacy only.
- On correct potion given: flower blooms, Elf happy, money/tip. On failed/wrong: flower doesn't bloom (or other safe narrative response), Elf upset, customer failure accounting. Refusal: leaves annoyed.
- **Price conflict:** high-level NPC says 25 coins; detailed scene says 20. Use a data-configurable value; for a consistent MVP default to NPC **25** as written in generic economy/character notes, but record and expose the detailed-script conflict.

### Customer 2 — Satyr: youthful vigor

- Old clockmaker Satyr wants more years to finish his clocks, humorously reflects on time. Preserve dialogue.
- Requested result: `Youth` row 158: Crystal Dew + Pearl. If the scene requires a *temporary* effect, use the independent **extraction → temporary** preparation property.
- A successful encounter may reward a **special ingredient** rather than coins (the detailed script gives **baby unicorn hair**). The new 288-row brewing matrix does **not** use unicorn hair: treat as a story/item reward, not as a mandatory brew component.
- Failed/wrong result and refusal get their own dialogue, rewards and flags. Avoid making failure refund logic contradictory to the global ledger; see economics.

### Customer 3 — Elderly woman: Thumbelina

- The woman wants to become a mother; preserve the emotional dialogue and decision to help/refuse.
- **Current formula:** `Fertility/Growth` row 134: Dragon Tooth + Moss. Distinguish from old `Sundew Elixir` formula that required two other potions, tulip seed and unicorn hair. Those are obsolete brewing requirements.
- Story application: she uses the **potion on a tulip seed / soil**, and a tiny girl, Thumbelina, may appear. This is **contextual narrative effect** of a general-purpose Growth potion, not a magic ingredient that the player creates a child from directly.
- A correct potion **and a decision to give it** sets an encounter outcome / Thumbelina flag. A valid unrelated potion, failed brew, or refusal must not trigger successful Thumbelina birth.
- Newspaper variation: next-day article celebrating mysterious tiny girl **if she was helped** vs newspaper about sorrowful old woman **if not helped**. Decide whether a failed service counts as 'not helped': recommended yes for prototype; record choice.
- Dialogue/price conflict in source: old lady pays 50 on success; high-level text includes potential -75 penalty, detailed scene says failed attempt produces **no fine because she did not prepay**. Adopt scene-specific refund/fee override as an author-configurable rule; don't hardwire global-fine assumptions into dialogue.

### Tutorial design

Use **brief UI-led guidance** (highlight item, active slot, cauldron, journal and order ticket) rather than the book handing out formulas. For the first order, show what **category** each selected physical ingredient belongs to without explicitly giving the final formula. Prefer teaching one control at a time. Keep discovery meaningful; no auto-unlock of unseen recipes.

---

## 7. Core play loop, timers, customer states, accounting

### 7.1 Loop

`Title → arrival/bank notice → start day → newspaper (if applicable) → customer counter/dialogue → accept/refuse → [brewing / optional experiment] → bottling → give/refuse → reaction + financial update + flags → next customer → daily summary → ingredient shop → next-day news`.

**Counter ↔ brewing view must be navigable** while retaining the current active order and available materials. A customer queue and state machine should prevent accidental skipping, double charging, or repeated resolution.

### 7.2 Customer encounter states

Recommended explicit states: `Arriving`, `Dialogue`, `Requested`, `Accepted`, `Brewing`, `PotionReady`, `Offered`, `ResolvedSuccessful`, `ResolvedWrongValid`, `ResolvedFailed`, `Refused` (adapt labels freely). Track whether an order has been paid, whether potion has been delivered, whether refund already occurred, and per-encounter story flags.

**Order matches:** compare requested **canonical resulting effect/allowed recipe IDs** to brewed result, not just physical ingredient strings. A named potion can be discovered and rejected for the same order. Additional temporary requirement, if an order explicitly requests temporary, should be a separately checkable attribute.

### 7.3 Timer and feedback

- Earlier `Mechanism.pdf` gives **60 seconds as an example**, with an early tip threshold around **30 seconds**, and client leaves after 60 seconds. These are *examples*, not necessarily approved final balance values.
- Time **customer brewing after they accept**. Don't punish players for reading dialogue or UI/tutorial instructions.
- **No active customer → experimentation available**; do not impose an order timer.
- Tips should reward timely service on orders, and should not determine the fundamental recipe's magical result.
- When time runs out, resolve once with an appropriate response; do not let customers disappear mid-crucial dialogue.
- Expose timer length and tip thresholds as designer-tunable data.

### 7.4 Economy

- Debt constant **1,400 Gold Coins** due on game Day 10.
- Ordinary NPC orders: **25 Gold Coins** in general design, exceptions configurable.
- Major characters: typically **50–125 Gold Coins**; optional special-ingredient rewards and tips.
- Some script versions **prepay** then refund, others pay only after success. Do not conflate receipt of cash with net revenue. Model `payment`, `refund`, `fine`, `tip`, `inventoryCost` separately, and ensure a failed customer cannot cause duplicate charges.
- No reward/fine for **refusal** in general; scripted forced-service exception for prince later (not slice).
- The main PDF's punishment schedule: normal 25 fee example: 10 extra, total 35 including refund; special-item customer fee 10; majors: 50→75, 75→125, 100→200, 125→275 (these totals include underlying payment/refund). It also describes early police/jail if unable to pay. **Conflicting Day 1 authored scenes must be overrideable.**
- Do not allow economy softlocks during the prototype. Keep debug reset/restart or inexpensive replenishment available, but don't turn default survival gameplay into unlimited free stock without documenting it.

### 7.5 End of day and newspapers

Daily summary: total customers served, satisfied customers, daily income and remaining gold; ingredient shop Yes/No; advance day. Newspaper headline/body/image selected from **persistent story flags** rather than a hardcoded same article every run. The **one-day slice should prove this** using Thumbelina's successful/failed/refused outcome and a Day 2 preview.

---

## 8. Full-game narrative expansion hooks, not mandatory content

### Customer order per day from main PDF

- Day 1: **Elf, Satyr, Old Lady** (3)
- Day 2: **Fairy, Giant, Goblin, Huntsman** (4)
- Day 3: **Elf, Satyr, Puppet/Pinocchio, Goblin, Evil Queen** (5)
- Day 4: **Giant, Toad, Satyr, Fairy, Wizard of Oz** (5)
- Day 5: **Little Red Riding Hood, Goblin, Bad Wolf, Elf, Evil Queen** (5)
- Day 6: **Sea Witch, Giant, Fairy, Goblin, Fairy Godmother** (5)
- Day 7: **Satyr, Mermaid, Elf, Giant, Evil Queen** (5)
- Day 8: **Goblin, Fairy, Sleeping Beauty antagonist, Elf, Satyr** (5)
- Day 9: **Lion, Scarecrow, Tin Man, Giant, Prince** (5)
- Day 10: **Donkey Puppet, Elf, Stepsister, Satyr, Thumbelina** (5), with **Dorothy as conditional extra** if Wizard of Oz **and** Lion, Tin Man, and Scarecrow were successfully helped.

Do not write the full season's content as improvised generic lines. Use the actual PDF's individually scripted and partially TBD entries; mark placeholders. Maintain public-domain fairy-tale descriptions while avoiding Disney-specific protected character appearances/naming where needed.

### Principal branching mechanics

- Repeated villain customers, especially Evil Queen; helping villains can generate negative news/ending consequences.
- Mother/Thumbelina origin and follow-up.
- Wizard of Oz allies influence Dorothy availability.
- Sleeping Beauty prince may be compelled to order if initially refused, by royal decree (later content); treat as intentionally constrained agency **and** visibly acknowledge the coercion.
- Story flags distinguish attempted vs fulfilled vs refused; if same named character returns, each visit has its **own encounter ID**.

### Full-game ending framework — DRAFT/CONFLICTS

- At Day 10, Papa Bear demands **1,400 coins**.
- Main document: 3-star: pays debt and helped **exactly/only four** villainous customers; 2-star: pays and helped five or more villains; 1-star: insufficient gold and moral/high-integrity route; 0-star: jail early (either >20 disappointed clients or insolvency on refund/fines in different sections).
- These rules **do not classify every possible configuration**, e.g. paying debt with zero villains or fewer than four, and separate text says 3-star requires 1500 whereas later text says 1400.
- **Do not implement a definitive ending calculator with invented cases.** Expose the outcomes as a design data structure and flag unresolved cases. For slice, an end-of-day preview is enough.

---

## 9. Implementation architecture guidance (adapt to existing project)

Prefer a **data-driven architecture** allowing future content to be added without rewriting gameplay. Simple, inspectable C# is better than a large generic event framework.

### Data models / example fields (suggested, not mandated API)

- `IngredientDefinition`: stable ID, display name, category, physical sprite, inventory count, preparation affordances, optional description.
- `RecipeDefinition`: stable **combination ID/Excel row ID**, Effect ID, Target ID, optional Element ID, optional recipe Modifier (`None|Additive|Enchantment`), result display name, isFailure. Store raw workbook `sourceSheet/sourceRow` for audit.
- `PreparedPotion`: recipe ID, result/effect ID, isValid, **isTemporary**, preparation metadata, whether discovered, possibly visual sprite/tint.
- `CustomerEncounterDefinition`: `encounterId`, day, characterId, dialogue tree, accepted effects/recipeIDs, accepted modifiers/temporary requirements, price/tip/fine overrides, success/failure/refusal actions, associated flags.
- `DialogueNode`: speaker, text, speaker image, choices, next node, condition, flags/actions.
- `GameState`: `day`, `money`, `debt`, `inventory`, `discoveredRecipeIds`, `encounterStatuses`, `storyFlags`, `dailyStats`, `activeOrder`, and autosave checkpoint.
- `NewspaperEntry`: condition (flags), title, body, image, priority.
- `GameFlowController`, `RecipeResolver`, `BrewingController`, `CustomerController`, `EconomyService`, `JournalController`, `SaveService` or equivalent straightforward modules.

### Workbook import

Unity C# does not need to parse `.xlsx` live at runtime. Write an **editor-time importer or small Python preprocessing script** that creates `Assets/_TheCaravan/Data/recipes.json`/ScriptableObject data from **`potion_effect` and `potion_ingredient` paired by row**. Keep original XLSX intact under `DesignReferences` and keep transform code checked in so imports are reproducible.

Validation must verify:

1. 288 formula rows imported, all category values recognized.
2. 145 named outputs vs 143 failed outputs (79 explicit + 64 blank).
3. Mapping from abstract roles to physical materials matches `Ingredients` / `potion_ingredient` fields.
4. No duplicated **formula key**; shared result names are allowed.
5. Named-result mismatches between worksheets reported, not blindly merged.
6. Missing sprite assets do not crash the game; use clearly identified temporary icons/placeholders only where assets truly absent.
7. Do **not** modify workbook rows in place for proposed Courage/Storm overrides: use an optional, documented override layer.

### Gameplay UI / input

- Mouse click/tap drag-drop physical material from inventory to prep area/cauldron or explicit category slots. For accessibility, permit click-to-select as fallback if drag is difficult.
- Preparation mini-interactions: selected material in dryer / mortar / extractor or similarly understandable controls inferred from actual art. Give visual feedback and a legible action state.
- Brew action computes deterministic result, shows potion effect or visible failed brew. Bottle it to make a deliverable potion; the customer views it only when given.
- Both station and counter show accessible order/journal and money; preserve state and don't duplicate brewing unexpectedly.
- Allow retry / dispose of an incorrect brew if inventory permits. Do not let the game dead-end without a route to continue or refuse.

### Save / test

Use local JSON save with version field; make New Game reset all state, Continue restore save, and Credits open functional text panel. Tests should cover new game, transitions, brewing permutations, temporary property, story flags, rejection vs discovery, save/reload, payment idempotency and UI scaling. Unity Editor tests or documented manual Play Mode checks both acceptable; prefer repeatable tests.

---

## 10. Ambiguities: provisional defaults vs required approvals

| Topic | Instruction to agent | Severity |
|---|---|---|
| `Enchantment` action conflict | **Use mortar/crush** per `Ingredients` sheet + user's latest clarification, not the stale `Extract` label on recipe rows; log it. | Resolved with explicit precedence |
| `Temporary` extraction with existing dry/crush modifier | Treat temporary as a **separate property layered after normal recipe resolution**; do not invent duration. Note whether actions can stack and how UI expresses this. | Provisional interface detail |
| `Wisdom` → `Courage` | **Proposal**, user said *maybe*. Make row 107 override possible; **do not silently overwrite** workbook or mark as final if uncertain. | Needs owner approval for final data |
| Dorothy tornado potion | Effect is now **weather/tornado**, not generic Homecoming. Candidate `Storm` row 282, but choice vs `Change Weather` unresolved. No Day 1 dependency. | Future content decision |
| Day 1 Elf sick vs flower | Use the **detailed flowering scene** for playable slice; document difference. | Practical prototype default |
| NPC 20 vs 25 coins | Keep money data configurable; 25 standard proposed. | Balancing choice |
| Satyr special item unicorn hair | Story reward/item, **not** an active recipe component. | Resolved for recipe resolver |
| Thumbelina use of Growth | The **same** Growth recipe works for Elf and woman, with **different recipient/narrative consequences**. | Approved narrative mapping |
| Duplicate potion result names | Distinct combination IDs; journal may group results visually. | Engineering choice |
| 288 rows' missing results | Blank = **Failed Potion**. | Confirmed |
| Exact timer values, inventory starting stock, shop prices | Parameterize, select **clearly labeled playtest defaults**, never assert those values came from workbook. | Non-blocking to MVP |
| Exact drawing prefabs/asset provenance | Asset inventory first; do not invent copyrighted assets or distribute fonts. | Non-blocking to MVP |
| Ten-day ending thresholds | Do not guess missing cases; implement only when resolved. | Future blocker |

**When making a reversible assumption, annotate it in `development/DECISIONS.md` with date, source conflict, chosen default, alternatives and why.** If an assumption changes narrative meaning or a canonical potion effect, seek approval before shipping that part; continue on independent tasks meanwhile.

---

## 11. Required implementation order

1. **Preflight / asset audit.** Print/import existing assets and scenes; confirm Unity 6.x, Universal 2D/URP, plugin/CLI setup, Git state; capture a baseline screenshot and baseline commit.
2. **Project skeleton:** root startup scene/menu, responsive UI theme/components, main counter/brewing composition faithful to references, functional navigation.
3. **Recipe pipeline:** workbook parser → validated deterministic recipes → physical ingredient inventory → brew result including failures, dry/crush and extraction temporary property.
4. **Discovery/journal:** unlocked only on successful named brew, persist across saves, book does not reveal unknown recipes.
5. **Day 1 encounters:** author-approved dialogue migrated to new recipes; three customers, accept/refuse/give actions and separate financial/state outcomes.
6. **Consequences and economy:** income/tips/fines, day summary, ingredient restock, conditional newspaper based on Thumbelina success.
7. **Editor testing and visual pass:** test each menu, both stations, fonts, hitboxes, row 134 used twice for two story outcomes, and one valid-but-wrong potion; ensure no failed imports or console errors.
8. **Packaging/handoff:** runnable Unity scene/build if available; concise README, screenshots, test results, development notes, remaining issue list, and actual assets/sources retained.

### Acceptance scenarios — the minimum successful demonstration

- **A.** New Game leads to opening and correct bank notice (1250 + 150 = 1400; 10 days), then playable counter.
- **B.** From customer counter, entering brewing and returning preserves the active order, money and dialogue state.
- **C.** Mixing **Dragon Tooth + Moss** produces `Fertility/Growth` and permanently unlocks recipe row 134.
- **D.** Brewing a valid potion **different** from the customer's request still unlocks it while the customer rejects the service.
- **E.** A blank workbook outcome and explicit `FAILED POTION` both create Failed Potion; neither is recorded as a successful discovery.
- **F.** Dry/crush yields the corresponding Additive/Enchantment variant recipe (e.g. `Wings` row 6 / `Cloak Object` row 16), with ingredient categorization working as expected.
- **G.** Extraction can mark a valid brewed potion as **temporary** without inventing a new magic effect.
- **H.** Experimenting with **no customer** works and doesn't trigger an order payment or tip; discovered recipes persist on reload.
- **I.** Helping the old lady with the correct Growth potion produces Thumbelina flag; refusing/incorrect potion does not; preview newspaper differs.
- **J.** Every customer can be completed or refused without softlocking the session, negative double-payments, or losing saved state.
- **K.** UI looks recognizably like the supplied purple/teal illustrated references at **16:9**, not a generic programmer UI.
- **L.** No compile errors, major console exceptions or broken UI hitboxes in the final Play Mode check. All assumptions documented.

---

## 12. What to return to the user when a milestone is complete

- What scenes and features now work **in Play Mode** (not just code that compiled).
- Names/locations of generated scripts, scenes, data files and prefabs.
- Which source artwork was reused; which placeholders remain and why.
- Recipe importer statistics and any source inconsistencies.
- Tests run and outcomes; screenshots or a short demonstration video if available.
- A short **blocking decisions** list (Courage, Dorothy's specific weather recipe, temporal extraction stacking, future ending thresholds), without presenting unresolved items as secretly finalized.
- Next sensible implementation milestone.

**Definition of success:** A user can launch *The Caravan*, see the bank debt, serve or refuse three meaningful Day 1 customers, discover and produce workbook-defined magic through a visually faithful brewing UI, see financial consequences and a newspaper change, and return to the same recipe discoveries after restarting.
