# The Caravan

Open `Assets/_TheCaravan/Scenes/DayOne.unity` in Unity **6000.4.4f1** and press Play, or launch `Builds/Windows/The Caravan.exe` with its companion files alongside it.

Choose **New Game** to meet the talking book and read Papa Bear's notice. At the counter, welcome a visitor or open the brewing room to experiment. Each brew needs an Effect and a Target from the cupboard. An Element is optional.

Drag a raw ingredient straight into the cauldron, or drop it on the dryer, mortar, or extractor first. Pick up the dried ingredient, powder, or extract from the tool and drop it into the cauldron. You can also click an ingredient and then its destination. Brew, bottle, return to the counter, and decide whether to give the potion. The book records named formulas as soon as you make them. Between customers, experiments use stock and take as long as you like.

Complete or refuse all three encounters to reach the ledger. You can buy ingredients before reading the Day 2 newspaper. **Continue** resumes the latest checkpoint. The game saves under Unity's local persistent data directory. For QA, setting `THE_CARAVAN_SAVE_DIRECTORY` on the player process redirects saves to a separate folder.

Choose **New Game** to rehearse the Elf’s guided lesson. The Book explains ingredient roles, guides you to your recorded discovery, and keeps the service clock paused through delivery. **Skip tutorial** starts the ordinary service clock with your order and workbench still in place. During the guided order, an empty ingredient card lets you buy one replacement at the usual price.

## Content and verification

- `Assets/_TheCaravan/Data/Resources/CaravanDayOne.json` holds dialogue, requests, timing, prices, rewards and stock settings.
- `Tools/import_recipes.py` converts the December workbook into the runtime recipe catalog. Run `python Tools/import_recipes.py` from the repository root. The optional `--overrides` accepts separately approved result-name changes by workbook row.
- `Assets/_TheCaravan/Scenes/DayOne.unity` references the original textures. The Editor menu **The Caravan → Create or refresh Day One scene** refreshes those bindings.
- `development/DECISIONS.md`, `development/TESTS.md` and `development/STATUS.md` contain source decisions, verification evidence and scope.

