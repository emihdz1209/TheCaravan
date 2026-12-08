# The Caravan

Open `Assets/_TheCaravan/Scenes/DayOne.unity` in Unity **6000.4.4f1** and press Play, or launch `Builds/Windows/The Caravan.exe` with its companion files alongside it.

Choose **New Game** to meet the talking book and read Papa Bear's notice. At the counter, welcome a visitor or open the brewing room to experiment. Choose an Effect and a Target from the cupboard. Elements and preparations are optional. Click an ingredient or drag it to the crucible. Brew, bottle, return to the counter, and decide whether to give the potion. The book records named formulas as soon as you make them. Between customers, experiments use stock and take as long as you like.

Complete or refuse all three encounters to reach the ledger. You can buy ingredients before reading the Day 2 newspaper. **Continue** resumes the latest checkpoint. The game saves under Unity's local persistent data directory. For QA, setting `THE_CARAVAN_SAVE_DIRECTORY` on the player process redirects saves to a separate folder.

## Content and verification

- `Assets/_TheCaravan/Data/Resources/CaravanDayOne.json` holds dialogue, requests, timing, prices, rewards and stock settings.
- `Tools/import_recipes.py` converts the December workbook into the runtime recipe catalog. Run `python Tools/import_recipes.py` from the repository root. The optional `--overrides` accepts separately approved result-name changes by workbook row.
- `Assets/_TheCaravan/Scenes/DayOne.unity` references the original textures. The Editor menu **The Caravan → Create or refresh Day One scene** refreshes those bindings.
- `development/DECISIONS.md`, `development/TESTS.md` and `development/STATUS.md` contain source decisions, verification evidence and scope.

