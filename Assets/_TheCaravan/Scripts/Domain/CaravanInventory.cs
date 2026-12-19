using System.Linq;

internal sealed class CaravanInventory
{
    readonly CaravanSave state;

    public CaravanInventory(CaravanSave state) => this.state = state;

    CaravanStock Find(string name) => state.inventory.Find(s => s.name == name);
    public int Stock(string name) => Find(name)?.quantity ?? 0;
    public int Available(string name) => Stock(name) - state.portions.Count(p => p.material == name);

    public bool Consume(CaravanRecipe recipe)
    {
        var used = new[] { recipe.effect, recipe.target, recipe.element }
            .Where(m => !string.IsNullOrEmpty(m)).Select(Find).ToArray();
        if (used.Any(item => item == null || item.quantity <= 0)) return false;
        foreach (var item in used) item.quantity--;
        return true;
    }

    public bool Buy(string name, int price)
    {
        var item = Find(name);
        if (item == null || state.gold < price) return false;
        item.quantity++;
        state.gold -= price;
        state.spent += price;
        return true;
    }
}
