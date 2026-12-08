using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public sealed class CaravanModel
{
    private readonly CaravanCatalog catalog;
    private readonly CaravanDay day;
    private readonly string savePath;
    private readonly Dictionary<(string, string, string, string), CaravanRecipe> formulas;
    private float secondsSinceSave;

    public CaravanSave State { get; }
    public CaravanEncounter Customer => day.customers[State.index];
    public int RestockPrice => day.restockPrice;
    // The editor smoke test can point the normal title/Continue UI at a disposable save.
    public static string SavePathOverride { get; set; }
    private static string DefaultPath
    {
        get
        {
            if (!string.IsNullOrEmpty(SavePathOverride)) return SavePathOverride;
            string directory = Environment.GetEnvironmentVariable("THE_CARAVAN_SAVE_DIRECTORY");
            return Path.Combine(string.IsNullOrEmpty(directory) ? Application.persistentDataPath : directory,
                "caravan-day1-v1.json");
        }
    }
    public static bool HasSave => ReadSave(DefaultPath) != null;

    private CaravanModel(string path, CaravanSave state)
    {
        savePath = path;
        State = state;
        catalog = ReadData<CaravanCatalog>("CaravanRecipes");
        day = ReadData<CaravanDay>("CaravanDayOne");
        formulas = catalog.recipes.ToDictionary(r => (r.effect, r.target, r.element, r.prep));
    }

    private static T ReadData<T>(string resource)
    {
        var source = Resources.Load<TextAsset>(resource);
        if (!source) throw new InvalidDataException("Caravan resource missing: " + resource);
        return JsonUtility.FromJson<T>(source.text);
    }

    public static CaravanModel NewGame() => NewGame(DefaultPath);

    // The path overload also lets verification run against an isolated save.
    public static CaravanModel NewGame(string path)
    {
        var model = new CaravanModel(path, new CaravanSave());
        model.State.gold = model.day.startingGold;
        foreach (var m in model.catalog.materials)
            model.State.inventory.Add(new CaravanStock { name = m.name, quantity = model.day.startingStock });
        model.Save();
        return model;
    }

    public static CaravanModel Load() => Load(DefaultPath);

    public static CaravanModel Load(string path)
    {
        var state = ReadSave(path);
        return state == null ? null : new CaravanModel(path, state);
    }

    private static CaravanSave ReadSave(string path)
    {
        foreach (string candidate in new[] { path, path + ".bak" })
        {
            if (!File.Exists(candidate)) continue;
            try
            {
                var s = JsonUtility.FromJson<CaravanSave>(File.ReadAllText(candidate));
                if (s != null && s.version == 1 && s.index >= 0 && s.index < 3 && s.inventory != null &&
                    s.inventory.Count == 13 && s.discoveries != null && s.settlements != null &&
                    Array.IndexOf(Phases, s.phase) >= 0) return s;
            }
            catch (IOException) { }
            catch (ArgumentException) { }
        }
        return null;
    }

    private static readonly string[] Phases =
        { "arrival", "notice", "waiting", "dialogue", "requested", "accepted", "reaction", "summary", "news" };

    public void Save()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(savePath));
        var temp = savePath + ".tmp";
        File.WriteAllText(temp, JsonUtility.ToJson(State));
        if (File.Exists(savePath)) File.Replace(temp, savePath, savePath + ".bak");
        else File.Move(temp, savePath);
        secondsSinceSave = 0;
    }

    public string[] Materials(string category) =>
        catalog.materials.Where(m => m.category == category).Select(m => m.name).ToArray();

    public string Role(string material) => catalog.materials.FirstOrDefault(m => m.name == material)?.role ?? "";

    public int Stock(string material) => State.inventory.Find(s => s.name == material)?.quantity ?? 0;

    public CaravanRecipe Recipe(int row) => row >= 2 && row <= catalog.recipes.Length + 1 ? catalog.recipes[row - 2] : null;

    public void EnterDay()
    {
        if (State.phase == "notice") Advance();
    }

    public void Advance()
    {
        switch (State.phase)
        {
            case "arrival": State.phase = "notice"; break;
            case "notice": State.phase = "waiting"; break;
            case "waiting":
                State.phase = "dialogue";
                State.view = "counter";
                State.dialogueIndex = 0;
                break;
            case "dialogue":
                if (State.dialogueIndex + 1 < Customer.dialogue.Length) State.dialogueIndex++;
                else State.phase = "requested";
                break;
            case "reaction":
                if (State.index + 1 == day.customers.Length) State.phase = "summary";
                else
                {
                    State.index++;
                    State.phase = "waiting";
                }
                State.dialogueIndex = 0;
                break;
            default: return;
        }
        Save();
    }

    public void Go(string view)
    {
        if (view != "counter" && view != "brewing") return;
        if (State.phase != "waiting" && State.phase != "accepted" && State.phase != "dialogue" && State.phase != "requested") return;
        if (State.view == view) return;
        State.view = view;
        Save();
    }

    public void Accept()
    {
        if (State.phase != "requested") return;
        State.phase = "accepted";
        State.remaining = day.timeLimit;
        Save();
    }

    public void Refuse()
    {
        if (State.phase == "accepted" || State.phase == "requested") Resolve("refused");
    }

    public bool Tick(float dt)
    {
        if (State.phase != "accepted" || dt <= 0) return false;
        State.remaining = Mathf.Max(0, State.remaining - dt);
        if (State.remaining <= 0)
        {
            Resolve("timeout");
            return true;
        }
        secondsSinceSave += dt;
        if (secondsSinceSave >= 5) Save();
        return false;
    }

    private bool CanBrew => State.phase == "accepted" || State.phase == "waiting";
    private bool CanSelect => CanBrew && State.brewedRow == 0 && State.bottledRow == 0;

    public void Select(string material)
    {
        if (!CanSelect || Stock(material) < 1) return;
        var entry = catalog.materials.FirstOrDefault(m => m.name == material);
        if (entry == null) return;
        switch (entry.category)
        {
            case "Effect": State.effect = State.effect == material ? "" : material; break;
            case "Target": State.target = State.target == material ? "" : material; break;
            case "Element": State.element = State.element == material ? "" : material; break;
        }
        Save();
    }

    public void Prepare(string prep)
    {
        if (!CanSelect) return;
        switch (prep)
        {
            case "Extract": State.extract = !State.extract; break;
            case "Dry":
            case "Crush": State.prep = State.prep == prep ? "" : prep; break;
            default: return;
        }
        Save();
    }

    public bool Brew()
    {
        if (!CanSelect || !formulas.TryGetValue((State.effect, State.target, State.element, State.prep), out var recipe))
            return false;
        var used = new[] { State.effect, State.target, State.element }.Where(m => !string.IsNullOrEmpty(m)).ToArray();
        if (used.Any(m => Stock(m) <= 0)) return false;
        foreach (string material in used)
            State.inventory.Find(s => s.name == material).quantity--;
        State.brewedRow = recipe.row;
        State.brewedTemporary = !recipe.failed && State.extract;
        if (!recipe.failed && !State.discoveries.Contains(recipe.row)) State.discoveries.Add(recipe.row);
        Save();
        return true;
    }

    public bool Bottle()
    {
        if (!CanBrew || State.brewedRow == 0 || State.bottledRow != 0) return false;
        State.bottledRow = State.brewedRow;
        State.bottledTemporary = State.brewedTemporary;
        ClearMixture();
        Save();
        return true;
    }

    public void Discard()
    {
        if (!CanBrew) return;
        ClearMixture();
        State.bottledRow = 0;
        State.bottledTemporary = false;
        Save();
    }

    private void ClearMixture()
    {
        State.effect = State.target = State.element = State.prep = "";
        State.brewedRow = 0;
        State.extract = State.brewedTemporary = false;
    }

    public void Serve()
    {
        if (State.phase != "accepted" || State.bottledRow == 0) return;
        var potion = Recipe(State.bottledRow);
        bool match = !potion.failed && potion.name == Customer.acceptedEffect &&
                     (!Customer.requireTemporary || State.bottledTemporary);
        State.bottledRow = 0;
        State.bottledTemporary = false;
        Resolve(potion.failed ? "failed" : match ? "correct" : "wrong");
    }

    private void Resolve(string outcome)
    {
        var customer = Customer;
        if (State.settlements.Exists(s => s.encounterId == customer.id)) return;
        var transaction = new CaravanSettlement { encounterId = customer.id, outcome = outcome };
        bool given = outcome == "correct" || outcome == "wrong" || outcome == "failed";
        if (given)
        {
            State.served++;
            if (customer.payBeforeTest) transaction.payment = customer.price;
            if (outcome == "correct")
            {
                State.satisfied++;
                transaction.payment = customer.price;
                transaction.tip = State.remaining >= day.tipThreshold ? customer.tip : 0;
                State.unicornHair |= customer.grantsHair;
                State.thumbelina |= customer.setsThumbelina;
            }
            else
            {
                transaction.refund = transaction.payment;
                transaction.fine = customer.fine;
            }
        }
        int net = transaction.payment + transaction.tip - transaction.refund - transaction.fine;
        State.gold += net;
        State.income += net;
        State.settlements.Add(transaction);
        State.lastOutcome = outcome;
        switch (outcome)
        {
            case "correct": State.reaction = customer.success; break;
            case "wrong": State.reaction = customer.wrong; break;
            case "failed": State.reaction = customer.failure; break;
            case "refused": State.reaction = customer.refusal; break;
            case "timeout": State.reaction = customer.timeout; break;
        }
        State.phase = "reaction";
        State.view = "counter";
        Save();
    }

    public bool Restock(string material)
    {
        if (State.phase != "summary" || State.gold < RestockPrice) return false;
        var item = State.inventory.Find(i => i.name == material);
        if (item == null) return false;
        item.quantity++;
        State.gold -= RestockPrice;
        State.spent += RestockPrice;
        Save();
        return true;
    }

    public void FinishDay()
    {
        if (State.phase != "summary") return;
        State.phase = "news";
        Save();
    }
}
