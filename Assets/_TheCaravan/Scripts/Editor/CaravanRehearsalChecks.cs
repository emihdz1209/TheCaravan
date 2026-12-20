using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static partial class CaravanModelChecks
{
    [MenuItem("The Caravan/Verify staged campaign")]
    static void VerifyStaged() => Debug.Log(CheckStaged());

    // Exercise the staged orders without granting cash, unlocking visits or overriding grades.
    public static string CheckStaged()
    {
        var data = new CaravanDrafts();
        data.Read(75);
        Check(!data.Invalid && data.Estimates.Count == 0, data.Report());
        string path = Path.Combine(Application.temporaryCachePath, "season-" + Guid.NewGuid() + ".json");
        var campaign = data.Campaign;
        var store = new CaravanSaveStore(path);
        int receipts = 0;
        try
        {
            foreach (string route in new[] { "scammer", "tramp", "dark-magician", "magician" })
            {
                var game = new CaravanSession(campaign, campaign.Begin(new System.Random(12)), 1);
                game.Advance();
                game.Advance();
                for (int i = 1; i <= 10; i++)
                {
                    Check(game.DayNumber == i, "staged schedule order");
                    while (game.State.phase == "waiting")
                    {
                        var visit = game.Customer;
                        int prior = game.State.settlements.Count;
                        AcceptNext(game);
                        if (route == "tramp" || (route == "magician" && visit.id == "rose-prince") ||
                            (route == "dark-magician" && visit.id == "queen-apple"))
                        {
                            game.Refuse();
                            if (game.State.reconsidering)
                            {
                                Check(game.State.phase == "requested" && prior == game.State.settlements.Count,
                                    "first response retains the order");
                                store.Write(game.State);
                                game = new CaravanSession(campaign, store.Read(campaign), 1);
                                Check(game.State.reconsidering, "second request survives reload");
                                if (game.UnderDecree)
                                {
                                    game.Refuse();
                                    Check(game.State.phase == "requested", "decree is compulsory");
                                }
                                game.Accept();
                            }
                        }
                        if (game.State.phase == "accepted")
                        {
                            bool mistake = route == "scammer";
                            if (route == "magician") game.Tick(31);
                            int row = data.Catalog.recipes.First(r => !r.failed &&
                                (mistake ? r.name != visit.acceptedEffect && !(visit.perfectRows?.Contains(r.row) ?? false)
                                    : r.name == visit.acceptedEffect)).row;
                            Make(game, row, visit.requireTemporary);
                            game.Serve();
                            var receipt = game.State.settlements.Last();
                            if (game.UnderDecree) Check(receipt.payment + receipt.tip == 0, "no payment under decree");
                            if (mistake && visit.id == "huntsman-proof")
                                Check(receipt.payment == 50 && receipt.refund == 50 && receipt.fine == 25, "refund plus surcharge");
                        }
                        Check(game.State.phase == "reaction" && game.State.settlements.Count == prior + 1, "one receipt");
                        game.Advance();
                    }
                    if (game.State.phase == "ending") break;
                    game.FinishDay();
                    if (game.FinalDay) break;
                    Check(game.State.phase == "news" && game.Newspaper != null, "morning edition");
                    store.Write(game.State);
                    game = new CaravanSession(campaign, store.Read(campaign), 1);
                    game.StartNextDay();
                }
                Check(game.Ending?.id == route, "staged " + route);
                if (route == "scammer") Check(game.State.settlements.Count == 21, "early arrest");
                if (route == "tramp") Check(!game.State.settlements.Any(s => s.characterId == "dorothy"), "Dorothy locked");
                store.Write(game.State);
                Check(store.Read(campaign).endingId == route, "ending persists");
                receipts += game.State.settlements.Count;
            }
            return $"Staged campaign passed. Four earned endings, {receipts} receipts, decree and Queen reloads, both finales.";
        }
        finally
        {
            foreach (string suffix in new[] { "", ".tmp", ".bak" })
                if (File.Exists(path + suffix)) File.Delete(path + suffix);
        }
    }
}
