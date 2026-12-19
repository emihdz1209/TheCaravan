using System;
using System.Collections.Generic;
using System.Linq;

public sealed class CaravanRecipes
{
    readonly Dictionary<string, CaravanMaterial> ingredients;
    readonly Dictionary<int, CaravanRecipe> rows;
    readonly Dictionary<(string, string, string, string), CaravanRecipe> formulas;
    public IReadOnlyList<CaravanMaterial> Materials { get; }

    public CaravanRecipes(CaravanCatalog catalog)
    {
        Materials = catalog.materials;
        ingredients = catalog.materials.ToDictionary(m => m.name);
        rows = catalog.recipes.ToDictionary(r => r.row);
        formulas = catalog.recipes.ToDictionary(r => (r.effect, r.target, r.element, r.prep));
        foreach (var recipe in catalog.recipes)
            if (recipe.row <= 0 || Category(recipe.effect) != "Effect" || Category(recipe.target) != "Target" ||
                (recipe.element != "" && Category(recipe.element) != "Element") ||
                recipe.prep is not ("" or "Dry" or "Crush"))
                throw new ArgumentException("Invalid ingredients or preparation at workbook row " + recipe.row);
    }

    public CaravanRecipe Row(int row) => rows.TryGetValue(row, out var recipe) ? recipe : null;
    public bool CanProduce(string name) => rows.Values.Any(r => !r.failed && r.name == name);
    public string Category(string name) => name != null && ingredients.TryGetValue(name, out var m) ? m.category : null;
    public string Role(string name) => ingredients.TryGetValue(name, out var m) ? m.role : "";
    public string[] InCategory(string category) => Materials.Where(m => m.category == category).Select(m => m.name).ToArray();

    // Extraction changes duration only. It is never a fourth ingredient or a lookup key.
    public CaravanRecipe Resolve(string effect, string target, string element, string prep) =>
        formulas.TryGetValue((effect, target, element, prep), out var recipe) ? recipe : null;
}
