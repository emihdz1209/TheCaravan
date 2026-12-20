# The Caravan

The Caravan is a 2D potion-making and shop management game with hand-drawn artwork and a branching fairy-tale story. Travel through Fairytale Land with a donkey and a talking spellbook, interpret customers’ requests, and brew potions to pay a debt of 1,400 Golden Coins in ten days.

The playable demo covers **Day 1**. Your decisions affect the next morning’s newspaper. A separate ten-day rehearsal in the Unity Editor lets you explore returning customers, villain loyalty, and four endings.

## Quick installation

1. Install [Unity Hub](https://unity.com/download) and Unity Editor **6000.4.4f1**. You can find this version in the [Unity download archive](https://unity.com/releases/editor/archive).
2. Clone the repository with Git.

   ```sh
   git clone https://github.com/emihdz1209/TheCaravan.git
   ```

   You can also choose **Code → Download ZIP** on GitHub and extract the archive.
3. In Unity Hub, open **Projects → Add → Add project from disk**. Select the folder containing `Assets`, `Packages`, and `ProjectSettings`.
4. Open the project and let Unity finish downloading packages and importing assets. The first launch needs an internet connection.
5. In the Project window, open [DayOne.unity](Assets/_TheCaravan/Scenes/DayOne.unity). Press **Play** in the Unity toolbar, then choose **New Game**.

## How to play

- Welcome a customer at the counter, listen to their request, and accept or refuse the order.
- In the brewery, combine a **Target** and an **Effect**. An optional **Element** can change the result. Drag ingredients straight into the cauldron or prepare them in the oven, mortar, or extractor first.
- Brew and bottle the potion, then return to the counter to serve it. The book records each successful discovery, even if the potion was wrong for the order.
- Practise between customers without a timer. The book also pauses the clock during the first lesson. Infinite stock is on by default. Turn it off in the cupboard to manage supplies and restock at the evening market.
- Finish the queue, check the ledger, and read the next morning’s newspaper. **Continue** restores your latest checkpoint.

## Ten-day rehearsal

With the DayOne scene open in Edit Mode, choose **The Caravan → Play ten-day rehearsal**. This work-in-progress campaign uses a separate save, provisional orders, and letters for customers awaiting portraits. Stop Play Mode and press **Play** normally to return to the Day 1 demo.

## Project layout

- [Game scripts](Assets/_TheCaravan/Scripts) handle brewing, dialogue, customer service, and story progression.
- [Game data](Assets/_TheCaravan/Data) defines the cast, orders, recipes, and schedules. The playable recipe catalogue is included.
- [Artwork](Assets/_TheCaravan/Art) and [audio](Assets/_TheCaravan/Audio) contain the assets used by the game.

## Project tools

Open **The Caravan → Campaign workshop** in Unity to preview the cast and schedules, check story conditions and simulate journeys. **The Caravan → Check ten-day content** lists outstanding content.

The [recipe importer](Tools/import_recipes.py) can rebuild the catalogue from the [recipe workbook](<DesignReferences/potion (updating 1206).xlsx>) with Python 3. Run `python Tools/import_recipes.py` from the repository root.
