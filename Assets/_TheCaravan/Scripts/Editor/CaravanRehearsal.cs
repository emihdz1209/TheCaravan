using System;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEngine;

// Editor-only bindings. A production load never sees the letter profile, trial formulas or payments.
[InitializeOnLoad]
public static class CaravanRehearsal
{
    const string Pending = "TheCaravan.StartRehearsal";
    const string PathToDraft = "Assets/_TheCaravan/Data/CaravanRehearsal.json";

    static CaravanRehearsal() => EditorApplication.playModeStateChanged += OnMode;

    [MenuItem("The Caravan/Play ten-day rehearsal")]
    public static void Play()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode ||
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != "DayOne")
        {
            EditorUtility.DisplayDialog("Campaign rehearsal", "Open DayOne in Edit Mode to start a separate rehearsal.", "OK");
            return;
        }
        var drafts = Snapshot();
        if (drafts == null) return;
        SessionState.SetBool(Pending, true);
        EditorApplication.isPlaying = true;
    }

    static CaravanDrafts Snapshot()
    {
        var drafts = new CaravanDrafts();
        drafts.Read(75);
        if (!drafts.Invalid && drafts.Estimates.Count == 0) return drafts;
        Debug.LogError("Rehearsal needs every staged day. " + drafts.Report());
        return null;
    }

    static void OnMode(PlayModeStateChange change)
    {
        if (!SessionState.GetBool(Pending, false)) return;
        if (change == PlayModeStateChange.EnteredEditMode) SessionState.EraseBool(Pending);
        if (change != PlayModeStateChange.EnteredPlayMode) return;
        SessionState.EraseBool(Pending);
        var drafts = Snapshot();
        if (drafts == null) { EditorApplication.isPlaying = false; return; }
        var host = UnityEngine.Object.FindAnyObjectByType<CaravanGame>();
        host.OpenRehearsal(drafts.Campaign, Path.GetFullPath("Library/CaravanRehearsal/journey.json"));
    }

    internal static CaravanCampaign AddPost(CaravanCampaign demo, CaravanCatalog catalog)
    {
        var post = new CaravanPortrait {
            id = "rehearsal-post", voice = "female", width = 750, height = 825,
            introduction = "order", request = "order", correct = "order", refused = "order", failed = "order"
        };
        var registry = new CaravanRegistry(demo.Registry.Characters, demo.Registry.Profiles.Append(post));
        return new CaravanCampaign(catalog, registry, new[] { demo.FirstDay }, demo.RegularOrders, demo.Loyalty);
    }

    internal static void Prepare(CaravanDrafts drafts, CaravanDay day)
    {
        var patches = JObject.Parse(File.ReadAllText(PathToDraft))["patches"].ToDictionary(p => (string)p["id"]);
        foreach (var visit in day.customers ?? Array.Empty<CaravanEncounter>())
        {
            var person = drafts.Demo.Character(visit.characterId);
            if (string.IsNullOrEmpty(visit.profileId) && string.IsNullOrEmpty(person.profileId))
            {
                visit.profileId = "rehearsal-post";
                drafts.Letters.Add(person.id);
            }
            if (string.IsNullOrEmpty(visit.id) || !patches.TryGetValue(visit.id, out var patch)) continue;
            if (string.IsNullOrEmpty(visit.acceptedEffect))
            {
                int row = (int)patch["row"];
                var recipe = drafts.Demo.Recipes.Row(row);
                if (recipe == null || recipe.failed) throw new InvalidDataException("Invalid rehearsal row for " + visit.id);
                visit.acceptedEffect = recipe.name;
                drafts.Trials.Add(visit.id);
            }
            if (visit.price == -1 && (int)patch["price"] > 0)
            {
                visit.price = (int)patch["price"];
                drafts.Trials.Add(visit.id);
            }
        }
    }
}
