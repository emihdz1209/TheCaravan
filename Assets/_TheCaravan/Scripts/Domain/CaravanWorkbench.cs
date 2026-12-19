using System.Linq;
using static CaravanSession;

internal sealed class CaravanWorkbench
{
    readonly CaravanSave state;
    readonly CaravanRecipes recipes;
    readonly CaravanInventory inventory;

    public CaravanWorkbench(CaravanSave state, CaravanRecipes recipes, CaravanInventory inventory)
    {
        this.state = state;
        this.recipes = recipes;
        this.inventory = inventory;
    }

    public CaravanPortion ToolOutput(string tool) => state.portions.Find(p => p.place == tool);

    // Queues, transfers and recipe-role replacements are atomic. A rejected drop
    // leaves the ingredient exactly where the player picked it up.
    public string Move(string material, string source, string destination)
    {
        string category = recipes.Category(material);
        if (category == null) return "Choose a cupboard ingredient.";
        if (source != Cupboard && source != "Dry" && source != "Crush" && source != "Extract")
            return "Pick up an ingredient from the cupboard or a finished tool.";
        if (destination != Cauldron && destination != "Dry" && destination != "Crush" && destination != "Extract")
            return "Choose the crucible or a preparation tool.";
        var portion = source == Cupboard ? null : ToolOutput(source);
        if (source == Cupboard && inventory.Available(material) <= 0 || source != Cupboard && (portion == null || portion.material != material))
            return "This ingredient is already in use.";
        if (source == destination) return "";
        var item = portion ?? new CaravanPortion { material = material, prep = "" };
        if (destination == Cauldron)
        {
            var previous = state.portions.Find(p => p.place == Cauldron && recipes.Category(p.material) == category);
            if (!string.IsNullOrEmpty(item.prep) && state.portions.Any(p => p.place == Cauldron &&
                p != previous && !string.IsNullOrEmpty(p.prep) && p.prep != item.prep))
                return "A recipe can use dried or crushed ingredients. Clear the crucible to change preparation.";
            if (previous != null) state.portions.Remove(previous);
        }
        else
        {
            if (ToolOutput(destination) != null) return "Collect this tool’s finished ingredient first.";
            if (destination == "Extract") item.extracted = true;
            else item.prep = destination;
        }
        item.place = destination;
        if (portion == null) state.portions.Add(item);
        SyncMixture();
        return "";
    }

    private void SyncMixture()
    {
        state.effect = state.target = state.element = state.prep = "";
        state.extract = false;
        foreach (var portion in state.portions)
        {
            if (portion.place != Cauldron) continue;
            switch (recipes.Category(portion.material))
            {
                case "Effect": state.effect = portion.material; break;
                case "Target": state.target = portion.material; break;
                case "Element": state.element = portion.material; break;
            }
            if (!string.IsNullOrEmpty(portion.prep)) state.prep = portion.prep;
            state.extract |= portion.extracted;
        }
    }

    public void Clear()
    {
        state.portions.Clear();
        SyncMixture();
    }

    public bool Brew()
    {
        var recipe = recipes.Resolve(state.effect, state.target, state.element, state.prep);
        if (recipe == null || !inventory.Consume(recipe)) return false;
        state.portions.RemoveAll(p => p.place == Cauldron);
        state.brewedRow = recipe.row;
        state.brewedTemporary = !recipe.failed && state.extract;
        if (!recipe.failed && !state.discoveries.Contains(recipe.row)) state.discoveries.Add(recipe.row);
        return true;
    }

    public bool Bottle()
    {
        if (state.brewedRow == 0 || state.bottledRow != 0) return false;
        state.bottledRow = state.brewedRow;
        state.bottledTemporary = state.brewedTemporary;
        ClearMixture();
        return true;
    }

    public void Discard()
    {
        ClearMixture();
        state.bottledRow = 0;
        state.bottledTemporary = false;
    }

    private void ClearMixture()
    {
        state.effect = state.target = state.element = state.prep = "";
        state.brewedRow = 0;
        state.extract = state.brewedTemporary = false;
    }

}
