using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public sealed class CaravanSaveStore
{
    readonly string path;
    bool recovered;
    string pending;
    float retryIn;
    public bool Pending => pending != null;

    public CaravanSaveStore(string path) => this.path = Path.GetFullPath(path);

    public static string DefaultPath
    {
        get
        {
            string directory = Environment.GetEnvironmentVariable("THE_CARAVAN_SAVE_DIRECTORY");
            return Path.Combine(string.IsNullOrEmpty(directory) ? Application.persistentDataPath : directory,
                CaravanContent.FullCampaign ? "caravan-campaign.json" : "caravan-day1-v1.json");
        }
    }

    public CaravanSave Read(CaravanCampaign campaign)
    {
        foreach (string candidate in new[] { path, path + ".bak" })
        {
            if (!File.Exists(candidate)) continue;
            try
            {
                string json = File.ReadAllText(candidate);
                var state = JsonUtility.FromJson<CaravanSave>(json);
                if (state == null || state.version < 1 || state.version > CaravanSave.CurrentVersion) continue;
                if (state.version < 3 && !Upgrade(json, state, campaign)) continue;
                // Existing journeys retain their authored queue. Only new games draw guests.
                if (state.version < 5) state.regularVisits = new List<CaravanRegularVisit>();
                if (!Valid(state, campaign)) continue;
                if (state.version < 4)
                {
                    state.infiniteIngredients = true;
                    foreach (var receipt in state.settlements)
                        receipt.GradeService(receipt.tip > 0, false);
                }
                state.version = CaravanSave.CurrentVersion;
                recovered = candidate != path;
                return state;
            }
            catch (IOException) { }
            catch (ArgumentException) { }
        }
        return null;
    }

    public void Write(CaravanSave state)
    {
        // Rapid dialogue clicks can overlap a Windows reader holding the last file.
        // Keep only the most recent complete checkpoint and never block the input thread.
        pending = JsonUtility.ToJson(state);
        Flush();
    }

    public void Retry(float elapsed)
    {
        if (!Pending) return;
        retryIn -= elapsed;
        if (retryIn <= 0) Flush();
    }

    void Flush()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            string temp = path + ".tmp";
            File.WriteAllText(temp, pending);
            // Do not rotate a corrupt primary over the healthy backup used for Continue.
            if (File.Exists(path)) File.Replace(temp, path, recovered ? null : path + ".bak");
            else File.Move(temp, path);
            recovered = false;
            pending = null;
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            retryIn = .5f;
        }
    }

    // Only the legacy file adapter needs to know Day 1's original positions and booleans.
    [Serializable]
    class Legacy
    {
        public int index = 0;
        public bool thumbelina = false, unicornHair = false;
    }

    static readonly string[] OriginalVisits = { "elf", "satyr", "lady" };

    static bool Upgrade(string json, CaravanSave state, CaravanCampaign campaign)
    {
        var old = JsonUtility.FromJson<Legacy>(json);
        if (old.index < 0 || old.index >= OriginalVisits.Length || state.settlements == null) return false;
        state.dayId = "day-1";
        state.visitId = OriginalVisits[old.index];
        state.flags = new List<string>();
        if (old.thumbelina) state.flags.Add("thumbelina.born");
        if (old.unicornHair) state.flags.Add("unicorn-hair.received");
        foreach (var receipt in state.settlements)
        {
            if (receipt == null) return false;
            var visit = campaign.Day(state.dayId)?.Visit(receipt.encounterId);
            if (visit == null) return false;
            receipt.dayId = state.dayId;
            receipt.characterId = visit.characterId;
            if (old.unicornHair && visit.id == "satyr" && receipt.outcome == "correct")
                receipt.reward = "Baby unicorn hair";
        }
        if (state.version == 1)
        {
            state.portions = new List<CaravanPortion>();
            if (state.brewedRow == 0 && state.bottledRow == 0)
            {
                foreach (string material in new[] { state.effect, state.target, state.element })
                {
                    if (string.IsNullOrEmpty(material)) continue;
                    bool first = state.portions.Count == 0;
                    state.portions.Add(new CaravanPortion { material = material, place = CaravanSession.Cauldron,
                        prep = first ? state.prep : "", extracted = first && state.extract });
                }
            }
        }
        state.version = 3;
        return true;
    }

    static bool Valid(CaravanSave state, CaravanCampaign campaign)
    {
        var day = campaign.Day(state.dayId);
        if (day == null || state.regularVisits == null || state.fullCampaign != (campaign.Story != null)) return false;
        var schedule = campaign.Schedule(day, state);
        var visit = Array.Find(schedule, v => v.id == state.visitId);
        if (visit == null || state.inventory == null || state.discoveries == null ||
            state.settlements == null || state.flags == null || state.portions == null) return false;
        if (state.phase is not ("arrival" or "notice" or "waiting" or "dialogue" or "requested" or
            "accepted" or "reaction" or "summary" or "news" or "ending") || state.view is not ("counter" or "brewing")) return false;
        if (state.phase == "ending")
        {
            var ending = campaign.Story?.Ending(state.endingId);
            if (ending == null || (ending.id != "scammer" && day.number != 10) ||
                state.debtPaid != (ending.id is "magician" or "dark-magician" ? campaign.Story.debt : 0)) return false;
        }
        else if (!string.IsNullOrEmpty(state.endingId) || state.debtPaid != 0 ||
            (day.number == 10 && state.phase == "news")) return false;
        if (state.phase == "dialogue" && (state.dialogueIndex < 0 || state.dialogueIndex >= visit.dialogue.Length))
            return false;

        var recipes = campaign.Recipes;
        if (state.inventory.Count != recipes.Materials.Count ||
            state.inventory.Any(i => i == null || i.quantity < 0 || recipes.Category(i.name) == null) ||
            state.inventory.Select(i => i.name).Distinct().Count() != state.inventory.Count) return false;
        if (state.portions.Any(p => p == null || recipes.Category(p.material) == null) ||
            state.discoveries.Any(row => recipes.Row(row)?.failed != false) ||
            (state.brewedRow != 0 && recipes.Row(state.brewedRow) == null) ||
            (state.bottledRow != 0 && recipes.Row(state.bottledRow) == null)) return false;

        var settled = new HashSet<(string, string)>();
        foreach (var receipt in state.settlements)
        {
            if (receipt == null || !settled.Add((receipt.dayId, receipt.encounterId))) return false;
            var owner = campaign.Day(receipt.dayId);
            if (owner == null || owner.number > day.number || (owner.number == day.number && owner != day)) return false;
            var visits = owner == day ? schedule : campaign.Schedule(owner, state);
            if (!visits.Any(v => v.id == receipt.encounterId && v.characterId == receipt.characterId))
                return false;
        }
        if (campaign.Story != null)
        {
            bool arrested = campaign.Story.Arrested(state);
            if (arrested && state.phase != "reaction" && state.endingId != "scammer") return false;
            if (!arrested && state.endingId == "scammer") return false;
        }
        if (state.phase is "summary" or "news" or "ending" && !state.settlements.Any(s => s.dayId == day.id))
        {
            var relationships = new CaravanRelationships(campaign, state);
            return !schedule.Any(v => relationships.CanVisit(v.characterId) && relationships.Matches(v.when));
        }
        return settled.Contains((state.dayId, state.visitId)) == (state.phase is "reaction" or "summary" or "news" or "ending");
    }
}
