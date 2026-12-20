using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

// Only this adapter knows the layout of Resources. Authoring tools can supply
// the same definitions to CaravanCampaign without changing the simulation.
public static class CaravanContent
{
    [Serializable]
    class Manifest
    {
        public string[] days = null;
        public string mode = null;
        public CaravanLoyaltyRules loyalty = null;
        public string registry = null, profiles = null, regularOrders = null;
    }

    [Serializable] class Profiles { public CaravanPortrait[] profiles = null; }
    [Serializable] class Orders { public CaravanEncounter[] orders = null; }

    static string Source(string key)
    {
        var asset = Resources.Load<TextAsset>(key);
        if (!asset) throw new InvalidDataException("Missing Caravan resource: " + key);
        return asset.text;
    }

    static T Read<T>(string key) => JsonUtility.FromJson<T>(Source(key));

    static IEnumerable<CaravanCharacter> ReadCast(string key)
    {
        using var reader = new StringReader(Source(key));
        const string header = "id,name,kind,profileId,villain,requiresSatisfied";
        if (reader.ReadLine()?.TrimStart('\uFEFF') != header)
            throw new InvalidDataException("Expected " + header + " in " + key);
        int line = 1;
        string row;
        while ((row = reader.ReadLine()) != null)
        {
            line++;
            if (string.IsNullOrWhiteSpace(row)) continue;
            var cells = new List<string>();
            var cell = new System.Text.StringBuilder();
            bool quoted = false;
            for (int i = 0; i < row.Length; i++)
            {
                char ch = row[i];
                if (ch == '"')
                {
                    if (quoted && i + 1 < row.Length && row[i + 1] == '"') { cell.Append(ch); i++; }
                    else quoted = !quoted;
                }
                else if (!quoted && ch == ',') { cells.Add(cell.ToString().Trim()); cell.Clear(); }
                else cell.Append(ch);
            }
            cells.Add(cell.ToString().Trim());
            if (quoted || cells.Count != 6 || !bool.TryParse(cells[4], out bool villain))
                throw new InvalidDataException($"Invalid {key} row {line}");
            yield return new CaravanCharacter {
                id = cells[0], name = cells[1], kind = cells[2], profileId = cells[3], villain = villain,
                requiresSatisfied = cells[5].Length == 0 ? Array.Empty<string>() : cells[5].Split('|').Select(id => id.Trim()).ToArray()
            };
        }
    }

    public static bool FullCampaign => Read<Manifest>("CaravanCampaign").mode == "full";

    public static CaravanCampaign Load(Func<string, bool> hasArt = null)
    {
        var manifest = Read<Manifest>("CaravanCampaign");
        if (manifest.mode is not ("demo" or "full"))
            throw new InvalidDataException("Set CaravanCampaign mode to demo or full.");
        var story = manifest.mode == "full" ? Read<CaravanTenDays>("CaravanTenDays") : null;
        var days = story == null ? new[] { Read<CaravanDay>(manifest.days.Single()) } : story.Bind(Read<CaravanDay>);
        var registry = new CaravanRegistry(ReadCast(manifest.registry), Read<Profiles>(manifest.profiles).profiles);
        var campaign = new CaravanCampaign(Read<CaravanCatalog>("CaravanRecipes"), registry, days,
            Read<Orders>(manifest.regularOrders).orders, manifest.loyalty, story);
        if (hasArt == null) return campaign;

        void Require(string key, string owner)
        {
            if (string.IsNullOrWhiteSpace(key) || !hasArt(key))
                throw new InvalidDataException($"Missing artwork '{key}' for {owner}. Refresh the scene artwork bindings.");
        }
        foreach (var p in registry.Profiles)
        {
            foreach (var art in new[] { p.introduction, p.request, p.correct, p.failed, p.refused })
                Require(art, p.id);
        }
        foreach (var order in campaign.RegularOrders) Require(order.background, order.id);
        foreach (var day in days)
        {
            foreach (var visit in day.customers) Require(visit.background, visit.id);
            foreach (var article in day.news) Require(article.art, day.id);
        }
        return campaign;
    }
}
