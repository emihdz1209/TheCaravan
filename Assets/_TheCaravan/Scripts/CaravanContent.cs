using System;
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
        public CaravanCharacter[] characters = null;
    }

    static T Read<T>(string key)
    {
        var asset = Resources.Load<TextAsset>(key);
        if (!asset) throw new InvalidDataException("Missing Caravan resource: " + key);
        return JsonUtility.FromJson<T>(asset.text);
    }

    public static CaravanCampaign Load(Func<string, bool> hasArt = null)
    {
        var manifest = Read<Manifest>("CaravanCampaign");
        var days = manifest.days.Select(Read<CaravanDay>).ToArray();
        var campaign = new CaravanCampaign(Read<CaravanCatalog>("CaravanRecipes"), manifest.characters, days);
        if (hasArt == null) return campaign;

        void Require(string key, string owner)
        {
            if (string.IsNullOrWhiteSpace(key) || !hasArt(key))
                throw new InvalidDataException($"Missing artwork '{key}' for {owner}. Refresh the scene artwork bindings.");
        }
        foreach (var character in manifest.characters)
        {
            var p = character.portrait;
            if (p == null || p.width <= 0 || p.height <= 0 || character.voice is not ("male" or "female"))
                throw new InvalidDataException("Check counter placement and voice for " + character.id);
            foreach (var art in new[] { p.introduction, p.request, p.correct, p.failed, p.refused })
                Require(art, character.id);
        }
        foreach (var day in days)
        {
            foreach (var visit in day.customers) Require(visit.background, visit.id);
            foreach (var article in day.news) Require(article.art, day.id);
        }
        return campaign;
    }
}
