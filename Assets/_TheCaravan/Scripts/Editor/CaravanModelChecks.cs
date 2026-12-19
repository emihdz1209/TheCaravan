using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

// Run from the Editor menu or via Unity Pipeline script eval. Never touches a player's save.
public static class CaravanModelChecks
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
            AcceptNext(game);
            game.Refuse();
            game.Refuse();
            Check(!game.State.flags.Contains("thumbelina.born") && game.State.settlements.Count == 3, "no flag on refusal");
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
            return "Passed Day 1, all four service grades, timed and Element perfection, both stock modes, 576 brews, tutorial, newspapers, save migration and recovery, returning visitors and branches.";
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

    static void CheckCampaignExtension(string path)
    {
        // Use private copies. These extra visits and flags never enter the shipped campaign.
        var original = CaravanContent.Load();
        var day = original.FirstDay;
        var catalog = JsonUtility.FromJson<CaravanCatalog>(Resources.Load<TextAsset>("CaravanRecipes").text);
        Array.Reverse(catalog.recipes);
        var cast = day.customers.Select(c => original.Character(c.characterId)).ToList();
        cast.Add(new CaravanCharacter { id = "test-visitor", name = "Test visitor" });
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
        var campaign = new CaravanCampaign(catalog, cast.ToArray(), new[] { day });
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
        campaign = new CaravanCampaign(catalog, cast.ToArray(), new[] { day });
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
        try { new CaravanCampaign(catalog, cast.ToArray(), new[] { day }); }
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
