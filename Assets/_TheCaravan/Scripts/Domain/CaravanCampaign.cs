using System;
using System.Collections.Generic;
using System.Linq;

// Definitions are shared by all journeys. Player choices live exclusively in CaravanSave.
public sealed class CaravanCampaign
{
    readonly Dictionary<string, CaravanCharacter> characters = new Dictionary<string, CaravanCharacter>();
    readonly Dictionary<string, CaravanDay> days = new Dictionary<string, CaravanDay>();
    public CaravanRecipes Recipes { get; }
    public CaravanDay FirstDay { get; }

    public CaravanCampaign(CaravanCatalog catalog, CaravanCharacter[] cast, CaravanDay[] schedule)
    {
        Recipes = new CaravanRecipes(catalog);
        if (cast == null || schedule == null || schedule.Length == 0)
            throw new ArgumentException("A campaign needs characters and an opening day.");

        foreach (var person in cast)
        {
            if (person == null || string.IsNullOrWhiteSpace(person.id) || string.IsNullOrWhiteSpace(person.name) ||
                !characters.TryAdd(person.id, person))
                throw new ArgumentException("Missing or duplicate character: " + person?.id);
        }

        foreach (var day in schedule)
        {
            if (day == null || string.IsNullOrWhiteSpace(day.id) || !days.TryAdd(day.id, day))
                throw new ArgumentException("Missing or duplicate day: " + day?.id);
            ValidateDay(day);
        }
        FirstDay = schedule[0];
    }

    public CaravanCharacter Character(string id) => characters[id];
    public CaravanDay Day(string id) => id != null && days.TryGetValue(id, out var day) ? day : null;

    public CaravanSave Begin()
    {
        var state = new CaravanSave {
            dayId = FirstDay.id, visitId = FirstDay.customers[0].id, gold = FirstDay.startingGold
        };
        foreach (var material in Recipes.Materials)
            state.inventory.Add(new CaravanStock { name = material.name, quantity = FirstDay.startingStock });
        return state;
    }

    void ValidateDay(CaravanDay day)
    {
        if (day.customers == null || day.customers.Length == 0 || day.timeLimit <= 0 ||
            day.startingStock < 0 || day.restockPrice < 0 || day.number < 1)
            throw new ArgumentException("Invalid schedule or shop settings: " + day.id);
        var visits = new HashSet<string>();
        foreach (var visit in day.customers)
        {
            if (visit == null || string.IsNullOrWhiteSpace(visit.id) || !visits.Add(visit.id))
                throw new ArgumentException("Missing or duplicate visit in " + day.id + ": " + visit?.id);
            if (visit.characterId == null || !characters.ContainsKey(visit.characterId))
                throw new ArgumentException("Unknown character for visit " + visit.id + ": " + visit.characterId);
            if (visit.dialogue == null || visit.dialogue.Length == 0 || visit.dialogue.Any(string.IsNullOrWhiteSpace) ||
                string.IsNullOrWhiteSpace(visit.request) || CaravanOrders.Outcomes.Any(o => string.IsNullOrWhiteSpace(visit.Reaction(o))))
                throw new ArgumentException("Missing dialogue, request or reaction for " + visit.id);
            if (!Recipes.CanProduce(visit.acceptedEffect))
                throw new ArgumentException("No matching recipe for " + visit.id + ": " + visit.acceptedEffect);
            foreach (int row in visit.perfectRows ?? Array.Empty<int>())
            {
                var recipe = Recipes.Row(row);
                if (recipe == null || recipe.failed || string.IsNullOrEmpty(recipe.element))
                    throw new ArgumentException($"Perfect match for {visit.id} needs a valid Element recipe at row {row}.");
            }
            if (visit.consequences == null) continue;
            var outcomes = new HashSet<string>();
            foreach (var effect in visit.consequences)
                if (effect == null || !CaravanOrders.Outcomes.Contains(effect.outcome) || !outcomes.Add(effect.outcome) ||
                    (effect.flags != null && effect.flags.Any(string.IsNullOrWhiteSpace)))
                    throw new ArgumentException("Invalid or duplicate consequence for " + visit.id);
        }
        if (!CaravanCondition.Unconditional(day.customers[0].when))
            throw new ArgumentException("The opening visit must be unconditional: " + day.id);
        if (day.news == null || day.news.Length == 0 || day.news.Any(n => n == null ||
            string.IsNullOrWhiteSpace(n.headline) || string.IsNullOrWhiteSpace(n.body)) ||
            !CaravanCondition.Unconditional(day.news[day.news.Length - 1].when))
            throw new ArgumentException("Supply newspaper articles ending with an unconditional fallback for " + day.id);
    }
}
