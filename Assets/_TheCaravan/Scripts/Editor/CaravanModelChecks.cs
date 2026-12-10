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
            Check(game.State.version == 2 && game.State.portions.Count == 3 && game.Brew() &&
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
            Check(game.State.unicornHair, "clockmaker reward");
            game.Advance();
            AcceptNext(game);
            Make(game, 134);
            game.Serve();
            Check(game.State.thumbelina && game.State.satisfied == 2, "helped the woman after failed elf");
            game.Advance();
            int stock = game.Stock("Moss");
            int balance = game.State.gold;
            Check(game.Restock("Moss") && game.Stock("Moss") == stock + 1 && game.State.gold == balance - game.RestockPrice,
                "restock ledger");
            game.FinishDay();
            game = CaravanModel.Load(path);
            Check(game.State.phase == "news" && game.State.thumbelina, "positive newspaper checkpoint");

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
            Check(!game.State.thumbelina && game.State.settlements.Count == 3, "no flag on refusal");
            game.Advance();
            game.FinishDay();
            Check(game.State.phase == "news" && !game.State.thumbelina, "negative newspaper checkpoint");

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
            Check(!game.State.thumbelina && game.State.lastOutcome == "failed" &&
                game.State.gold == openingGold, "old lady failure without prepayment");
            CheckTutorial(path);
            return "Passed Day 1 model checks: 288 formulas, preparation and discovery, all customer outcomes, both newspapers, and the Elf tutorial with retry, journal, timer, restock, skip, and save migration.";
        }
        finally
        {
            foreach (string suffix in new[] { "", ".bak", ".tmp" })
                if (File.Exists(path + suffix)) File.Delete(path + suffix);
        }
    }

    private static void AcceptNext(CaravanModel game, bool guided = false)
    {
        Check(game.State.phase == "waiting", "next arrival");
        game.Advance();
        while (game.State.phase == "dialogue") game.Advance();
        if (!guided) game.SkipTutorial();
        game.Accept();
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
        Check(game.State.tutorial == CaravanTutorial.Pending && !game.TutorialActive, "new lesson only begins with a request");
        AcceptNext(game, guided: true);
        game.Go("brewing");
        Check(game.State.tutorial == CaravanTutorial.Roles, "arriving in the lab starts the roles lesson");
        float remaining = game.State.remaining;
        game.Tick(120);
        Check(game.State.remaining == remaining, "first order timer is paused in the model");
        int startingStock = game.Stock("Caterpillar");
        Check(!game.Brew() && game.Stock("Caterpillar") == startingStock && game.State.discoveries.Count == 0, "incomplete ingredients are free to change");
        game.AcknowledgeIngredientRoles();
        CheckTutorialRetries(game);

        Make(game, 134);
        game.Go("counter");
        game = CaravanModel.Load(path);
        Check(game.TutorialActive && game.State.tutorial == CaravanTutorial.Journal && game.TutorialJournalRow == 134 &&
            game.State.bottledRow == 134 && game.State.remaining == remaining, "saved order and bottle guide the player to their journal");
        game.InspectTutorialRecipe(2);
        game.Serve();
        Check(game.State.settlements.Count == 0, "an earlier discovery does not satisfy the journal step");
        game.InspectTutorialRecipe(134);
        game = CaravanModel.Load(path);
        Check(game.State.tutorial == CaravanTutorial.Delivery && game.CanServe, "reviewing the matching discovery persists");
        game.Serve();
        game.Serve();
        Check(game.State.settlements.Count == 1 && game.ShowTutorialClosingLine && game.State.lastOutcome == "correct",
            "delivery resolves once through the Elf encounter");
        game = CaravanModel.Load(path);
        game.Advance();
        AcceptNext(game);
        float satyrTime = game.State.remaining;
        game.Tick(3);
        Check(game.State.remaining == satyrTime - 3 && !game.TutorialActive, "later orders use the ordinary timer");

        game = OpenNewShop(path);
        Make(game, 134);
        game.InspectTutorialRecipe(134);
        AcceptNext(game, guided: true);
        game.Go("brewing");
        Check(game.State.tutorial == CaravanTutorial.Delivery && game.CanServe &&
            game.State.discoveries.Count == 1, "a prebrewed and already reviewed potion carries through to delivery");

        game = OpenNewShop(path);
        AcceptNext(game, guided: true);
        game.Go("brewing");
        Move(game, "Caterpillar", CaravanModel.Cupboard, CaravanModel.Cauldron);
        int gold = game.State.gold;
        game.SkipTutorial();
        game = CaravanModel.Load(path);
        remaining = game.State.remaining;
        game.Tick(5);
        Check(game.State.tutorial == CaravanTutorial.Skipped && game.State.remaining == remaining - 5 &&
            game.State.effect == "Caterpillar" && game.State.gold == gold && game.State.settlements.Count == 0 &&
            game.State.discoveries.Count == 0, "skipping restores timing and preserves the pending order and ingredients");

        game = OpenNewShop(path);
        AcceptNext(game, guided: true);
        File.WriteAllText(path, System.Text.RegularExpressions.Regex.Replace(File.ReadAllText(path), "\"tutorial\":\\d+,", ""));
        game = CaravanModel.Load(path);
        Check(game.State.tutorial == CaravanTutorial.Skipped && !game.TutorialActive, "existing accepted order retains legacy timing");
    }

    private static void CheckTutorialRetries(CaravanModel game)
    {
        Make(game, 8);
        Check(game.State.discoveries.Count == 0 && !game.CanServe, "failed brew is excluded from discoveries");
        game.Discard();
        while (game.Stock("Caterpillar") > 0)
        {
            Make(game, 2);
            Check(!game.CanServe && game.State.discoveries.Count == 1 &&
                game.State.discoveries.Contains(2), "wrong named result stays in the journal once");
            game.Discard();
        }
        int balance = game.State.gold;
        Check(game.Restock("Caterpillar") && game.Stock("Caterpillar") == 1 &&
            game.State.gold == balance - game.RestockPrice && !game.Restock("Caterpillar"),
            "the existing price buys one depleted ingredient without duplicate stock or charges");
    }

    private static void Make(CaravanModel game, int row, bool extract = false)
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

    private static void Move(CaravanModel game, string material, string from, string to)
    {
        string reason = game.MoveIngredient(material, from, to);
        Check(string.IsNullOrEmpty(reason), $"moving {material} from {from} to {to}: {reason}");
    }

    private static void Check(bool passed, string assertion)
    {
        if (!passed) throw new InvalidOperationException("Caravan check failed: " + assertion);
    }
}
