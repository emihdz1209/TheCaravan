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
            return "Passed Day 1 model checks: 288 formulas, category validation, dry/crush, temporary, failures, discovery, experimentation, reload, all three customers, correct/wrong/refused/failed/timeout, settlement, shop, both newspaper states.";
        }
        finally
        {
            foreach (string suffix in new[] { "", ".bak", ".tmp" })
                if (File.Exists(path + suffix)) File.Delete(path + suffix);
        }
    }

    private static void AcceptNext(CaravanModel game)
    {
        Check(game.State.phase == "waiting", "next arrival");
        game.Advance();
        while (game.State.phase == "dialogue") game.Advance();
        game.Accept();
        Check(game.State.phase == "accepted", "accepted order");
    }

    private static void Make(CaravanModel game, int row, bool extract = false)
    {
        var recipe = game.Recipe(row);
        Check(!game.Brew(), "missing required materials");
        game.Select(recipe.effect);
        game.Select(recipe.target);
        if (!string.IsNullOrEmpty(recipe.element)) game.Select(recipe.element);
        if (!string.IsNullOrEmpty(recipe.prep)) game.Prepare(recipe.prep);
        if (extract) game.Prepare("Extract");
        Check(game.Brew() && game.State.brewedRow == row && game.Bottle(), "brew and bottle row " + row);
    }

    private static void Check(bool passed, string assertion)
    {
        if (!passed) throw new InvalidOperationException("Caravan check failed: " + assertion);
    }
}
