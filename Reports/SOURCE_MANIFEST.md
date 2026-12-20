# The Caravan • Source manifest

This index covers the two reports and the [Unity developer handoff](UNITY_DEVELOPER_HANDOFF.md). Links start in this folder. The project state comes from implementation commit `5a61af5` and documentation commit `7ffe550`. Preserve the original [reference inventory](../DesignReferences/SOURCE_MANIFEST.md) for provenance. Its older folder names may differ from the current working tree.

## How to resolve a disagreement

1. Use the latest confirmed team decisions for intended design. Follow [AGENTS](../AGENTS.md), [the original migration handoff](../THE_CARAVAN_HANDOFF.md) and [startup guide](../START_CODEX.md) for project safeguards. Keep later decisions in [DECISIONS](../development/DECISIONS.md). The current brief keeps the demo on Day 1 and accepts the trial orders for rehearsal only.
2. For what the game actually does, trace the selected files, code and [recorded tests](../development/TESTS.md). The editor rehearsal and player demo have different entry points. A proposed feature in the reports is a recommendation.
3. For recipes use the latest workbook, then the imported rows and any documented overrides. For presentation use the supplied art and concepts. Consult the main story document for character intent and the October papers for historical context.
4. Preserve disagreements in writing. The latest cast, service rules, return requirements and four ending thresholds replace older alternatives. Keep uncertain story requests out of the canonical recipe list.

## Creative sources

| Source | What it contributes |
|---|---|
| [Latest recipe workbook](<../DesignReferences/potion (updating 1206).xlsx>) | Five sheets. `original` preserves the starting material, `potion_effect` describes outcomes, `potion_ingredient` supplies numbered combinations, `Ingredients` gives meanings and `Book design` guides journal presentation. |
| [Main design document](<../DesignReferences/The caravan MAIN DOC (1).pdf>) | 65 pages. See pp. 2–3 for scheduling, 8–47 for story ideas, 48–51 for older endings, 55–56 for cast, 57–63 for Day 1 scenes and 65 for refunds. A total refund figure already includes the payment. |
| [Ingredient and recipe update](<../DesignReferences/Documents/Copy of Ingredient & Recipe (update 1019).pdf>), [Ingredients](../DesignReferences/Documents/Ingredients.pdf), [Mechanism](../DesignReferences/Documents/Mechanism.pdf) and [Recepies](../DesignReferences/Documents/Recepies.pdf) | Historical design papers. Keep original names and files. They explain discarded ideas and earlier terminology. |
| [Start menu](<../DesignReferences/UI concepts/Start menu.jpg>), [cutscene](<../DesignReferences/UI concepts/Cutscene.jpg>), [counter](<../DesignReferences/UI concepts/Counter UI.jpg>) and [brewery](<../DesignReferences/UI concepts/Brewery lab UI.jpg>) | Reference compositions, scene hierarchy and placement of the handmade controls. |
| [Book left page](<../Assets/_TheCaravan/Art/INGREDIENTS AND POTIONS/Book content/Book_Left part.docx>) and [right page](<../Assets/_TheCaravan/Art/INGREDIENTS AND POTIONS/Book content/Book_Right part (Effect+Target).docx>) | Original journal copy and ingredient notes. Keep unknown formulas hidden. |
| Team instructions and later story diagrams in the project conversation | Source for the service scale, three scripted Day 1 visits plus traffic, regular and lore split, loyalty counts, Dorothy prerequisites, four endings, and the request to retain provisional choices. The diagrams are design references. The calendar below shows the implemented version. |

## What Unity loads

| Source | Use |
|---|---|
| [Editor version](../ProjectSettings/ProjectVersion.txt), [packages](../Packages/manifest.json), [resolved package versions](../Packages/packages-lock.json) and [build settings](../ProjectSettings/EditorBuildSettings.asset) | Unity 6000.4.4f1, Universal 2D, Unity UI, Input System and Pipeline configuration. |
| [DayOne scene](../Assets/_TheCaravan/Scenes/DayOne.unity) and [scene authoring](../Assets/_TheCaravan/Editor/CaravanSceneAuthoring.cs) | Entry scene and Editor binding for art, sound and the game host. Save intended scene edits before refreshing. |
| [Demo selector](../Assets/_TheCaravan/Data/Resources/CaravanCampaign.json) and [Day 1](../Assets/_TheCaravan/Data/Resources/CaravanDayOne.json) | Public scope, registry references, loyalty settings, timed visits, outcomes, traffic and newspaper. |
| [Characters](../Assets/_TheCaravan/Data/Resources/CaravanCharacters.csv), [visual profiles](../Assets/_TheCaravan/Data/Resources/CaravanProfiles.json), [regular requests](../Assets/_TheCaravan/Data/Resources/CaravanRegularOrders.json) | 24 identities, three illustrated defaults and four reusable passerby orders. Relationship history lives in a journey save. |
| [Importer](../Tools/import_recipes.py) and [runtime recipes](../Assets/_TheCaravan/Data/Resources/CaravanRecipes.json) | 288 combinations, 145 named rows and 143 failures. Preserve spreadsheet row numbers. Use a separate output and compare before replacing derived data. The importer accepts an optional overrides file. |
| [Calendar and ending text](../Assets/_TheCaravan/Data/CaravanTenDays.json) | Editor rehearsal. Both Day 10 lineups and one bank decision. Four ending outcomes have dedicated logic in [CaravanTenDays](../Assets/_TheCaravan/Scripts/Domain/CaravanTenDays.cs). |
| Staged days • [2](../Assets/_TheCaravan/Data/CaravanDay02.json), [3](../Assets/_TheCaravan/Data/CaravanDay03.json), [4](../Assets/_TheCaravan/Data/CaravanDay04.json), [5](../Assets/_TheCaravan/Data/CaravanDay05.json), [6](../Assets/_TheCaravan/Data/CaravanDay06.json), [7](../Assets/_TheCaravan/Data/CaravanDay07.json), [8](../Assets/_TheCaravan/Data/CaravanDay08.json), [9](../Assets/_TheCaravan/Data/CaravanDay09.json), [10 normal](../Assets/_TheCaravan/Data/CaravanDay10.json), [10 dark](../Assets/_TheCaravan/Data/CaravanDay10Dark.json) | Draft dialogue, terms, receipts and news. 60 scheduled positions across both versions of the finale and Days 2–9. The game uses only one finale per journey. |
| [Rehearsal substitutions](../Assets/_TheCaravan/Data/CaravanRehearsal.json) and [order review sheet](../development/REHEARSAL.md) | 20 distinct trial orders across 22 slots. Eleven have trial fees. The Editor fills unresolved effect names and `-1` prices in memory. Approved day fields win. |

**Open recipe choices.** The Lion currently tests Wisdom (row 107). Dorothy tests Storm (282), with Change Weather (62) still an alternative. The Tin Man and Huntsman test Cloak Object (16). These choices stand in for story requests. The team has yet to approve a Courage formula, a final weather choice or a way to create a heart.

## Art and sound

| Source | Role |
|---|---|
| [Backgrounds](../Assets/_TheCaravan/Art/Backgrounds/), [caravan and donkey](../Assets/_TheCaravan/Art/CARAVAN/), [characters](../Assets/_TheCaravan/Art/CHARACTERS/) | Painted stage, opening and cast. Elf, Satyr and elderly woman have profiles. The other 21 identities need 22 appearances because Pinocchio has two forms. |
| [Ingredients and potions](<../Assets/_TheCaravan/Art/INGREDIENTS AND POTIONS/>), [UI](../Assets/_TheCaravan/Art/UI/) and [curtain](../Assets/_TheCaravan/Art/UI/UI/curtain.png) | Item art, tools, book, scroll and counter layers. The curtain sits between the forest and the visitor. |
| [Almendra](../Assets/_TheCaravan/Art/Type/Resources/CaravanType/Almendra-Regular.ttf) and [Gentium Book Plus](../Assets/_TheCaravan/Art/Type/Resources/CaravanType/GentiumBookPlus-Regular.ttf) | Display and reading fonts. Check the longest dialogue in the scroll. |
| [Audio sources](../Assets/_TheCaravan/Audio/), [sound bank](../Assets/_TheCaravan/Audio/Resources/CaravanSoundBank.asset) and [audio player](../Assets/_TheCaravan/Scripts/CaravanAudio.cs) | Existing audio clips, assigned cues and playback. Check timing against each new illustrated reaction. |

The project folder under Assets/_TheCaravan contains 98 PNG files, 48 MP3 files and 5 WAV files. These are file counts. A character can use one image for several reactions.

## Code and evidence

| Source | What to inspect |
|---|---|
| [Domain assembly](../Assets/_TheCaravan/Scripts/Domain/Caravan.Domain.asmdef) and [domain folder](../Assets/_TheCaravan/Scripts/Domain/) | Plain C# rules. [Session](../Assets/_TheCaravan/Scripts/Domain/CaravanSession.cs), [workbench](../Assets/_TheCaravan/Scripts/Domain/CaravanWorkbench.cs), [orders](../Assets/_TheCaravan/Scripts/Domain/CaravanOrders.cs), [relationships](../Assets/_TheCaravan/Scripts/Domain/CaravanRelationships.cs) and [story](../Assets/_TheCaravan/Scripts/Domain/CaravanStory.cs) are the main report sources. |
| [Content loader](../Assets/_TheCaravan/Scripts/CaravanContent.cs), [model](../Assets/_TheCaravan/Scripts/CaravanModel.cs), [save store](../Assets/_TheCaravan/Scripts/CaravanSaveStore.cs), [screens](../Assets/_TheCaravan/Scripts/CaravanGame.cs) and [tutorial](../Assets/_TheCaravan/Scripts/CaravanGame.Tutorial.cs) | Unity loading, storage, presentation and first brewery visit. |
| [Editor tools](../Assets/_TheCaravan/Scripts/Editor/), [workshop](../development/WORKSHOP.md), [architecture notes](../development/ARCHITECTURE.md) and [project status](../development/STATUS.md) | Data checks, simulations, draft loading, campaign staging and existing authoring features. |
| [Verification record](../development/TESTS.md), [Play Mode driver](../development/VerifyDayOneUI.cs) and [simulation results](../development/evidence/rehearsal-samples.txt) | Historical evidence. The report uses seven sets of 1,000 simulated journeys with seed 42. These runs measure the rules. Human playtests are still needed for flow and empathy. |
| [First lesson](../development/evidence/brewery-lesson-opening.png) and [Fairy letter](../development/evidence/rehearsal-letter.png) | Existing screenshots embedded in the [mechanics report](01-Game-Mechanics.docx) and [architecture proposal](02-Modular-Architecture.docx), respectively. |

## File fingerprints

These SHA-256 values identify the specific inputs used for the reports. If an input changes, review the corresponding numbers and examples before updating this snapshot.

| Relative file | SHA-256 |
|---|---|
| DesignReferences/Documents/Copy of Ingredient & Recipe (update 1019).pdf | `d13f7f044d62327de6b04a09db6740936896af909cb030f8649c59d578139160` |
| DesignReferences/Documents/Ingredients.pdf | `89f0e4f7adff6e121713259d81b38a5bf7260da204eab7cd76e18688547f5cb5` |
| DesignReferences/Documents/Mechanism.pdf | `af781f298df4ef9412173940722f74a0a509d471ec19d93354476b535fb943d2` |
| DesignReferences/Documents/Recepies.pdf | `154b50cbc74f7a1bd50a7be96dcbf23516d40b0720281cdb14e079aed3f71e50` |
| DesignReferences/potion (updating 1206).xlsx | `18294c1400e5e23b76f63a88c14eca5b000e25ea50db721fefd931fa902572bb` |
| DesignReferences/The caravan MAIN DOC (1).pdf | `e2151847926026638390815c76c87f7d331b8405abb43f8f18db0cab404f3356` |
| DesignReferences/UI concepts/Brewery lab UI.jpg | `9d12f9b4962e3f5a3cb0ac13557d9ff4c4b89aefdcbea731b07e5203e93ec511` |
| DesignReferences/UI concepts/Counter UI.jpg | `a22c500695335669e0e4313ea6d05c2618a5bd51199d0d16ecdabe1693a79581` |
| DesignReferences/UI concepts/Cutscene.jpg | `ac65721af3ec5cd786e4087e11774cc51a34f8c8d2b159f14601ca69f18c09bb` |
| DesignReferences/UI concepts/Start menu.jpg | `afa1b1cdeb180d12422721c9124d4f6ff3ebd872b4c29b1f6b047814cd5a39ff` |
| Assets/_TheCaravan/Data/CaravanDay02.json | `1d3e6cfe51349c17f0a1269851a635f3d7de94854a9447e51699cb52d2fe18a3` |
| Assets/_TheCaravan/Data/CaravanDay03.json | `ff5642513cf5ad56d222502d923299b0f0ef9173f76cf1ea5f0b0cb8293a5f18` |
| Assets/_TheCaravan/Data/CaravanDay04.json | `fe9bf14d3e858cfcad97c0a89a53e44d43010f0a699f00fe59017123e7f21236` |
| Assets/_TheCaravan/Data/CaravanDay05.json | `7e513ba4849d64610bd077901499ed377b545bdaf4f717ff0f61d21b7b8cff25` |
| Assets/_TheCaravan/Data/CaravanDay06.json | `b351664873f68ba1e3da4edda8717e59a7b2a23e0ec94436fc93fa9f3b8f09da` |
| Assets/_TheCaravan/Data/CaravanDay07.json | `3e5ccfcea0106f32212373942eefeaa46d44cfafe9da39ca3bece85d100b4d70` |
| Assets/_TheCaravan/Data/CaravanDay08.json | `c1ef056261b9b2114f111f70cda2e55acb6f15b693fe645cdb23e5ab82f6fa5d` |
| Assets/_TheCaravan/Data/CaravanDay09.json | `964542aa3f9ffb969156814e8ba633bf9c020a361391e9a2587d474995528aa7` |
| Assets/_TheCaravan/Data/CaravanDay10.json | `a53e42f58133cc366b46d47e51125d05953109fae334a64de99e36dfd3eb905b` |
| Assets/_TheCaravan/Data/CaravanDay10Dark.json | `12094d8936e95cff2b24b0196cee6b5d24cc82e7cf3f6b0ffc2e72222f9a344c` |
| Assets/_TheCaravan/Data/CaravanRehearsal.json | `89b11dc2e44d8c931c3262e3bd13c555207ef67f5020de7d6120dfe087ca3073` |
| Assets/_TheCaravan/Data/CaravanTenDays.json | `973474f3c097b72e1db3808cfd5c9451a71cf953e8d216b3525dbf52499686dd` |
| Assets/_TheCaravan/Data/Resources/CaravanCampaign.json | `3003cea3b46d13284a435e7c1a4a1ead4747e032c42d4ff4b6f3117302015ebb` |
| Assets/_TheCaravan/Data/Resources/CaravanCharacters.csv | `1be7699ea096b8413425d1eba71d83c36cf9e35c544ed6f08acc39a4a7654a6e` |
| Assets/_TheCaravan/Data/Resources/CaravanDayOne.json | `3a2082b5d9eece33c921175f0597ed1ad74d0efa38f3ee2363087c4afc00c9a8` |
| Assets/_TheCaravan/Data/Resources/CaravanProfiles.json | `d292479dd27a5555c05c387445aefe8efa55c9eab23435460bdc36c16d05698c` |
| Assets/_TheCaravan/Data/Resources/CaravanRecipes.json | `a65051ad414b8385c6e6ec7b49e9bade9154b3656b94f133e747497e82774144` |
| Assets/_TheCaravan/Data/Resources/CaravanRegularOrders.json | `9a60f79af3b5a840a713d6eaf0d933fd72fcf3260a570bc16da1d53561fb5caa` |
| Tools/import_recipes.py | `f99e06da775bfb554d45f22780b426ea3350c7360221709f235ee0acad5f6778` |
| development/evidence/rehearsal-samples.txt | `f90732008d0a8a62e4f54fc2b4f0c8fd1ad054605fbc254951d5d6d3b626e7a5` |
