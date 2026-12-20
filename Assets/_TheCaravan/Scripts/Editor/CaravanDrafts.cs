using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEngine;

// An Editor snapshot. Drafts never change Resources, the active scene or a player's journey.
internal sealed class CaravanDrafts
{
    const string Root = "Assets/_TheCaravan/Data/";
    internal readonly CaravanCampaign Demo;
    internal readonly CaravanTenDays Plan;
    internal readonly CaravanDayPlan[] Slots;
    internal readonly CaravanDay[] Days;
    internal readonly CaravanCatalog Catalog;
    internal readonly HashSet<int> Estimates = new HashSet<int>();
    internal readonly HashSet<string> Letters = new HashSet<string>();
    internal readonly HashSet<string> Trials = new HashSet<string>();
    readonly HashSet<string> art;
    public readonly List<string> Notes = new List<string>();
    public bool Invalid => Notes.Any(n => n.StartsWith("ERROR "));
    public CaravanCampaign Campaign { get; private set; }

    internal CaravanDrafts()
    {
        Demo = CaravanContent.Load();
        Catalog = JsonUtility.FromJson<CaravanCatalog>(Resources.Load<TextAsset>("CaravanRecipes").text);
        if (!CaravanContent.FullCampaign) Demo = CaravanRehearsal.AddPost(Demo, Catalog);
        Plan = CaravanCampaignReadiness.Plan();
        Slots = Plan.days.Append(Plan.darkFinale).ToArray();
        Days = new CaravanDay[Slots.Length];
        art = new HashSet<string>(AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/_TheCaravan/Art" })
            .Select(AssetDatabase.GUIDToAssetPath).Select(p => Path.GetFileNameWithoutExtension(p)));
    }

    // Strict shape and spelling before Unity's permissive serializer sees a writer's file.
    static void Shape(JToken node, Type type)
    {
        void Fail() => throw new InvalidDataException("Expected " + type.Name + " at " + node.Path);
        if (type.IsArray)
        {
            if (node.Type != JTokenType.Array) Fail();
            foreach (var item in node.Children()) Shape(item, type.GetElementType());
        }
        else if (type == typeof(string)) { if (node.Type != JTokenType.String) Fail(); }
        else if (type == typeof(int)) { if (node.Type != JTokenType.Integer) Fail(); else _ = checked((int)node); }
        else if (type == typeof(float))
        {
            if (node.Type is not (JTokenType.Integer or JTokenType.Float) || !float.IsFinite((float)node)) Fail();
        }
        else if (type == typeof(bool)) { if (node.Type != JTokenType.Boolean) Fail(); }
        else
        {
            if (node.Type != JTokenType.Object) Fail();
            foreach (var property in ((JObject)node).Properties())
            {
                var field = type.GetField(property.Name);
                if (field == null) throw new InvalidDataException("Unknown field " + property.Path);
                Shape(property.Value, field.FieldType);
            }
        }
    }

    internal static CaravanDay Parse(string json)
    {
        using var reader = new JsonTextReader(new StringReader(json)) { DateParseHandling = DateParseHandling.None };
        var root = JObject.Load(reader, new JsonLoadSettings { DuplicatePropertyNameHandling = DuplicatePropertyNameHandling.Error });
        if (reader.Read()) throw new InvalidDataException("Extra data after day definition");
        Shape(root, typeof(CaravanDay));
        return JsonUtility.FromJson<CaravanDay>(json);
    }

    internal string Target(int index)
    {
        if (index <= 0 || index >= Slots.Length || CaravanContent.FullCampaign)
            throw new InvalidOperationException("Only future, staged days can be imported in demo mode.");
        string key = Slots[index].resource;
        if (string.IsNullOrEmpty(key) || key.Any(c => !char.IsLetterOrDigit(c) && c != '-' && c != '_') ||
            Slots.Count(s => s.resource == key) != 1 || key == "CaravanTenDays" || Resources.Load<TextAsset>(key))
            throw new InvalidDataException("Invalid, repeated or live resource name " + key);
        return Root + key + ".json";
    }

    internal string Template(int index)
    {
        Target(index);
        var slot = Slots[index];
        var blank = new CaravanDay {
            id = index == 10 ? "day-10-dark" : "day-" + (index + 1), number = Math.Min(index + 1, 10),
            timeLimit = Demo.FirstDay.timeLimit, tipThreshold = Demo.FirstDay.tipThreshold,
            restockPrice = Demo.FirstDay.restockPrice,
            customers = slot.roster.Select((id, i) => new CaravanEncounter {
                id = id + "-" + (i + 1), characterId = id, background = "", request = "", acceptedEffect = "",
                dialogue = new[] { "" }, success = "", wrong = "", failure = "", refusal = "", timeout = ""
            }).ToArray(),
            news = new[] { new CaravanArticle { headline = "", body = "", art = "" } }
        };
        return JsonConvert.SerializeObject(blank, Formatting.Indented, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore });
    }

    // Blank days only receive test orders in memory. Invalid authored content is never substituted.
    CaravanDay Estimate(int index, int price)
    {
        var day = Parse(Template(index));
        foreach (var visit in day.customers)
        {
            var person = Demo.Character(visit.characterId);
            visit.profileId = "elf";
            visit.price = person.kind == "regular" ? 25 : price;
            visit.dialogue = new[] { "Simulation" };
            visit.request = visit.success = visit.wrong = visit.failure = visit.refusal = visit.timeout = "Simulation";
            visit.acceptedEffect = Demo.FirstDay.customers[0].acceptedEffect;
        }
        day.news[0].headline = day.news[0].body = "Simulation";
        return day;
    }

    internal void Read(int price, int preview = -1, string json = null)
    {
        foreach (var p in Demo.Registry.Profiles)
            foreach (var key in new[] { p.introduction, p.request, p.correct, p.failed, p.refused }.Distinct())
                if (!art.Contains(key)) Notes.Add($"ERROR Profile {p.id}   Missing portrait {key}");
        foreach (var order in Demo.RegularOrders)
            if (!art.Contains(order.background)) Notes.Add($"ERROR {order.id}   Missing background {order.background}");
        for (int i = 0; i < Slots.Length; i++)
        {
            var slot = Slots[i];
            try
            {
                string source = i == preview ? json : i == 0 || CaravanContent.FullCampaign
                    ? Resources.Load<TextAsset>(slot.resource)?.text
                    : File.Exists(Target(i)) ? File.ReadAllText(Target(i)) : null;
                if (source == null)
                {
                    if (i == 0 || CaravanContent.FullCampaign) throw new InvalidDataException("Missing live resource");
                    Estimates.Add(i);
                    Days[i] = Estimate(i, price);
                }
                else
                {
                    Days[i] = Parse(source);
                    if (i > 0 && !CaravanContent.FullCampaign) CaravanRehearsal.Prepare(this, Days[i]);
                    CheckDay(i);
                }
            }
            catch (Exception e) { Notes.Add($"ERROR {slot.resource}   {e.Message}"); }
        }
        if (Invalid) return;
        try
        {
            Campaign = new CaravanCampaign(Catalog, Demo.Registry, Days, Demo.RegularOrders, Demo.Loyalty, Plan);
            CaravanReachability.Check(this);
        }
        catch (Exception e) { Notes.Add("ERROR Campaign   " + e.Message); }
    }

    void CheckDay(int index)
    {
        var day = Days[index];
        var slot = Slots[index];
        if (day.number != Math.Min(index + 1, 10) || day.customers == null ||
            !slot.roster.SequenceEqual(day.customers.Select(v => v.characterId)))
            throw new InvalidDataException("Expected scheduled cast in order  " + string.Join(", ", slot.roster));
        if (day.tipThreshold < 0 || day.tipThreshold > day.timeLimit)
            throw new InvalidDataException("Speed threshold must be within the service timer");
        if (day.regularPool?.max > 1000) throw new InvalidDataException("Preview supports at most 1,000 random visitors per day.");
        var ids = new HashSet<string>();
        foreach (var visit in day.customers)
        {
            string label = "ERROR " + slot.resource + " / " + visit.id + "   ";
            if (!ids.Add(visit.id)) Notes.Add(label + "Duplicate visit ID");
            if (visit.price < 0 || visit.tip < 0 || visit.fine < 0) Notes.Add(label + "Negative payment, tip or fine");
            if (!Demo.Recipes.CanProduce(visit.acceptedEffect)) Notes.Add(label + "No valid potion for " + visit.acceptedEffect);
            if (!art.Contains(visit.background)) Notes.Add(label + "Missing background " + visit.background);
            if (visit.dialogue == null || visit.dialogue.Length == 0 || visit.dialogue.Any(string.IsNullOrWhiteSpace) ||
                new[] { visit.request, visit.success, visit.wrong, visit.failure, visit.refusal, visit.timeout }.Any(string.IsNullOrWhiteSpace))
                Notes.Add(label + "Complete dialogue, request and all five reactions");
            try
            {
                _ = Demo.Registry.Profile(visit);
            }
            catch (ArgumentException e) { Notes.Add(label + e.Message); }
        }
        foreach (var article in day.news ?? Array.Empty<CaravanArticle>())
            if (!art.Contains(article.art)) Notes.Add("ERROR " + slot.resource + "   Missing newspaper art " + article.art);
        _ = new CaravanCampaign(Catalog, Demo.Registry, new[] { day }, Demo.RegularOrders, Demo.Loyalty);
    }

    internal string Report()
    {
        string missing = string.Join(", ", Estimates.OrderBy(i => i).Select(i => Slots[i].resource));
        return (Invalid ? "Review errors before importing or simulating." : "Content checks passed.") +
            "\n" + Demo.Registry.Characters.Count + " identities   •   " + Catalog.recipes.Length + " formulas\n" +
            (Estimates.Count == 0 ? "All schedules supplied." : "Estimated schedules   " + missing) +
            (Letters.Count + Trials.Count == 0 ? "" : $"\nRehearsal only   {Letters.Count} postal identities, {Trials.Count} trial orders.\n") +
            "\n\n" + string.Join("\n", Notes);
    }
}
