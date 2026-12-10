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

## Guided Elf order, 10 December 2026

- The tutorial uses the existing Elf request and potion match. A named wrong brew keeps its discovery, and a failed brew offers a retry. Guided delivery requires a suitable bottled potion and a visit to its discovered entry. Skip or refusal ends the lesson through the ordinary order flow.
- An empty ingredient card in the guided brewing room offers a single unit at the existing shop price. It charges the normal ledger and uses the player's gold. The standard starting stock covers the direct route.
- A save from before the first order was accepted can start the lesson. An older save with an accepted or resolved order keeps ordinary service. Current saves store the lesson progress. Viewing the already discovered recipe advances the saved lesson, and Continue restores the underlying station.

