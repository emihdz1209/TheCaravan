using System;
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
        var drafts = new CaravanDrafts();
        drafts.Read(75);
        string profiles = string.Join(", ", drafts.Letters.OrderBy(id => id));
        string trials = string.Join(", ", drafts.Trials.OrderBy(id => id));
        return drafts.Report() +
            (profiles.Length == 0 ? "" : "\nPortraits pending   " + profiles) +
            (trials.Length == 0 ? "" : "\nOrders for review   " + trials);
    }
}
