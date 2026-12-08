# Codex / Unity agent instructions — The Caravan

**Read `THE_CARAVAN_HANDOFF.md` fully before doing anything.** Also inspect the complete original source documents, all five sheets of the latest recipe workbook, all UI concepts and current Unity assets. This is not a request for a fresh invented game.

- Work **inside the existing Unity 6.3 LTS Universal 2D project**, not a second project.
- Use the official Unity plugin/CLI/MCP actually available. Confirm compile and Play Mode behavior; do not equate saved code with a working game.
- Source priority: latest confirmed team instructions and handoff > current `potion (updating 1206).xlsx` > provided UI assets > `The caravan MAIN DOC (1).pdf` > older `Recepies.pdf`, `Ingredients.pdf`, `Mechanism.pdf` and other October papers.
- Main scope: **Day 1, 3 customers**, two primary 2D views (counter and brewing), illustrated title/bank notice, recipe book, free experimenting, money, inventory, end-of-day and newspaper consequence.
- Valid potion recipe: Effect + Target required; Element optional; Additive/Enchantment are **preparation actions**. Temporary is extraction/distillation applied to any otherwise valid potion. Blank Excel outcomes are **Failed Potion**. Named valid-but-wrong potions still permanently unlock in the book. The book never reveals unknown formulas.
- Preserve all original source files and art; do not overwrite workbook or replace provided scenes/art with generic placeholders. Build a reversible import/override adapter.
- Record unknowns/contradictions in `development/DECISIONS.md` and implement sensible reversible defaults for presentation only. Do not invent a canonical Courage recipe, Dorothy storm formula, or final ending thresholds; the handoff distinguishes proposed from confirmed mappings.
- Commit a baseline, use small reversible changes, retain Unity `.meta` files, keep repo clean, and report test evidence.

**Acceptance tests and the migration table are specified in `THE_CARAVAN_HANDOFF.md`.**
