using System;
using System.Linq;
using UnityEngine;

public static partial class CaravanModelChecks
{
    // Use the real calendar, conditions and Day 1. For unauthored days only, borrow an
    // existing request and portrait in memory. These fixtures never enter a player build.
    static CaravanCampaign TestCalendar()
    {
        var demo = CaravanContent.Load();
        var plan = CaravanCampaignReadiness.Plan();
        var catalog = JsonUtility.FromJson<CaravanCatalog>(Resources.Load<TextAsset>("CaravanRecipes").text);
        var plans = plan.days.Append(plan.darkFinale).ToArray();
        var days = plan.Bind(key =>
        {
            int index = Array.FindIndex(plans, p => p.resource == key);
            if (index == 0)
            {
                demo.FirstDay.regularPool = null;
                return demo.FirstDay;
            }
            var day = JsonUtility.FromJson<CaravanDay>(JsonUtility.ToJson(demo.FirstDay));
            day.id = key;
            day.number = Math.Min(index + 1, 10);
            day.customers = plans[index].roster.Select((id, i) =>
            {
                var visit = demo.FirstDay.customers[0].ForVisit("visit-" + i);
                visit.characterId = id;
                visit.profileId = "elf";
                return visit;
            }).ToArray();
            if (index == 1)
                day.regularPool = new CaravanRegularPool { min = 1, max = 1, afterVisits = new[] { "visit-0" },
                    orders = new[] { "thorn" } };
            return day;
        });
        return new CaravanCampaign(catalog, demo.Registry, days, demo.RegularOrders, demo.Loyalty, plan);
    }

    // Also used by the Play Mode driver to exercise screen transitions on disposable saves.
    public static CaravanModel PreviewCampaign(string path, string route)
    {
        var campaign = TestCalendar();
        var store = new CaravanSaveStore(path);
        var game = new CaravanSession(campaign, campaign.Begin(new System.Random(11)), 1);
        bool dark = route is "dark-magician" or "tramp";
        bool arrest = route == "scammer";
        game.Advance();
        game.Advance();
        for (int number = 1; number <= 10; number++)
        {
            Check(game.DayNumber == number, "one day per transition");
            int poor = game.State.settlements.Count(r => r.grade == CaravanServiceGrade.Poor);
            while (game.State.phase == "waiting")
            {
                AcceptNext(game);
                if (arrest)
                {
                    if (game.State.settlements.Count == 0) game.Refuse();
                    else { game.Tick(61); poor++; }
                    if (poor == 21)
                    {
                        Check(game.State.phase == "reaction" && number < 10 && campaign.Story.Arrested(game.State),
                            "twenty-one disappointments interrupt the campaign");
                        game.State.gold = 1800;
                        break;
                    }
                    Check(!campaign.Story.Arrested(game.State), "twenty poor and a refusal are safe");
                }
                else
                {
                    if (!dark) game.Tick(31);
                    var row = Enumerable.Range(2, 288).Select(game.Recipe)
                        .First(r => !r.failed && r.name == game.Customer.acceptedEffect);
                    Make(game, row.row, game.Customer.requireTemporary);
                    game.Serve();
                    Check(game.State.lastOutcome == "correct", "successful campaign delivery");
                }
                game.Advance();
            }
            if (arrest && poor == 21) break;
            Check(game.State.phase == "summary", "summary after scheduled customers");
            if (number == 10)
            {
                Check(!arrest && game.FinalDay && game.State.dayId == (dark ? "CaravanDay10Dark" : "CaravanDay10") &&
                    game.State.settlements.Any(r => r.dayId == game.State.dayId && r.characterId == "dorothy"),
                    "stable Day 10 fork and eligible Dorothy");
                // Set exact balance boundaries independently of unfinished order prices.
                game.State.gold = route == "tramp" ? 1399 : dark ? 1400 : 1425;
                break;
            }
            if (number == 1 && !arrest)
            {
                game.SetInfiniteIngredients(false);
                Check(game.Restock("Moss"), "evening stock purchase");
            }
            if (number == 2) Check(game.VisitsCompleted == 5, "daily random guest is preserved");
            game.FinishDay();
            Check(game.CanStartNextDay, "campaign newspaper offers tomorrow");
            if (route == "newspaper") break;
            int balance = game.State.gold;
            int receipts = game.State.settlements.Count;
            store.Write(game.State);
            game = new CaravanSession(campaign, store.Read(campaign), 1);
            game.StartNextDay();
            game.StartNextDay();
            Check(game.State.gold == balance && game.State.settlements.Count == receipts &&
                game.State.served == 0 && game.State.satisfied == 0 && game.State.spent == 0 &&
                game.State.income == 0 && game.VisitsCompleted == 0 && game.State.remaining == 0,
                "daily totals reset once and journey carries forward");
            if (number == 1 && !arrest)
            {
                Check(!game.State.infiniteIngredients && game.Stock("Moss") == 5 &&
                    game.State.flags.Contains("thumbelina.born") && game.State.discoveries.Contains(134) &&
                    game.Relationships.For("lady").Satisfied && game.State.tutorial == CaravanTutorial.Skipped,
                    "stock, story, discoveries, relationships and lesson carry over");
                game.SetInfiniteIngredients(true);
            }
            if (number == 9)
            {
                store.Write(game.State);
                game = new CaravanSession(campaign, store.Read(campaign), 1);
                Check(game.Relationships.DarkReputation == dark, "Day 10 reputation after Continue");
            }
        }
        store.Write(game.State);
        return new CaravanModel(campaign, store.Read(campaign), store);
    }

    static void CheckTenDays(string path)
    {
        var demo = CaravanContent.Load();
        Check(demo.Story == null && !demo.Begin().fullCampaign, "demo has no calendar");
        var state = demo.Begin();
        state.phase = "news";
        var demoSession = new CaravanSession(demo, state, 1);
        demoSession.StartNextDay();
        Check(demoSession.DayNumber == 1 && !demoSession.CanStartNextDay && demoSession.Ending == null &&
            state.phase == "news", "demo ends at the paper");

        string[] ids = { "scammer", "tramp", "dark-magician", "magician" };
        int[] remaining = { 1800, 1399, 0, 25 };
        for (int stars = 0; stars < ids.Length; stars++)
        {
            var game = PreviewCampaign(path, ids[stars]);
            if (stars == 0) game.Advance();
            else game.FinishDay();
            Check(game.Ending?.id == ids[stars] && game.Ending.stars == stars, "ending " + ids[stars]);
            var campaign = TestCalendar();
            var store = new CaravanSaveStore(path);
            var resumed = new CaravanSession(campaign, store.Read(campaign), 1);
            resumed.Advance();
            resumed.FinishDay();
            resumed.StartNextDay();
            Check(resumed.State.phase == "ending" && resumed.Ending.id == ids[stars] &&
                resumed.State.debtPaid == (stars < 2 ? 0 : 1400) && resumed.State.gold == remaining[stars] &&
                store.Read(demo) == null, "terminal save, single collection and demo isolation");
        }
    }
}
