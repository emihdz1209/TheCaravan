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
            return "Passed Day 1 model checks: 288 formulas, preparation and discovery, all customer outcomes, both newspapers, and the first brewery lesson with timer, repeat visits, skip, and save migration.";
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
