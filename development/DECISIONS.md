# Day 1 decisions

Recorded 8 December 2026. Current team instructions and the handoff take priority, followed by the December workbook, supplied artwork, detailed narrative, and historical papers.

| Topic | Decision and reason |
|---|---|
| Editor | Continue in the existing 6000.4.4f1 project. The starter pack's earlier 6.3 LTS wording predates the configured Editor. The original SampleScene and its template remain available. |
| References | The project copies of the authoritative PDF and workbook match the starter pack. START_CODEX.md, DesignReferences/SOURCE_MANIFEST.md, and the four historical PDFs were recovered verbatim from that archive for reproducibility. The project's flat workbook and main PDF paths are the actual import locations. |
| Formula and discovery | Resolve the physical Effect + Target + optional Element + optional dry/grind operation deterministically. Explicit failures and blanks both fail. Formula row identifies discoveries, including named brews rejected by a customer. The book only shows a formula after brewing it. |
| Preparation | Dry selects Additive. Grind selects Enchantment, overriding the physical sheet's Extract. Extraction stacks with either choice and marks a named potion temporary. The player now prepares individual portions at tools and transfers the resulting sprites to the cauldron. The preparation on those portions determines the batch's recipe key. Portions on a tool reserve stock until brewed or cleared. Duration is unspecified. |
| Display names | Five paired rows disagree. Take effect names from potion_effect and physical mappings from potion_ingredient. Preserve raw names in the catalog, including source encoding artifacts, for later editorial correction. |
| Journal | Use workbook categories for Shell (Voice) and Pearl (Appearance) where older journal copy conflicts. Ingredient roles are available to teach categories. Unknown formulas stay concealed. |
| Elf | Use the detailed scene about the gardener and his family's expectations. Reuse Growth row 134. Use the handoff's provisional 25 gold price over the detailed script's 20. Payment and refund use encounter data. |
| Satyr | Youth row 158 addresses the clockmaker's wish. A temporary requirement can be enabled per encounter. Unicorn hair is a story reward, so the woman can still be helped after the Satyr refuses or leaves. |
| Elderly woman | The woman applies Growth to soil. Only delivering the right effect triggers Thumbelina. Successful service pays 50 gold. No prepayment means no refund or fine in the failed branch. Failed, wrong, timed-out and refused service select the sorrowful newspaper. |
| Presentation | Compose the original paintings, character poses, and prepared-material art. Combine all slices when cropping a drawing to preserve disconnected parts. Use licensed storybook typography for live text and keep the original hand lettering in painted artwork. Use the supplied paper/table texture, portrait and typeset newspaper in the absence of a dedicated newspaper illustration. |
| Later days | Keep Wisdom on row 107. Courage remains a proposal. Dorothy's weather effect is confirmed but choosing Storm or Change Weather is deferred. The ten-day ending thresholds are incomplete. The Day 2 newspaper closes the slice. |

## Original guided Elf order, superseded 10 December 2026

- The tutorial uses the existing Elf request and potion match. A named wrong brew keeps its discovery, and a failed brew offers a retry. Guided delivery requires a suitable bottled potion and a visit to its discovered entry. Skip or refusal ends the lesson through the ordinary order flow.
- An empty ingredient card in the guided brewing room offers a single unit at the existing shop price. It charges the normal ledger and uses the player's gold. The standard starting stock covers the direct route.
- A save from before the first order was accepted can start the lesson. An older save with an accepted or resolved order keeps ordinary service. Current saves store the lesson progress. Viewing the already discovered recipe advances the saved lesson, and Continue restores the underlying station.

## First brewery visit, 10 December 2026

- The team's revised dialogue begins when the player first enters the brewery, including free experimentation before meeting the Elf. The counter keeps the visitor's own dialogue. One scroll page holds one spoken line; Back revisits it and Continue restores the current line.
- The shelves and processors shown are the real workbench. The open journal shows the player's own notes and discoveries. The lesson teaches categories and preparation without identifying an ingredient for the current order.
- The clock holds its current value while the scroll has control. Dismissing or skipping the lesson releases the workbench immediately. The Book's final remark appears alongside the usable workbench. The player can offer any bottled result. Depleted first-order ingredients can still be bought at the usual price after completing the lesson.
- Previous completed and skipped lessons stay closed. Saves partway through the earlier guided order pick up the new presentation on entering or resuming the brewery and retain their inventory, discoveries and time.

## Milestone 1 · 20 December 2026

- The current working Day 1 scene and its art changes were preserved in local checkpoint `d761662`. The active Unity version is 6000.4.4f1. The project, renderer, package versions, recipe workbook, generated recipe table, imported art and audio remain in place.
- The scope is a behavior-preserving refactor. The later design calls for a fixed regular-customer price and an infinite-stock default. For this milestone the prototype retains four units per material, its existing tips and fines, the Satyr’s hair reward and the existing Elf and elderly woman prices. Service grades and stock mode belong to the next milestone. The relationship, villain, debt and ending rules remain outside this slice.
- The existing JSON workflow now supports an ordered list of day resources, shared cast records and per-visit orders. A future authoring importer, including CSV for lore characters, can populate the same definitions. Run-specific facts and receipts belong to the save. No authoring file is modified while playing.
- A character can have multiple visits. Transactions use day and visit IDs, and separately retain the character ID. The opening visit is unconditional. Conditions on later visits are evaluated after each reaction. The paper takes the first matching story, with a required fallback. Flags only accumulate in this milestone.
- The new save format keeps the old file location. Only the migration adapter interprets old visitor indexes and the Thumbelina and unicorn hair booleans. Loading alone does not rewrite a save. The next checkpoint writes version 3. Older builds cannot read version 3 directly. Back up a journey before testing an older build.
- Character portraits inherit the existing 1920 × 1080 layout and the artist’s current positions. Art names, poses and reaction voice sets are editable in the campaign file. The active counter uses the existing curtain and foreground order. A missing character definition fails validation instead of showing someone else’s portrait.
- A Play Mode rehearsal exposed a Windows sharing violation during an atomic checkpoint replacement. The store now queues the latest complete state on failed writes and retries with unscaled time, independently of the service clock. The title resumes a pending in-memory journey. A player closing the game during a persistent write failure may lose the pending changes, so a visible notice asks them to keep the game open.

## Milestone 2 · 20 December 2026

- Wrong, failed and timed-out orders count as Poor. Refusal stays neutral. A correct delivery is Good, or Incredible when brewed with at least the day’s tip threshold remaining or when matching a designated Element formula. Day 1 uses 30 seconds remaining. Pre-brewed bottles have no speed credit. Payment, delivery-based tips, and story outcomes retain their existing rules.
- No Growth or Youth variant in the workbook adds an Element and keeps the same result. For playtesting, the Elf accepts row 209, Restore the natural environment, as a perfect alternative for his plant. Remove or replace that visit’s `perfectRows` to revise this choice. The Satyr and elderly woman have no assigned Element alternatives. No formula or journal entry changed.
- Infinite stock starts enabled for new journeys and older saves. Actual quantities remain available for limited play. The brewery toggle persists per save. If reserved ingredients exceed finite stock, clear the workbench before switching off. Save version 4 uses recorded tips as evidence of fast service on old successful receipts and otherwise treats old successes as Good.

## Milestone 3 · 20 December 2026

- The newer roster supplies five regular and nineteen lore identities. Pinocchio has one ID across forms. Goblin, Giant and Fairy remain registered without a profile because their artwork is absent. Only the Elf, Satyr and elderly woman currently have complete illustration sets. The CSV contains definitions. The save owns each journey’s choices.
- Preserve the three authored visits and their existing economics, including the special clockmaker reward. The new range counts extra passersby. Day 1 draws zero, one or two with equal probability after the clockmaker, keeping the elderly woman last. This adjustable default lets the original day still occur. Later day definitions can set independent ranges and insertion points.
- The four added requests are provisional writing for regulars. The berry picker, portrait sitter, traveller at the bridge and singer use existing two-ingredient recipes. The alternate profiles use supplied poses so their successful reactions do not show the gardener’s flower blooming or the clockmaker becoming young. Character types can recur. No new art was drawn.
- Random orders grant exactly 25 gold on success, including Incredible service. Each settles under its own visit ID. Random orders cannot set story flags or award the clockmaker’s hair. Scheduled lore conditions still evaluate after reactions, so a random guest cannot displace a story visit.
- New journeys save the rolled order IDs and their positions in version 5. Previously started journeys retain their authored visits. A new journey picks up range changes. Relationship scoring, return restrictions and playable day transitions remain later work.

## Milestone 4 · Relationships

- Use the existing receipts as the history for each lore character, across all forms and days. The CSV holds only shared character definitions. No additional save migration or writable game assets are needed. A new journey starts with no relationships.
- Count four Good or two Incredible results separately. A refusal is neutral for service scoring and closes the relationship. Poor includes wrong orders, failed potions and timeouts. Assume either closure revokes existing loyalty and eligibility as a satisfied contact. Past successes remain visible in **People met**. Regulars never acquire loyalty or return restrictions.
- Five distinct currently loyal villains activate dark reputation. The working villain list takes the Toad, Huntsman, Evil Queen, Bad Wolf, Witch of the Sea, Stepsister and Maleficent from the reference schedule and current roster. The CSV allows the writers to revise it. Characters missing from the latest roster were left out.
- Dorothy requires satisfaction from the Lion, Tin Man, Scarecrow and Wizard of Oz. Thumbelina requires success with the elderly woman, consistent with the birth story. The current paper checks both the birth flag and the mother's service history.
- A day with only three visits for a villain cannot earn loyalty through Good alone. Writers must offer a fourth opportunity if that path should be possible without Incredible service. Only Day 1 is authored. Additional visits, day transitions, the final reputation check and endings are separate work.

## Milestone 5 · Demo and release calendar

- Day 1 includes the tutorial and counts toward the ten-day period, consistent with the numbered tree and the opening bank notice. Keep the demo on Day 1. The full calendar and all Editor test orders stay outside the player resources.
- Use the latest 24-character registry. Treat the Day 4 Wizard as the Wizard of Oz. The earlier reference-only Rapunzel’s Witch and Swan Lake Wizard have no entries on the current roster, so leave those slots out pending confirmation. Pinocchio uses the same identity for both forms. All listed returns remain subject to eligibility.
- Count Poor service from regular and lore visits, including failed or wrong potions and timeouts. Refusal stays neutral. Resolve Scammer after the 21st disappointed customer’s reaction, ahead of debt or loyalty. On Day 10 check actual gold after any purchases. The bank takes 1,400 once on paid endings. No partial collection on repossession.
- Freeze the chosen Day 10 schedule when the player opens it. Recheck current villain loyalty for the final outcome. An existing alliance can be lost on the last day.
- Keep prepared ingredients and bottles overnight to avoid discarding paid materials. A prior brew never carries speed credit to another order. Closing text is provisional copy based on the supplied outcomes. Test requests, portraits and balances for Days 2–10 are Editor fixtures only.

## Milestone 6 · Development tools

- Use the established JSON day format and Unity Editor window. Keep the registry CSV and workbook adapter. Future day imports require a valid preview and an explicit staging action. Leave the demo, its resources and player saves untouched.
- Model unfilled schedules using the flower request, 25 gold for regulars and a configurable lore price of 75 by default. No economic figures from the estimates are production commitments. The seven strategies are test assumptions, described in [WORKSHOP.md](WORKSHOP.md).
- Keep logical bounds separate from simulated observations. An unobserved ending may be reachable. Unknown earlier drafts weaken flag checks, and the bounded search cannot prove every combination of conditions feasible.

## Milestone 7 · Staged story

- Preserve the live Day 1 scene, manifest, save path, recipes and artwork. A separate menu starts the ten-day rehearsal in the Editor. Its store lives in Library. The staged JSON stays outside Resources.
- Use the existing roster and the main document's day-by-day beats. Short scroll adaptations, reused regular requests, follow-ups and newspaper combinations are for review. Twenty trial bindings and the missing portraits are listed in the [rehearsal guide](REHEARSAL.md). The rehearsal never redefines the workbook’s Wisdom, Storm or heart-related effects.
- The first decline to the Queen’s last order or the Prince’s order is a prompt, with no relationship credit until final settlement. The Queen takes a second refusal. The Prince enforces unpaid service. Timeout and incorrect service still apply.
- The source's refund table includes the payment being returned. Record a matching payment and refund and charge only the additional fee on a bad brew. The 21st Poor service still controls early arrest. No new insolvency trigger or threshold was introduced.
