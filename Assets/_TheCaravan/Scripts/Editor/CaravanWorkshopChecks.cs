using System;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using UnityEditor;
using UnityEngine;

public static class CaravanWorkshopChecks
{
    [MenuItem("The Caravan/Verify campaign workshop")]
    static void Verify() => Debug.Log(Run());

    public static string Run()
    {
        void Assert(bool ok, string reason)
        {
            if (!ok) throw new InvalidOperationException(reason);
        }
        var data = new CaravanDrafts();
        data.Read(75);
        Assert(!data.Invalid, data.Report());
        bool rejected = false;
        try { data.Target(0); } catch (InvalidOperationException) { rejected = true; }
        Assert(rejected, "Day 1 must stay protected");
        foreach (string json in new[] { "{\"id\":1}", "{\"id\":\"x\",\"id\":\"y\"}", "{\"customres\":[]}" })
        {
            rejected = false;
            try { CaravanDrafts.Parse(json); }
            catch (Exception e) when (e is InvalidDataException or JsonException) { rejected = true; }
            Assert(rejected, "Bad JSON accepted  " + json);
        }

        var day = CaravanDrafts.Parse(data.Template(1));
        Assert(day.customers.Length == data.Slots[1].roster.Length, "Template lost slots");
        var sample = data.Demo.FirstDay.customers[0];
        for (int i = 0; i < day.customers.Length; i++)
        {
            var visit = sample.ForVisit("example-" + i);
            visit.profileId = "elf";
            visit.characterId = day.customers[i].characterId;
            day.customers[i] = visit;
        }
        day.news = new[] { data.Demo.FirstDay.news.Last() };
        string Serialize() => JsonConvert.SerializeObject(day, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore });
        string Preview()
        {
            var snapshot = new CaravanDrafts();
            snapshot.Read(75, 1, Serialize());
            return snapshot.Report();
        }
        string good = Preview();
        Assert(good.StartsWith("Content checks passed"), good);
        string scratch = Path.Combine(Application.temporaryCachePath, "workshop-" + Guid.NewGuid() + ".json");
        string backup = null;
        try
        {
            string first = Serialize();
            CaravanWorkshop.Stage(scratch, first);
            day.customers[0].request = "A revised test request";
            backup = CaravanWorkshop.Stage(scratch, Serialize());
            Assert(File.ReadAllText(backup) == first && CaravanDrafts.Parse(File.ReadAllText(scratch)).customers[0].request ==
                day.customers[0].request, "Staging replacement or backup failed");
        }
        finally
        {
            if (File.Exists(scratch)) File.Delete(scratch);
            if (File.Exists(backup)) File.Delete(backup);
        }
        var firstVisit = day.customers[0];
        firstVisit.when = new CaravanCondition { all = new[] { "never.set" } };
        Assert(Preview().Contains("No earlier outcome"), "Impossible flag was not detected");
        firstVisit.when = new CaravanCondition { loyal = new[] { "lady" } };
        Assert(Preview().Contains("insufficient for loyalty"), "Early loyalty was not detected");
        firstVisit.when = new CaravanCondition { lost = new[] { "lady" }, satisfied = new[] { "lady" } };
        Assert(Preview().Contains("open and lost"), "Contradictory relationship was not detected");
        firstVisit.when = null;
        firstVisit.consequences = new[] {
            new CaravanConsequence { outcome = "correct", flags = new[] { "approved" } },
            new CaravanConsequence { outcome = "refused", flags = new[] { "turned.away" } }
        };
        day.customers[1].when = new CaravanCondition { all = new[] { "approved", "turned.away" } };
        Assert(Preview().Contains("No combination"), "Mutually exclusive outcomes were treated as simultaneous");
        day.customers[1].when = null;
        firstVisit.id = day.customers[1].id;
        firstVisit.background = "unknown";
        firstVisit.acceptedEffect = "unknown";
        firstVisit.refusal = "";
        string report = Preview();
        Assert(report.Contains("Duplicate visit ID") && report.Contains("Missing background") &&
            report.Contains("No valid potion") && report.Contains("all five reactions"), "Missing batch diagnostics");
        var impossible = new CaravanDrafts();
        impossible.Demo.Loyalty.villains = 50;
        impossible.Read(75);
        Assert(impossible.Invalid && impossible.Report().Contains("Dark Magician is unreachable"), "Impossible ending was missed");
        foreach (CaravanStrategy strategy in Enum.GetValues(typeof(CaravanStrategy)))
        {
            string Sample(bool finite)
            {
                var run = new CaravanSimulation(data, strategy, 42, finite, 75);
                for (int i = 0; i < 4; i++) run.Run();
                return run.Report();
            }
            string result = Sample(false);
            Assert(result == Sample(false), "Seed mismatch " + strategy);
            Assert(!Sample(true).Contains("Stock shortages   0.00"), "Expected finite shortages for " + strategy);
        }
        return "Passed draft and backup round trip, demo protection, schema, art, orders, reachability, seven strategies, seed replay and stock limits.\n" + data.Report();
    }

    public static string Sample(int count, int seed = 42, string strategy = "Random")
    {
        var data = new CaravanDrafts();
        data.Read(75);
        var sim = new CaravanSimulation(data, Enum.Parse<CaravanStrategy>(strategy), seed, false, 75);
        for (int i = 0; i < count; i++) sim.Run();
        return sim.Report();
    }
}
