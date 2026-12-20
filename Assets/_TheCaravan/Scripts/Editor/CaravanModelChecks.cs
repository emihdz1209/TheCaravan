using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

// Run from the Editor menu or via Unity Pipeline script eval. Never touches a player's save.
public static partial class CaravanModelChecks
{
    [MenuItem("The Caravan/Verify Day 1 model")]
    public static void RunMenu() => Debug.Log(Run());

    public static string Run()
    {
        string path = Path.Combine(Application.temporaryCachePath, "caravan-check-" + Guid.NewGuid().ToString("N") + ".json");
        try
        {
            var game = CaravanModel.NewGame(path);
            Check(game.State.phase == "arrival", "new game arrival");
            game.Advance();
            Check(game.State.phase == "notice", "bank");
            game.Advance();
            var catalog = Enumerable.Range(2, 288).Select(game.Recipe).ToArray();
            Check(catalog.Count(r => !r.failed) == 145 && catalog.Count(r => r.failed) == 143, "workbook counts");
            Check(catalog.Select(r => (r.effect, r.target, r.element, r.prep)).Distinct().Count() == 288, "unique keys");

            // A prepared item stays in the tool until collected, including across reload.
            game.SetInfiniteIngredients(false);
            Move(game, "Caterpillar", CaravanModel.Cupboard, "Dry");
            Check(game.Available("Caterpillar") == 3 && game.Stock("Caterpillar") == 4 &&
                game.State.effect == "", "drying reserves one material without adding it to the crucible");
            Check(game.MoveIngredient("Bone", CaravanModel.Cupboard, "Dry") != "" && game.Available("Bone") == 4,
                "occupied processor rejects a second drop");
            game = CaravanModel.Load(path);
            Check(game.ToolOutput("Dry")?.material == "Caterpillar", "tool resumes with prepared output");
            Move(game, "Caterpillar", "Dry", "Extract");
            Move(game, "Caterpillar", "Extract", CaravanModel.Cauldron);
            Move(game, "Bone", CaravanModel.Cupboard, "Crush");
            Check(game.MoveIngredient("Bone", "Crush", CaravanModel.Cauldron) != "" &&
                game.ToolOutput("Crush")?.material == "Bone" && game.State.prep == "Dry" && game.State.extract,
                "conflicting preparation preserves both portions");
            game.ClearWorkbench();
            Check(game.Available("Caterpillar") == 4 && game.Available("Bone") == 4, "clearing releases reservations");
            // Original version-one saves recorded only the recipe slots and batch preparation.
            var old = game.State;
            old.version = 1;
            old.effect = "Caterpillar";
            old.target = "Bone";
            old.element = "Feather";
            old.prep = "Dry";
            old.extract = true;
            game.Save();
            game = CaravanModel.Load(path);
            Check(game.State.version == CaravanSave.CurrentVersion && game.State.portions.Count == 3 && game.Brew() &&
                game.State.brewedRow == 6 && game.State.brewedTemporary, "original unbrewed save resumes correctly");

            game = CaravanModel.NewGame(path);
            game.Advance();
            game.Advance();
            int openingGold = game.State.gold;
            Make(game, 6, true);
            Check(game.State.bottledTemporary && game.State.discoveries.Contains(6), "dry plus temporary, discovery");
            game.Discard();
            Make(game, 16);
            game.Discard();
            Make(game, 15, true);
            Check(!game.State.bottledTemporary, "failed brew cannot be temporary");
            game.Discard();
            Make(game, 8);
            Check(!game.State.discoveries.Contains(8) && !game.State.discoveries.Contains(15), "failure excluded");
            game.Discard();
            game = CaravanModel.Load(path);
            Check(game.State.discoveries.Count == 2 && game.State.gold == openingGold && game.State.served == 0,
                "untimed experiments persist independently");

            AcceptNext(game);
            game.Go("brewing");
            Make(game, 146);
            game.Go("counter");
            game = CaravanModel.Load(path);
            Check(game.State.bottledRow == 146 && game.State.phase == "accepted" && game.State.view == "counter",
                "active order and bottle survive reload");
            game.Serve();
            Check(game.State.lastOutcome == "wrong" && game.State.discoveries.Contains(146) &&
                game.State.settlements[0].payment == game.State.settlements[0].refund, "wrong brew, independent discovery and refund");
            game.Serve();
            Check(game.State.settlements.Count == 1, "idempotent delivery");
            game.Advance();
            AcceptNext(game);
            Make(game, 158);
            game.Serve();
            Check(game.State.flags.Contains("unicorn-hair.received"), "clockmaker reward");
            game.Advance();
            DeclineExtras(game);
            AcceptNext(game);
            Make(game, 134);
            game.Serve();
            Check(game.State.flags.Contains("thumbelina.born") && game.State.satisfied == 2, "helped the woman after failed elf");
            game.Advance();
            int stock = game.Stock("Moss");
            int balance = game.State.gold;
            Check(!game.Restock("Moss") && game.State.gold == balance, "no purchases with infinite stock");
            game.SetInfiniteIngredients(false);
            Check(game.Restock("Moss") && game.Stock("Moss") == stock + 1 && game.State.gold == balance - game.RestockPrice,
                "restock ledger");
            game.FinishDay();
            game = CaravanModel.Load(path);
            Check(game.State.phase == "news" && game.State.flags.Contains("thumbelina.born"), "positive newspaper checkpoint");

            game = CaravanModel.NewGame(path);
            game.Advance();
            game.Advance();
            AcceptNext(game);
            Make(game, 134);
            game.Serve();
            Check(game.State.lastOutcome == "correct" && game.State.discoveries.Count == 1, "gardener growth");
            game.Advance();
            AcceptNext(game);
            Check(game.Tick(999) && !game.Tick(1) && game.State.lastOutcome == "timeout", "single timeout");
            game.Advance();
            DeclineExtras(game);
            AcceptNext(game);
            game.Refuse();
            game.Refuse();
            Check(!game.State.flags.Contains("thumbelina.born") && game.State.settlements.Count == 3 + game.State.regularVisits.Count, "no flag on refusal");
            game.Advance();
            game.FinishDay();
            Check(game.State.phase == "news" && !game.State.flags.Contains("thumbelina.born"), "negative newspaper checkpoint");

            game = CaravanModel.NewGame(path);
            game.Advance();
            game.Advance();
            AcceptNext(game);
            game.Refuse();
            game.Advance();
            AcceptNext(game);
            game.Refuse();
            game.Advance();
            DeclineExtras(game);
            AcceptNext(game);
            Make(game, 8);
            game.Serve();
            Check(!game.State.flags.Contains("thumbelina.born") && game.State.lastOutcome == "failed" &&
                game.State.gold == openingGold, "old lady failure without prepayment");
            CheckTutorial(path);
            CheckServiceAndInventory(path);
            CheckRecipeMatrix();
            CheckLegacyAndRecovery(path);
            CheckLockedCheckpoint(path);
            CheckCampaignExtension(path);
            CheckRegularPool(path);
            CheckRelationships(path);
            CheckTenDays(path);
            return "Passed Day 1, four grades, both stock modes, 576 brews, tutorial, newspapers, save migration, registry, 128 draws, busy day, mid-order resume, 25-gold payments, loyalty, returns, Oz, demo boundary, both Day 10 schedules and all four endings.";
        }
        finally
        {
            foreach (string suffix in new[] { "", ".bak", ".tmp" })
                if (File.Exists(path + suffix)) File.Delete(path + suffix);
        }
    }

    static void CheckServiceAndInventory(string path)
    {
        var game = OpenNewShop(path);
        Check(game.State.infiniteIngredients, "infinite ingredients enabled by default");
        for (int i = 0; i < 6; i++) { Make(game, 134); game.Discard(); }
        Check(game.Stock("Moss") == 4, "unlimited experiments preserve inventory");
        game.SetInfiniteIngredients(false);
        for (int i = 0; i < 4; i++) { Make(game, 134); game.Discard(); }
        game = CaravanModel.Load(path);
        Check(!game.State.infiniteIngredients && game.Available("Moss") == 0, "limited stock persists");
        game.SetInfiniteIngredients(true);
        Make(game, 134);
        AcceptNext(game);
        game.Serve();
        Check(game.State.settlements.Single().grade == CaravanServiceGrade.Good && game.Stock("Moss") == 0,
            "pre-brew works at zero stock without earning speed credit");

        CaravanSettlement Deliver(int row, int seconds, bool temporaryOnly = false)
        {
            var test = OpenNewShop(path);
            AcceptNext(test);
            test.Customer.requireTemporary = temporaryOnly;
            test.Tick(seconds);
            Make(test, row);
            test.Tick(5);
            test.Serve();
            return CaravanModel.Load(path).State.settlements.Single();
        }
        var fast = Deliver(134, 30);
        Check(fast.grade == CaravanServiceGrade.Incredible && fast.fastBrew && !fast.perfectElement,
            "speed measured at brew, including boundary");
        Check(Deliver(134, 31).grade == CaravanServiceGrade.Good, "ordinary correct brew");
        var perfect = Deliver(209, 40);
        Check(perfect.grade == CaravanServiceGrade.Incredible && perfect.perfectElement && !perfect.fastBrew,
            "order-specific Element alternative qualifies without speed");
        Check(Deliver(209, 1, true).grade == CaravanServiceGrade.Poor &&
            Deliver(6, 1).grade == CaravanServiceGrade.Poor && Deliver(8, 1).grade == CaravanServiceGrade.Poor,
            "duration mismatch, unrelated Element and failed brew are poor even when fast");
        game = OpenNewShop(path);
        AcceptNext(game);
        game.Refuse();
        game.Advance();
        AcceptNext(game);
        game.Tick(61);
        Check(game.State.settlements[0].grade == CaravanServiceGrade.Refused &&
            game.State.settlements[1].grade == CaravanServiceGrade.Poor, "neutral refusal and poor timeout");
    }

    static void CheckRecipeMatrix()
    {
        var campaign = CaravanContent.Load();
        var rows = Enumerable.Range(2, 288).Select(campaign.Recipes.Row);
        foreach (var recipe in rows)
        foreach (bool extract in new[] { false, true })
        {
            var game = new CaravanSession(campaign, campaign.Begin(), 1);
            game.SetInfiniteIngredients(false);
            game.Advance();
            game.Advance();
            Make(game, recipe.row, extract);
            Check(game.State.bottledTemporary == (extract && !recipe.failed) &&
                game.State.discoveries.Contains(recipe.row) == !recipe.failed &&
                game.Stock(recipe.effect) == campaign.FirstDay.startingStock - 1,
                $"duration, discovery and consumption at row {recipe.row}, extraction {extract}");
        }
    }

    static void CheckLegacyAndRecovery(string path)
    {
        // Actual v2 field names, with no day, visit, character, reward or story fields.
        string stock = string.Join(",", CaravanContent.Load().Begin().inventory.Select(item => JsonUtility.ToJson(item)));
        string json = @"{""version"":2,""index"":2,""phase"":""news"",""view"":""counter"",
            ""gold"":120,""thumbelina"":true,""unicornHair"":true,""tutorial"":6,
            ""settlements"":[{""encounterId"":""elf"",""outcome"":""correct""},
                {""encounterId"":""satyr"",""outcome"":""correct""},
                {""encounterId"":""lady"",""outcome"":""correct""}],
            ""portions"":[],""discoveries"":[134,158],""inventory"":[" + stock + "]}";
        File.WriteAllText(path, json);
        var game = CaravanModel.Load(path);
        Check(game.State.version == CaravanSave.CurrentVersion && game.Customer.id == "lady" &&
            game.State.settlements[1].reward == "Baby unicorn hair" && game.State.flags.Contains("unicorn-hair.received") &&
            game.Newspaper.headline == "A daughter as small as a thumb" && game.State.gold == 120 &&
            File.ReadAllText(path) == json, "legacy flags, receipt, paper and non-destructive read");
        game.Save();
        File.WriteAllText(path, "{}");
        var restored = CaravanModel.Load(path);
        Check(restored.State.phase == "news" && restored.State.gold == 120, "use backup after invalid primary");
        restored.Save();
        Check(File.ReadAllText(path + ".bak") == json && CaravanModel.Load(path).State.discoveries.Count == 2,
            "recovery retains good backup and current journal");
    }

    static void CheckLockedCheckpoint(string path)
    {
        var game = CaravanModel.NewGame(path);
        // Deny writes to the staging file on every platform, even those allowing a
        // rename over an open primary. Further clicks must supersede the stale save.
        using (File.Open(path + ".tmp", FileMode.Create, FileAccess.Write, FileShare.None))
        {
            game.Advance();
            game.Advance();
            game.RetrySave(1);
            Check(game.SavePending && game.State.phase == "waiting" && CaravanModel.Load(path).State.phase == "arrival",
                "locked checkpoint keeps the last complete primary and does not block play");
        }
        game.RetrySave(1);
        Check(!game.SavePending && CaravanModel.Load(path).State.phase == "waiting",
            "newest checkpoint lands after the lock is released");
    }

    static void CheckRegularPool(string path)
    {
        var content = CaravanContent.Load();
        var day = content.FirstDay;
        var catalog = JsonUtility.FromJson<CaravanCatalog>(Resources.Load<TextAsset>("CaravanRecipes").text);
        Check(content.Character("lady").kind == "lore" && content.Character("elf").kind == "regular",
            "registry separates regulars from lore");
        var counts = new System.Collections.Generic.HashSet<int>();
        var drawn = new System.Collections.Generic.HashSet<string>();
        for (int seed = 0; seed < 128; seed++)
        {
            var draw = content.Begin(new System.Random(seed));
            var queue = content.Schedule(day, draw);
            counts.Add(draw.regularVisits.Count);
            drawn.UnionWith(draw.regularVisits.Select(v => v.orderId));
            Check(queue.Length == 3 + draw.regularVisits.Count && queue[0].id == "elf" &&
                queue[1].id == "satyr" && queue.Last().id == "lady", "random slots preserve scheduled visits");
            Check(draw.regularVisits.Select(v => v.orderId).Distinct().Count() == draw.regularVisits.Count,
                "no duplicate order before pool refill");
        }
        Check(counts.SetEquals(new[] { 0, 1, 2 }) && drawn.SetEquals(day.regularPool.orders), "inclusive draws and coverage");

        var busy = JsonUtility.FromJson<CaravanDay>(JsonUtility.ToJson(day));
        busy.id = "busy";
        busy.number = 2;
        busy.regularPool.min = busy.regularPool.max = 7;
        busy.regularPool.afterVisits = new[] { "elf", "satyr" };
        var campaign = new CaravanCampaign(catalog, content.Registry, new[] { day, busy }, content.RegularOrders);
        var state = campaign.Begin(new System.Random(0));
        var visits = campaign.Schedule(busy, state);
        Check(visits.Length == 10 && visits.Select(v => v.id).Distinct().Count() == 10 &&
            visits.Last().id == "lady" && day.customers.Length == 3, "independent days and unique repeated visits");
        state.dayId = busy.id;
        var game = new CaravanSession(campaign, state, 1);
        var store = new CaravanSaveStore(path);
        game.Advance();
        game.Advance();
        int served = 0;
        foreach (var visit in visits)
        {
            Check(game.Customer.id == visit.id, "schedule in order");
            AcceptNext(game);
            if (visit.id.StartsWith("regular-", StringComparison.Ordinal))
            {
                game.Tick(7);
                store.Write(game.State);
                var reloaded = store.Read(campaign);
                game = new CaravanSession(campaign, reloaded, 1);
                Check(game.Customer.id == visit.id && game.Customer.request == visit.request &&
                    game.Profile.id == visit.profileId && game.State.remaining == 53, "saved order, pose and timer");
                int row = catalog.recipes.First(r => r.name == visit.acceptedEffect).row;
                Make(game, row);
                game.Serve();
                game.Serve();
                served++;
                Check(game.State.flags.Count == 0 && game.State.income == 25 * served,
                    "single regular payment with no story changes");
            }
            else game.Refuse();
            game.Advance();
        }
        Check(served == 7 && game.VisitsCompleted == 10 && game.State.phase == "summary", "busy ledger");
        var legacy = content.Begin();
        legacy.version = 4;
        legacy.regularVisits = null;
        store.Write(legacy);
        Check(store.Read(content).regularVisits.Count == 0, "older saves never gain visitors");

        bool Rejected()
        {
            try { new CaravanCampaign(catalog, content.Registry, new[] { busy }, content.RegularOrders); }
            catch (ArgumentException) { return true; }
            return false;
        }
        busy.regularPool.min = 8;
        Check(Rejected(), "invalid range rejected");
        busy.regularPool.min = 1;
        busy.regularPool.orders = new[] { "unknown" };
        Check(Rejected(), "missing template rejected");
        busy.regularPool.orders = day.regularPool.orders;
        content.RegularOrders.First().characterId = "lady";
        Check(Rejected(), "lore cannot enter random pool");
    }

    static void DeclineExtras(CaravanSession game)
    {
        while (game.State.phase == "waiting" && game.Character.kind == "regular")
        {
            AcceptNext(game);
            game.Refuse();
            game.Advance();
        }
        Check(game.Customer.id == "lady", "scheduled lore visit retained");
    }

    static void CheckRelationships(string path)
    {
        // Private schedules reuse the flower request and available poses. No test casting ships.
        var source = CaravanContent.Load();
        var day = source.FirstDay;
        day.regularPool = null;
        var template = day.customers[0];
        var catalog = JsonUtility.FromJson<CaravanCatalog>(Resources.Load<TextAsset>("CaravanRecipes").text);
        var store = new CaravanSaveStore(path);
        int serial = 0;
        CaravanEncounter Slot(string person, CaravanCondition when = null)
        {
            var slot = template.ForVisit("slot-" + ++serial);
            slot.characterId = person;
            slot.profileId = serial % 2 == 0 ? "satyr" : "elf";
            slot.when = when;
            return slot;
        }
        CaravanCampaign Build(params CaravanDay[] days) =>
            new CaravanCampaign(catalog, source.Registry, days, source.RegularOrders, source.Loyalty);
        CaravanSession Start(CaravanCampaign content)
        {
            var session = new CaravanSession(content, content.Begin(), 1);
            session.Advance();
            session.Advance();
            return session;
        }
        void Deliver(CaravanSession session, bool fast)
        {
            AcceptNext(session);
            if (!fast) session.Tick(31);
            Make(session, 134);
            session.Serve();
            session.Serve();
            session.Advance();
        }

        var dark = new CaravanCondition { reputation = "dark", loyal = new[] { "toad" } };
        var lost = new CaravanCondition { reputation = "normal", lost = new[] { "toad" } };
        var villains = new[] { "huntsman", "bad-wolf", "evil-queen", "sea-witch" };
        day.customers = Enumerable.Range(0, 5).Select(_ => Slot("toad"))
            .Concat(villains.SelectMany(id => new[] { Slot(id), Slot(id) }))
            .Concat(new[] { Slot("elf", lost), Slot("toad", dark), Slot("toad"), Slot("satyr", lost) }).ToArray();
        day.news = new[] { new CaravanArticle { headline = "Closed", body = "Test", when = lost } }
            .Concat(day.news).ToArray();
        var next = JsonUtility.FromJson<CaravanDay>(JsonUtility.ToJson(day));
        next.id = "test-next";
        next.number++;
        next.customers = new[] { Slot("toad"), Slot("dorothy") };
        var campaign = Build(day, next);
        var game = Start(campaign);
        var bonds = game.Relationships;
        Check(!bonds.Met.Any() && bonds.For("elf") == null && !bonds.CanVisit("thumbelina"), "new journey");
        for (int i = 0; i < 3; i++) Deliver(game, false);
        Deliver(game, true);
        var toad = bonds.For("toad");
        Check(toad.Good == 3 && toad.Incredible == 1 && !toad.Loyal && toad.Satisfied &&
            game.LastProfile(toad).id == "satyr", "separate grades, one identity across profiles");
        Deliver(game, false);
        Check(bonds.For("toad").Loyal && bonds.LoyalVillains == 1, "four Good");
        foreach (string id in villains)
        {
            Deliver(game, true);
            Check(!bonds.For(id).Loyal && !bonds.DarkReputation, "one Incredible and fewer than five villains");
            Deliver(game, true);
            Check(bonds.For(id).Loyal, "two Incredible");
        }
        Check(bonds.DarkReputation && bonds.LoyalVillains == 5 && game.Customer.when == dark &&
            game.VisitsCompleted == 13, "five distinct villains trigger dark visit");
        AcceptNext(game);
        game.Refuse();
        store.Write(game.State);
        game = new CaravanSession(campaign, store.Read(campaign), 1);
        bonds = game.Relationships;
        Check(game.State.phase == "reaction" && bonds.For("toad").Visits == 6 && !bonds.CanVisit("toad") &&
            !bonds.DarkReputation && bonds.LoyalVillains == 4, "refusal closes loyalty on resume");
        game.Advance();
        Check(game.Character.id == "satyr" && game.Customer.when == lost, "skip barred return");
        AcceptNext(game);
        game.Refuse();
        game.Advance();
        Check(game.Newspaper.headline == "Closed" && bonds.CanVisit("satyr") && bonds.Met.Count() == 5,
            "relationship article and no regular penalty");

        // Simulate the next day's entry point, including a fully ineligible day.
        game.State.dayId = next.id;
        game.State.visitId = next.customers[0].id;
        game.State.phase = "waiting";
        game = new CaravanSession(campaign, game.State, 1);
        store.Write(game.State);
        Check(game.State.phase == "summary" && game.VisitsCompleted == 0 &&
            store.Read(campaign)?.dayId == next.id, "no eligible visitors on later day, summary survives reload");

        var satisfied = new CaravanCondition { satisfied = new[] { "lady" } };
        day.customers = new[] { Slot("thumbelina"), Slot("lady"), Slot("thumbelina", satisfied),
            Slot("lion"), Slot("tin-man"), Slot("scarecrow"), Slot("dorothy"), Slot("wizard-of-oz"), Slot("dorothy") };
        game = Start(Build(day));
        Check(game.Character.id == "lady", "skip locked first visit");
        Deliver(game, false);
        Check(game.Character.id == "thumbelina", "satisfied mother unlocks Thumbelina");
        for (int i = 0; i < 4; i++) Deliver(game, true);
        Check(game.Character.id == "wizard-of-oz" && !game.Relationships.CanVisit("dorothy"), "Oz incomplete");
        Deliver(game, false);
        Check(game.Character.id == "dorothy" && game.VisitsCompleted == 6, "all four Oz contacts unlock Dorothy");
        foreach (bool timeout in new[] { false, true })
        {
            day.customers = new[] { Slot("lady"), Slot("lady"), Slot("thumbelina") };
            game = Start(Build(day));
            AcceptNext(game);
            if (timeout) game.Tick(61);
            else { Make(game, 2); game.Serve(); }
            game.Advance();
            Check(game.State.phase == "summary" && game.VisitsCompleted == 1 && game.Relationships.For("lady").Lost,
                "poor service blocks returns and dependent characters");
        }
    }

    static void CheckCampaignExtension(string path)
    {
        // Use private copies. These extra visits and flags never enter the shipped campaign.
        var original = CaravanContent.Load();
        var day = original.FirstDay;
        day.regularPool = null;
        var catalog = JsonUtility.FromJson<CaravanCatalog>(Resources.Load<TextAsset>("CaravanRecipes").text);
        Array.Reverse(catalog.recipes);
        var cast = day.customers.Select(c => original.Character(c.characterId)).ToList();
        cast.Add(new CaravanCharacter { id = "test-visitor", name = "Test visitor", kind = "lore", profileId = "elf" });
        var registry = new CaravanRegistry(cast, original.Registry.Profiles);
        CaravanEncounter Copy(string id, string person)
        {
            var visit = JsonUtility.FromJson<CaravanEncounter>(JsonUtility.ToJson(day.customers[0]));
            visit.id = id;
            visit.characterId = person;
            return visit;
        }

        var extra = Copy("guest", "test-visitor");
        extra.when = new CaravanCondition { none = new[] { "test.closed" } };
        extra.consequences = new[] { new CaravanConsequence { outcome = "refused", flags = new[] { "test.return" } } };
        var repeat = Copy("return", "elf");
        repeat.when = new CaravanCondition { all = new[] { "test.return" }, none = new[] { "test.closed" } };
        day.customers = day.customers.Concat(new[] { extra, repeat }).ToArray();
        day.news = new[] { new CaravanArticle { when = repeat.when, headline = "Test branch", body = "Test" } }
            .Concat(day.news).ToArray();
        var campaign = new CaravanCampaign(catalog, registry, new[] { day }, original.RegularOrders);
        var game = new CaravanSession(campaign, campaign.Begin(), 1);
        game.Advance();
        game.Advance();
        for (int i = 0; i < 4; i++)
        {
            if (i == 3) Check(game.Character.id == "test-visitor", "extra character definition");
            AcceptNext(game);
            game.Refuse();
            game.Advance();
        }
        Check(game.Customer.id == "return" && game.Character.id == "elf", "refusal opened a returning visit");
        var store = new CaravanSaveStore(path);
        store.Write(game.State);
        Array.Reverse(day.customers, 1, 4);
        campaign = new CaravanCampaign(catalog, registry, new[] { day }, original.RegularOrders);
        var resumed = new CaravanSession(campaign, store.Read(campaign), 1);
        Check(resumed.VisitIndex == 1 && resumed.Customer.id == "return", "resume by visit ID after reordering");
        AcceptNext(resumed);
        Make(resumed, 134);
        resumed.Serve();
        resumed.Serve();
        resumed.Advance();
        Check(resumed.State.phase == "summary" && resumed.VisitsCompleted == 5 &&
            resumed.State.settlements.Count(s => s.characterId == "elf") == 2 &&
            resumed.State.income == 30 && resumed.Newspaper.headline == "Test branch",
            "repeat visit pays once, rows survive reordering, prior visits stay closed");
        var blocked = campaign.Begin();
        blocked.flags.Add("test.closed");
        var alternate = new CaravanSession(campaign, blocked, 1);
        alternate.Advance();
        alternate.Advance();
        for (int i = 0; i < 3; i++)
        {
            AcceptNext(alternate);
            alternate.Refuse();
            alternate.Advance();
        }
        Check(alternate.State.phase == "summary" && alternate.VisitsCompleted == 3 &&
            alternate.Newspaper.headline == "An empty flowerpot", "gated visits skipped and fallback article chosen");
        repeat.id = extra.id;
        bool rejected = false;
        try { new CaravanCampaign(catalog, registry, new[] { day }, original.RegularOrders); }
        catch (ArgumentException e) { rejected = e.Message.Contains("duplicate visit"); }
        Check(rejected, "duplicate visit rejected before launching a journey");
    }

    private static void AcceptNext(CaravanSession game, bool guided = false)
    {
        Check(game.State.phase == "waiting", "next arrival");
        game.Advance();
        while (game.State.phase == "dialogue") game.Advance();
        game.Accept();
        if (!guided)
        {
            game.Go("brewing");
            game.SkipTutorial();
            game.Go("counter");
        }
        Check(game.State.phase == "accepted", "accepted order");
    }

    private static CaravanModel OpenNewShop(string path)
    {
        var game = CaravanModel.NewGame(path);
        game.Advance();
        game.Advance();
        return game;
    }

    private static void CheckTutorial(string path)
    {
        var game = OpenNewShop(path);
        Check(!game.TutorialActive, "the counter stays clear");
        game.Go("brewing");
        Check(game.TutorialActive && game.State.phase == "waiting", "first visit before the Elf starts the lesson");
        game.SkipTutorial();
        game.Go("counter");
        AcceptNext(game, guided: true);
        game.Go("brewing");
        game.Tick(2);
        Check(!game.TutorialActive && game.State.remaining == 58, "an earlier skip survives taking the Elf order");

        game = OpenNewShop(path);
        AcceptNext(game, guided: true);
        game.Tick(2);
        float remaining = game.State.remaining;
        game.Go("brewing");
        game.TurnTutorialPage(true);
        game = CaravanModel.Load(path);
        Check(game.TutorialActive && game.State.tutorialLine == 1, "mid-lesson Continue restores the page");
        game.TurnTutorialPage(false);
        Check(game.State.tutorialLine == 0, "the apprentice can reread a line");
        for (int i = 0; i < 20; i++)
        {
            Check(game.TutorialActive && game.State.tutorialLine == i, "one spoken line per page");
            game.Tick(120);
            game.TurnTutorialPage(true);
        }
        Check(game.State.remaining == remaining && game.State.discoveries.Count == 0 &&
            game.State.settlements.Count == 0 && game.State.portions.Count == 0, "reading leaves the order and ingredients intact");
        game = CaravanModel.Load(path);
        game.Go("counter");
        game.Go("brewing");
        game.Tick(3);
        Check(game.State.tutorial == CaravanTutorial.Completed && game.State.remaining == remaining - 3,
            "finishing hands back the ordinary timer without restarting the lesson");
        Make(game, 2);
        Check(game.CanServe && game.State.discoveries.Contains(2), "player can discover and offer their own choice");
        game.Discard();
        game.State.tutorial = (CaravanTutorial)4;
        game.Save();
        game = CaravanModel.Load(path);
        Check(game.TutorialActive && game.State.discoveries.Contains(2), "old guided brewery saves keep their discoveries");
        game.SkipTutorial();
        game = CaravanModel.Load(path);
        Check(!game.TutorialActive && game.State.tutorial == CaravanTutorial.Skipped, "skip persists");
    }

    private static void Make(CaravanSession game, int row, bool extract = false)
    {
        var recipe = game.Recipe(row);
        Check(!game.Brew(), "missing required materials");
        string source = CaravanModel.Cupboard;
        if (!string.IsNullOrEmpty(recipe.prep))
        {
            Move(game, recipe.effect, source, recipe.prep);
            source = recipe.prep;
        }
        if (extract)
        {
            Move(game, recipe.effect, source, "Extract");
            source = "Extract";
        }
        Move(game, recipe.effect, source, CaravanModel.Cauldron);
        Move(game, recipe.target, CaravanModel.Cupboard, CaravanModel.Cauldron);
        if (!string.IsNullOrEmpty(recipe.element)) Move(game, recipe.element, CaravanModel.Cupboard, CaravanModel.Cauldron);
        Check(game.Brew() && game.State.brewedRow == row && game.Bottle(), "brew and bottle row " + row);
    }

    private static void Move(CaravanSession game, string material, string from, string to)
    {
        string reason = game.MoveIngredient(material, from, to);
        Check(string.IsNullOrEmpty(reason), $"moving {material} from {from} to {to}: {reason}");
    }

    private static void Check(bool passed, string assertion)
    {
        if (!passed) throw new InvalidOperationException("Caravan check failed: " + assertion);
    }
}
