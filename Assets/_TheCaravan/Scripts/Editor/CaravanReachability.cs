using System;
using System.Collections.Generic;
using System.Linq;

// Forward upper bounds. Allow every outcome of each possible visit, even when they
// are mutually exclusive. A failed bound proves impossibility, a pass is inconclusive.
internal sealed class CaravanReachability
{
    readonly CaravanDrafts data;
    readonly Dictionary<string, int> opportunities = new Dictionary<string, int>();
    readonly HashSet<string> flags = new HashSet<string>();
    readonly List<string[][]> alternatives = new List<string[][]>();
    bool unknownFlags;
    long gold, visitors;

    CaravanReachability(CaravanDrafts data)
    {
        this.data = data;
        gold = data.Days[0].startingGold;
        foreach (var c in data.Demo.Registry.Characters) opportunities.Add(c.id, 0);
    }

    static string[] OrEmpty(string[] ids) => ids ?? Array.Empty<string>();
    bool Loyal(string id) => opportunities[id] >= Math.Min(data.Demo.Loyalty.good, data.Demo.Loyalty.incredible);
    int Villains => data.Demo.Registry.Characters.Count(p => p.villain && Loyal(p.id));

    // Explore only flags mentioned by this condition. Each earlier order has at most
    // one outcome. We allow it to be skipped, so a failed search is conclusive.
    bool CompatibleFlags(string[] required, string[] forbidden)
    {
        int goal = (1 << required.Length) - 1;
        var possible = new HashSet<int> { 0 };
        foreach (var visit in alternatives)
        {
            var previous = possible.ToArray();
            foreach (var result in visit)
            {
                if (result.Intersect(forbidden).Any()) continue;
                int mask = 0;
                for (int i = 0; i < required.Length; i++)
                    if (result.Contains(required[i])) mask |= 1 << i;
                if (mask == 0) continue;
                foreach (var before in previous)
                {
                    if ((before | mask) == goal) return true;
                    possible.Add(before | mask);
                }
            }
        }
        return false;
    }

    string Block(CaravanCondition rule, string context, CaravanCharacter person = null)
    {
        var required = OrEmpty(person?.requiresSatisfied).Concat(OrEmpty(rule?.satisfied)).Concat(OrEmpty(rule?.loyal));
        var lost = OrEmpty(rule?.lost);
        if (lost.Contains(person?.id)) return "A lost customer cannot return";
        if (required.Intersect(lost).Any()) return "Requires the same relationship open and lost";
        foreach (string id in required.Concat(lost))
            if (opportunities[id] == 0) return "No earlier eligible visit for " + id;
        foreach (string id in OrEmpty(rule?.loyal))
            if (!Loyal(id)) return $"Only {opportunities[id]} earlier visits for {id}, insufficient for loyalty";
        if (rule?.reputation == "dark" && Villains < data.Demo.Loyalty.villains)
            return $"At most {Villains} loyal villains before this point";
        var needed = OrEmpty(rule?.all).Distinct().ToArray();
        foreach (string flag in needed)
        {
            if (OrEmpty(rule.none).Contains(flag)) return "Flag required and forbidden  " + flag;
            if (!unknownFlags && !flags.Contains(flag)) return "No earlier outcome sets " + flag;
            if (!flags.Contains(flag)) data.Notes.Add($"CHECK {context}   No known source for {flag}. Earlier drafts still missing.");
        }
        if (needed.Length > 12) data.Notes.Add("CHECK " + context + "   More than 12 flags. Joint search omitted.");
        else if (!unknownFlags && needed.Length > 0 && !CompatibleFlags(needed, OrEmpty(rule.none)))
            return "No combination of earlier service outcomes can produce these flags together";
        return null;
    }

    void Day(int index)
    {
        var day = data.Days[index];
        var extra = day.regularPool?.max ?? 0;
        gold += 25L * extra;
        visitors += extra;
        unknownFlags |= data.Estimates.Contains(index);
        foreach (var visit in day.customers)
        {
            var person = data.Demo.Character(visit.characterId);
            string reason = Block(visit.when, day.id + " / " + visit.id, person);
            if (reason != null)
            {
                data.Notes.Add($"ERROR {day.id} / {visit.id}   Unreachable. {reason}");
                continue;
            }
            visitors++;
            gold += (long)visit.price + visit.tip;
            opportunities[person.id]++;
            if (visit.consequences?.Length > 0)
            {
                var outcomes = visit.consequences.Select(c => OrEmpty(c.flags)).ToArray();
                alternatives.Add(outcomes);
                foreach (var outcome in outcomes) flags.UnionWith(outcome);
            }
        }
        if (day.number == 10) return;
        bool unconditional = false;
        foreach (var article in day.news)
        {
            string reason = unconditional ? "Earlier unconditional article wins" : Block(article.when, day.id + " / " + article.headline);
            if (reason != null) data.Notes.Add($"ERROR {day.id} / {article.headline}   Unreachable. {reason}");
            unconditional |= CaravanCondition.Unconditional(article.when);
        }
    }

    internal static void Check(CaravanDrafts data)
    {
        var normal = new CaravanReachability(data);
        var dark = new CaravanReachability(data);
        for (int i = 0; i < 9; i++) normal.Day(i);
        var rules = data.Demo.Loyalty;
        data.Notes.Add($"Before Day 10   at most {normal.Villains} loyal villains, {rules.villains} required.");
        if (normal.Villains < rules.villains)
            data.Notes.Add("ERROR Dark Day 10 cannot open. Schedule more villain returns or adjust loyalty.");
        foreach (var person in data.Demo.Registry.Characters.Where(c => c.villain))
        {
            int count = normal.opportunities[person.id];
            if (count > 0 && count < rules.good)
                data.Notes.Add($"{person.name}   {count} visits by Day 9. " +
                    (count < rules.incredible ? "Loyalty impossible by then." : "Requires Incredible service for loyalty."));
        }
        foreach (var item in normal.opportunities) dark.opportunities[item.Key] = item.Value;
        dark.flags.UnionWith(normal.flags);
        dark.alternatives.AddRange(normal.alternatives);
        dark.unknownFlags = normal.unknownFlags;
        dark.gold = normal.gold;
        dark.visitors = normal.visitors;
        normal.Day(9);
        dark.Day(10);
        if (Math.Max(normal.Villains, dark.Villains) < rules.villains)
            data.Notes.Add("ERROR Dark Magician is unreachable. Too few villains can become loyal.");
        if (data.Estimates.Count == 0)
        {
            if (Math.Max(normal.gold, dark.gold) < data.Plan.debt)
                data.Notes.Add("ERROR Both paid endings are unreachable even with maximum payments and tips.");
            if (Math.Max(normal.visitors, dark.visitors) <= data.Plan.poorLimit)
                data.Notes.Add("ERROR Scammer is unreachable even if every customer is disappointed.");
        }
        else data.Notes.Add("Incomplete calendar. Earlier missing days may introduce flags. Gold and traffic bounds deferred.");
    }
}
