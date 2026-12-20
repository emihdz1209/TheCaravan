using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

// Staged content lives beside Resources until it is approved for the full build.
public static class CaravanCampaignReadiness
{
    const string Data = "Assets/_TheCaravan/Data/";

    static TextAsset Source(string key) =>
        AssetDatabase.LoadAssetAtPath<TextAsset>(Data + key + ".json") ?? Resources.Load<TextAsset>(key);

    public static CaravanTenDays Plan()
    {
        var source = Source("CaravanTenDays");
        if (!source) throw new InvalidOperationException("Missing CaravanTenDays.json");
        return JsonUtility.FromJson<CaravanTenDays>(source.text);
    }

    [MenuItem("The Caravan/Check ten-day content")]
    public static void Report() => Debug.Log(Inspect());

    public static string Inspect()
    {
        var current = CaravanContent.Load();
        var plan = Plan();
        var catalog = JsonUtility.FromJson<CaravanCatalog>(Resources.Load<TextAsset>("CaravanRecipes").text);
        var notes = new List<string>();
        var uncast = new HashSet<string>();
        var complete = new List<CaravanDay>();
        var slots = plan.days.Append(plan.darkFinale).ToArray();
        for (int i = 0; i < slots.Length; i++)
        {
            var slot = slots[i];
            var source = Source(slot.resource);
            if (!source)
            {
                notes.Add(slot.resource + ".json needed");
                foreach (string id in slot.roster)
                    if (string.IsNullOrEmpty(current.Character(id).profileId)) uncast.Add(id);
                continue;
            }
            try
            {
                var day = JsonUtility.FromJson<CaravanDay>(source.text);
                if (day.number != Math.Min(i + 1, 10) || day.customers == null ||
                    !slot.roster.SequenceEqual(day.customers.Select(v => v?.characterId)))
                    throw new ArgumentException("Check day number and scheduled cast against the calendar.");
                _ = new CaravanCampaign(catalog, current.Registry, new[] { day }, current.RegularOrders, current.Loyalty);
                complete.Add(day);
            }
            catch (ArgumentException e) { notes.Add(slot.resource + " — " + e.Message); }
        }
        if (complete.Count == slots.Length)
            _ = new CaravanCampaign(catalog, current.Registry, complete.ToArray(), current.RegularOrders, current.Loyalty, plan);
        if (uncast.Count > 0) notes.Add("Need a default or visit profile for " + string.Join(", ", uncast.OrderBy(id => id)));
        notes.Insert(0, $"{complete.Count} of {slots.Length} schedules validated, including both Day 10 variants.");
        return string.Join("\n", notes);
    }
}
